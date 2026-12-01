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
            AptoidePaymentManager manager = AptoidePaymentManager.GetOrCreate();
            manager.PendingPurchasesChanged = RetryPending;
            manager.PaymentError = OnError;
        }

        public static void EnterGame(Scene scene)
        {
            if (GlobalHelp.GetPlatform() != 10) return;
            Initialize();
            AptoidePaymentManager manager = AptoidePaymentManager.Instance;
            manager.InitializeBilling();
            manager.RefreshPurchases();
        }

        public static async ETTask Buy(Scene scene, int amount)
        {
            if (creatingOrder) return;
            AptoidePaymentManager manager = AptoidePaymentManager.GetOrCreate();
            string product = "pay_" + amount;
            if (!manager.CanPurchase(product))
            {
                manager.InitializeBilling();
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
                manager.Buy(product, order.OrderId, order.AccountId);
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
            string prefix = AptoidePaymentConfig.RoleOrderPrefix(account.ServerId, account.CurrentRoleId);
            foreach (AptoidePaymentReceipt receipt in AptoidePaymentManager.Instance.GetPendingPurchases())
            {
                if (receipt == null || string.IsNullOrEmpty(receipt.DeveloperPayload) ||
                    !receipt.DeveloperPayload.StartsWith(prefix, StringComparison.Ordinal) ||
                    string.IsNullOrEmpty(receipt.PurchaseToken) || !Verifying.Add(receipt.PurchaseToken)) continue;
                Verify(scene, session, account.CurrentRoleId, receipt).Coroutine();
            }
            SetLoading(false);
        }

        private static async ETTask Verify(Scene scene, Session session, long role, AptoidePaymentReceipt receipt)
        {
            try
            {
                M2C_AptoideVerifyPurchaseResponse result = (M2C_AptoideVerifyPurchaseResponse)await session.Call(
                    new C2M_AptoideVerifyPurchaseRequest
                    {
                        ProductId = receipt.ProductId, PurchaseToken = receipt.PurchaseToken, OrderId = receipt.DeveloperPayload
                    });
                if (scene.IsDisposed || session.IsDisposed || scene.GetComponent<AccountInfoComponent>().CurrentRoleId != role) return;
                if (result.Error == ErrorCode.ERR_Success)
                    AptoidePaymentManager.Instance.CompleteVerifiedPurchase(receipt.PurchaseToken);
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
