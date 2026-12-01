using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_AptoideCreateOrderHandler : AMActorLocationRpcHandler<Unit, C2M_AptoideCreateOrderRequest, M2C_AptoideCreateOrderResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_AptoideCreateOrderRequest request, M2C_AptoideCreateOrderResponse response, Action reply)
        {
            try
            {
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Recharge, unit.Id))
                {
                    if (!ServerHelper.IsGoogleServer(unit.DomainZone()) ||
                        !AptoidePaymentConfig.TryGetRechargeAmount(request.ProductId, out int amount))
                        throw new InvalidOperationException("Aptoide product is unavailable on this server.");
                    long center = DBHelper.GetCenterServerId();
                    C2C_CenterServerInfoRespone enabled = (C2C_CenterServerInfoRespone)await ActorMessageSenderComponent.Instance.Call(
                        center, new C2C_CenterServerInfoReuest { Zone = unit.DomainZone(), infoType = 1 });
                    if (enabled.Value != "1") throw new InvalidOperationException("Purchases are temporarily unavailable.");
                    UserInfoComponent user = unit.GetComponent<UserInfoComponent>();
                    if (user.AptoidePaymentOrders == null) user.AptoidePaymentOrders = new List<AptoidePaymentOrder>();
                    long now = TimeHelper.ServerNow();
                    if (user.AptoidePaymentOrders.Count > 0 && now - user.AptoidePaymentOrders[user.AptoidePaymentOrders.Count - 1].CreatedAt < 3000)
                        throw new InvalidOperationException("Please wait before starting another purchase.");
                    string orderId = AptoidePaymentConfig.RoleOrderPrefix(unit.DomainZone(), unit.Id) + Guid.NewGuid().ToString("N");
                    user.AptoidePaymentOrders.Add(new AptoidePaymentOrder
                    {
                        OrderId = orderId, ProductId = request.ProductId, RechargeAmount = amount, CreatedAt = now
                    });
                    // 创建订单只改了 UserInfoComponent，不带入角色其他待保存组件。
                    await unit.GetComponent<DBSaveComponent>().SaveComponents(user);
                    response.OrderId = orderId;
                    using (SHA256 sha = SHA256.Create())
                        response.AccountId = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(unit.DomainZone() + ":" + unit.Id))).Replace("-", "").ToLowerInvariant();
                }
            }
            catch (Exception exception)
            {
                response.Error = ErrorCode.ERR_Error;
                response.Message = "Unable to create a purchase order. Please try again.";
                Log.Error("Aptoide create order failed: " + exception.GetType().Name);
            }
            reply();
        }
    }

    [ActorMessageHandler]
    public class C2M_AptoideVerifyPurchaseHandler : AMActorLocationRpcHandler<Unit, C2M_AptoideVerifyPurchaseRequest, M2C_AptoideVerifyPurchaseResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_AptoideVerifyPurchaseRequest request, M2C_AptoideVerifyPurchaseResponse response, Action reply)
        {
            try
            {
                using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Recharge, unit.Id))
                {
                    if (string.IsNullOrEmpty(request.OrderId) || request.OrderId.Length > 160 ||
                        string.IsNullOrEmpty(request.PurchaseToken) || request.PurchaseToken.Length > 1024 ||
                        !AptoidePaymentConfig.TryGetRechargeAmount(request.ProductId, out int amount))
                        throw new InvalidOperationException("Invalid purchase parameters.");
                    UserInfoComponent user = unit.GetComponent<UserInfoComponent>();
                    AptoidePaymentOrder order = user.AptoidePaymentOrders?.Find(item => item.OrderId == request.OrderId);
                    if (order == null || order.ProductId != request.ProductId || order.RechargeAmount != amount ||
                        (!string.IsNullOrEmpty(order.PurchaseToken) && order.PurchaseToken != request.PurchaseToken))
                        throw new InvalidOperationException("Purchase does not belong to this role or product.");
                    if (!order.Granted)
                    {
                        await AptoidePurchaseValidator.ValidateAsync(request.ProductId, request.PurchaseToken, order.OrderId);
                        order.PurchaseToken = request.PurchaseToken;
                        // No await between the credit and its replay marker.
                        RechargeHelp.OnRechage(unit, amount, 0, true);
                        order.Granted = true;
                    }
                    // 钻石余额和已发货标记在同一个 UserInfo 文档中，优先一起保存。
                    // 只补充本次充值修改的数值和货币统计组件；失败重试仍保存，但不重复发钻石。
                    await unit.GetComponent<DBSaveComponent>().SaveComponents(user,
                        unit.GetComponent<NumericComponent>(), unit.GetComponent<DataCollationComponent>());
                    await RechargeHelp.SendToAccountCenter(user.UserInfo.AccInfoID, user.UserInfo.UserId, amount,
                        "Aptoide:" + order.OrderId, 0);
                }
            }
            catch (Exception exception)
            {
                response.Error = ErrorCode.ERR_Error;
                response.Message = "Purchase confirmation is pending. It will be retried automatically.";
                // HTTP exception messages can contain the token URL; only record the exception type.
                Log.Error("Aptoide verification/delivery failed: " + exception.GetType().Name);
            }
            reply();
        }
    }
}
