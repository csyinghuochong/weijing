using System;
using System.Collections.Generic;
using System.IO;
using ET;
using UnityEngine;
using UnityEngine.Scripting;

[Serializable]
public class AptoidePaymentReceipt
{
    public string PackageName;
    public string ProductId;
    public string PurchaseToken;
    public string DeveloperPayload;
}

[Serializable]
public class AptoidePendingPayments
{
    public List<AptoidePaymentReceipt> Purchases = new List<AptoidePaymentReceipt>();
}

// The SDK callbacks are UnitySendMessage targets. Keep the receiver alive across scenes.
[Preserve]
public sealed class AptoidePaymentManager : MonoBehaviour,
    IAptoideBillingClientStateListener, IConsumeResponseListener,
    IPurchasesUpdatedListener, IPurchasesResponseListener, IProductDetailsResponseListener
{
    public static AptoidePaymentManager Instance { get; private set; }
    public Action PendingPurchasesChanged;
    public Action ProductsChanged;
    public Action<string> PaymentError;

    private readonly Dictionary<string, ProductDetails> products = new Dictionary<string, ProductDetails>();
    private readonly Dictionary<string, float> consuming = new Dictionary<string, float>();
    private AptoidePendingPayments pending = new AptoidePendingPayments();
    private bool initialized;
    private bool connecting;
    private bool purchaseInProgress;
    private float lastQuery = -30;
    private float nextRetry;
    private string StoragePath => Path.Combine(Application.persistentDataPath, "aptoide-pending-payments.json");

    public static AptoidePaymentManager GetOrCreate()
    {
        if (Instance != null) return Instance;
        GameObject receiver = new GameObject("AptoideBillingReceiver");
        DontDestroyOnLoad(receiver);
        return receiver.AddComponent<AptoidePaymentManager>();
    }

    private void Awake()
    {
        Instance = this;
        gameObject.AddComponent<AptoideBillingSDKManager>();
        try
        {
            if (File.Exists(StoragePath))
                pending = JsonUtility.FromJson<AptoidePendingPayments>(File.ReadAllText(StoragePath)) ?? new AptoidePendingPayments();
            if (pending.Purchases == null) pending.Purchases = new List<AptoidePaymentReceipt>();
        }
        catch (Exception exception)
        {
            // The SDK will recover unconsumed purchases even if the local journal is damaged.
            Debug.LogWarning("Cannot read Aptoide pending purchases: " + exception.Message);
        }
    }

    public void InitializeBilling()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            Fail("Aptoide payments require an Android device or emulator.");
            return;
        }
        if (Application.identifier != AptoidePaymentConfig.PackageName)
        {
            Fail("The Android package name does not match the Aptoide application.");
            return;
        }
        try
        {
            byte[] key = Convert.FromBase64String(AptoidePaymentConfig.PublicKey);
            // Reject a truncated SubjectPublicKeyInfo before calling the native SDK.
            if (key.Length < 260) throw new FormatException("Incomplete RSA public key.");
            if (connecting) return;
            if (initialized && AptoideBillingSDKManager.IsReady()) return;
            connecting = true;
            if (initialized)
                AptoideBillingSDKManager.StartConnection();
            else
            {
                initialized = true;
                AptoideBillingSDKManager.InitializePlugin(this, this, this, this, this,
                    AptoidePaymentConfig.PublicKey, gameObject.name);
            }
        }
        catch (Exception exception)
        {
            initialized = false;
            connecting = false;
            Fail("Cannot initialize Aptoide billing. Check the complete public key and Android plugin. " + exception.Message);
        }
    }

    public bool CanPurchase(string productId)
    {
        return initialized && !purchaseInProgress && products.ContainsKey(productId) && AptoideBillingSDKManager.IsReady();
    }

    public string GetPrice(string productId)
    {
        if (!products.TryGetValue(productId, out ProductDetails product)) return null;
        OneTimePurchaseOfferDetails offer = product.OneTimePurchaseOfferDetails;
        return offer == null ? null : (!string.IsNullOrEmpty(offer.FiatFormattedPrice) ? offer.FiatFormattedPrice : offer.FormattedPrice);
    }

    public void Buy(string productId, string orderId, string accountId)
    {
        if (!CanPurchase(productId))
        {
            Fail("Aptoide product is not ready. Please try again shortly.");
            return;
        }
        try
        {
            BillingFlowParams.Builder builder = BillingFlowParams.NewBuilder()
                .SetProductDetailsParamsList(new List<BillingFlowParams.ProductDetailsParams>
                {
                    BillingFlowParams.ProductDetailsParams.NewBuilder().SetProductDetails(products[productId]).Build()
                })
                .SetObfuscatedAccountId(accountId);
            // The S2S API exposes developerPayload. It binds this purchase to a server-created order.
#pragma warning disable CS0618
            builder.SetDeveloperPayload(orderId);
#pragma warning restore CS0618
            purchaseInProgress = true;
            BillingResult result = AptoideBillingSDKManager.LaunchBillingFlow(builder.Build());
            if (result == null || result.ResponseCode != 0) Fail("Unable to start Aptoide payment (" + result?.ResponseCode + ").");
        }
        catch (Exception exception) { Fail("Unable to start Aptoide payment: " + exception.Message); }
    }

    public AptoidePaymentReceipt[] GetPendingPurchases() => pending.Purchases.ToArray();

    public void RefreshPurchases()
    {
        PendingPurchasesChanged?.Invoke();
        if (!initialized || !AptoideBillingSDKManager.IsReady() || Time.realtimeSinceStartup - lastQuery < 15) return;
        lastQuery = Time.realtimeSinceStartup;
        AptoideBillingSDKManager.QueryPurchasesAsync(QueryPurchasesParams.NewBuilder().SetProductType("inapp").Build());
    }

    public void CompleteVerifiedPurchase(string token)
    {
        if (!initialized || !AptoideBillingSDKManager.IsReady()) return;
        if (consuming.TryGetValue(token, out float started) && Time.realtimeSinceStartup - started < 30) return;
        consuming[token] = Time.realtimeSinceStartup;
        try { AptoideBillingSDKManager.ConsumeAsync(ConsumeParams.NewBuilder().SetPurchaseToken(token).Build()); }
        catch (Exception exception)
        {
            consuming.Remove(token);
            Fail("Purchase delivered; Aptoide confirmation will be retried. " + exception.Message);
        }
    }

    public void OnBillingSetupFinished(BillingResult result)
    {
        connecting = false;
        if (result == null || result.ResponseCode != 0) { Fail("Aptoide billing connection failed (" + result?.ResponseCode + ")."); return; }
        List<QueryProductDetailsParams.Product> list = new List<QueryProductDetailsParams.Product>();
        foreach (int amount in AptoidePaymentConfig.RechargeAmounts)
            list.Add(QueryProductDetailsParams.Product.NewBuilder().SetProductId("pay_" + amount).SetProductType("inapp").Build());
        AptoideBillingSDKManager.QueryProductDetailsAsync(QueryProductDetailsParams.NewBuilder().SetProductList(list).Build());
        RefreshPurchases();
    }

    public void OnBillingServiceDisconnected()
    {
        connecting = false;
        purchaseInProgress = false;
        PaymentError?.Invoke("Aptoide billing disconnected. Please try again.");
    }

    public void OnProductDetailsResponse(BillingResult result, QueryProductDetailsResult details)
    {
        if (result == null || result.ResponseCode != 0 || details == null) { Fail("Unable to load Aptoide products."); return; }
        products.Clear();
        if (details.ProductDetailsList != null)
            foreach (ProductDetails product in details.ProductDetailsList)
                if (AptoidePaymentConfig.TryGetRechargeAmount(product.ProductId, out _) && product.ProductType == "inapp")
                    products[product.ProductId] = product;
        ProductsChanged?.Invoke();
        if (details.UnfetchedProductList != null && details.UnfetchedProductList.Count > 0)
            Debug.LogWarning("Some Aptoide products are unavailable. Check product synchronization in Aptoide Connect.");
    }

    public void OnPurchasesUpdated(BillingResult result, Purchase[] purchases)
    {
        purchaseInProgress = false;
        if (result == null || result.ResponseCode != 0)
        {
            Fail(result?.ResponseCode == 1 ? "Payment cancelled." : "Aptoide payment failed (" + result?.ResponseCode + ").");
            return;
        }
        RecordPurchases(purchases);
    }

    public void OnQueryPurchasesResponse(BillingResult result, Purchase[] purchases)
    {
        if (result != null && result.ResponseCode == 0) RecordPurchases(purchases);
    }

    private void RecordPurchases(Purchase[] purchases)
    {
        if (purchases == null) return;
        foreach (Purchase purchase in purchases)
        {
            // SDK PurchaseState.PURCHASED is 1. The REST API uses 0 instead.
            if (purchase == null || purchase.PurchaseState != 1 || purchase.PackageName != AptoidePaymentConfig.PackageName ||
                string.IsNullOrEmpty(purchase.PurchaseToken) || string.IsNullOrEmpty(purchase.DeveloperPayload) ||
                purchase.Products == null || purchase.Products.Length != 1 ||
                !AptoidePaymentConfig.TryGetRechargeAmount(purchase.Products[0], out _)) continue;
            if (pending.Purchases.Exists(item => item.PurchaseToken == purchase.PurchaseToken)) continue;
            pending.Purchases.Add(new AptoidePaymentReceipt
            {
                PackageName = purchase.PackageName, ProductId = purchase.Products[0],
                PurchaseToken = purchase.PurchaseToken, DeveloperPayload = purchase.DeveloperPayload
            });
        }
        SavePending();
        PendingPurchasesChanged?.Invoke();
    }

    public void OnConsumeResponse(BillingResult result, string token)
    {
        consuming.Remove(token);
        // ITEM_NOT_OWNED also covers a successful consume whose callback was lost.
        if (result != null && (result.ResponseCode == 0 || result.ResponseCode == 8))
        {
            pending.Purchases.RemoveAll(item => item.PurchaseToken == token);
            SavePending();
        }
        else Debug.LogWarning("Aptoide purchase confirmation will be retried.");
    }

    private void SavePending()
    {
        try
        {
            string temporary = StoragePath + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(pending));
            if (File.Exists(StoragePath)) File.Delete(StoragePath);
            File.Move(temporary, StoragePath);
        }
        catch (Exception exception) { Debug.LogWarning("Cannot save Aptoide pending purchases: " + exception.Message); }
    }

    private void Fail(string message)
    {
        purchaseInProgress = false;
        Debug.LogWarning(message);
        PaymentError?.Invoke(message);
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus || !initialized) return;
        purchaseInProgress = false;
        if (!AptoideBillingSDKManager.IsReady()) InitializeBilling();
        else RefreshPurchases();
    }

    private void Update()
    {
        if (pending.Purchases.Count == 0 || Time.realtimeSinceStartup < nextRetry) return;
        nextRetry = Time.realtimeSinceStartup + 60;
        PendingPurchasesChanged?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        if (initialized) AptoideBillingSDKManager.EndConnection();
        Instance = null;
    }
}
