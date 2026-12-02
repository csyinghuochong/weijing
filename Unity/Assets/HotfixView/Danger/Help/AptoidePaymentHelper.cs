using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    public static class AptoidePaymentHelper
    {
        private static readonly HashSet<string> Verifying = new HashSet<string>();
        private static bool creatingOrder;

        public static void Initialize()
        {
            PublishInitialize(false);
        }

        public static void EnterGame(Scene scene)
        {
            if (GlobalHelp.GetPlatform() != 10) return;
            PublishInitialize(true);
        }

        private static void PublishInitialize(bool startConnection)
        {
            EventSystem.Instance.PublishClass(new EventType.AptoideBillingInitialize
            {
                StartConnection = startConnection, PendingChanged = RetryPending, Error = OnError
            });
        }

        public static void RefreshPurchases()
        {
            EventSystem.Instance.PublishClass(new EventType.AptoideBillingRefresh());
        }

        public static AptoideProductInfo GetProduct(string productId)
        {
            AptoideProductInfo product = new AptoideProductInfo();
            EventSystem.Instance.PublishClass(new EventType.AptoideBillingGetProduct
            {
                ProductId = productId, Result = value => product = value
            });
            return product;
        }

        public static void ProductListener(bool subscribe, Action changed)
        {
            EventSystem.Instance.PublishClass(new EventType.AptoideBillingProductListener
            {
                Subscribe = subscribe, Changed = changed
            });
        }

        public static async ETTask Buy(Scene scene, int amount)
        {
            if (creatingOrder) return;
            string product = "pay_" + amount;
            AptoideProductInfo details = GetProduct(product);
            if (!details.Supported)
            {
                OnError("This app version does not support Aptoide payments. Please update the app.");
                return;
            }
            if (!details.CanPurchase)
            {
                PublishInitialize(true);
                OnError("Product is not ready. Please try again shortly.");
                return;
            }
            creatingOrder = true;
            try
            {
                Session session = scene.GetComponent<SessionComponent>()?.Session;
                long role = scene.GetComponent<AccountInfoComponent>().CurrentRoleId;
                if (session == null || session.IsDisposed) throw new InvalidOperationException("Disconnected");
                M2C_AptoideCreateOrderResponse order = (M2C_AptoideCreateOrderResponse)await session.Call(
                    new C2M_AptoideCreateOrderRequest { ProductId = product });
                if (scene.IsDisposed || scene.GetComponent<AccountInfoComponent>().CurrentRoleId != role || session.IsDisposed) return;
                if (order.Error != ErrorCode.ERR_Success || string.IsNullOrEmpty(order.OrderId) || string.IsNullOrEmpty(order.AccountId))
                {
                    OnError("Unable to create a purchase order. Please try again.");
                    return;
                }
                EventSystem.Instance.PublishClass(new EventType.AptoideBillingBuy
                {
                    ProductId = product, OrderId = order.OrderId, AccountId = order.AccountId
                });
            }
            catch (Exception exception)
            {
                Log.Error("Aptoide create order failed: " + exception.GetType().Name);
                OnError("Unable to connect to the game server. Please try again.");
            }
            finally { creatingOrder = false; }
        }

        public static void RetryPending()
        {
            Scene scene = Game.GetZoneScene(1);
            if (scene == null || scene.IsDisposed || GlobalHelp.GetPlatform() != 10) return;
            Session session = scene.GetComponent<SessionComponent>()?.Session;
            AccountInfoComponent account = scene.GetComponent<AccountInfoComponent>();
            if (session == null || session.IsDisposed || account == null || account.CurrentRoleId == 0) return;
            AptoidePurchaseInfo[] purchases = Array.Empty<AptoidePurchaseInfo>();
            EventSystem.Instance.PublishClass(new EventType.AptoideBillingGetPending
            {
                ServerId = account.ServerId, RoleId = account.CurrentRoleId, Result = value => purchases = value
            });
            foreach (AptoidePurchaseInfo receipt in purchases)
            {
                if (receipt == null || string.IsNullOrEmpty(receipt.OrderId) ||
                    string.IsNullOrEmpty(receipt.PurchaseToken) || !Verifying.Add(receipt.PurchaseToken)) continue;
                Verify(scene, session, account.CurrentRoleId, receipt).Coroutine();
            }
            SetLoading(false);
        }

        private static async ETTask Verify(Scene scene, Session session, long role, AptoidePurchaseInfo receipt)
        {
            try
            {
                M2C_AptoideVerifyPurchaseResponse result = (M2C_AptoideVerifyPurchaseResponse)await session.Call(
                    new C2M_AptoideVerifyPurchaseRequest
                    {
                        ProductId = receipt.ProductId, PurchaseToken = receipt.PurchaseToken, OrderId = receipt.OrderId
                    });
                if (scene.IsDisposed || session.IsDisposed || scene.GetComponent<AccountInfoComponent>().CurrentRoleId != role) return;
                if (result.Error == ErrorCode.ERR_Success)
                    EventSystem.Instance.PublishClass(new EventType.AptoideBillingConsume { PurchaseToken = receipt.PurchaseToken });
                else Debug.LogWarning("Aptoide order remains pending; confirmation will be retried.");
            }
            catch (Exception exception) { Log.Error("Aptoide confirmation deferred: " + exception.GetType().Name); }
            finally { Verifying.Remove(receipt.PurchaseToken); SetLoading(false); }
        }

        private static void OnError(string message)
        {
            SetLoading(false);
            FloatTipManager.Instance?.ShowFloatTip(message);
        }

        private static void SetLoading(bool value)
        {
            Scene scene = Game.GetZoneScene(1);
            if (scene == null || scene.IsDisposed) return;
            UI ui = UIHelper.GetUI(scene, UIType.UIRecharge);
            ui?.GetComponent<UIRechargeComponent>()?.Loading?.SetActive(value);
        }
    }
}
