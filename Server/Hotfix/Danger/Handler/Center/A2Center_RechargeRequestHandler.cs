using System;
using System.Collections.Generic;

namespace ET
{

    [ActorMessageHandler]
    public class A2Center_RechargeRequestHandler : AMActorRpcHandler<Scene, A2Center_RechargeRequest, Center2A_RechargeResponse>
    {
        protected override async ETTask Run(Scene scene, A2Center_RechargeRequest request, Center2A_RechargeResponse response, Action reply)
        {

            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Recharge, request.AccountId))
            {
                int zone = scene.DomainZone();
                Log.Warning($"A2Center_RechargeRequest: {scene.DomainZone()}");
                List<DBCenterAccountInfo> resulets = await Game.Scene.GetComponent<DBComponent>().Query<DBCenterAccountInfo>(zone, d => d.Id == request.AccountId);
                // 分包渠道号写进订单：从账号记录取（登录时由安卓抖音包上报），与订单永久绑定，供营收归因
                if (resulets.Count > 0 && !string.IsNullOrEmpty(resulets[0].HumeChannel))
                {
                    request.RechargeInfo.HumeChannel = resulets[0].HumeChannel;
                }
                // 订单去重、等待数据库保存完成后再回复，也适用于其他支付渠道。
                // 本次仅对新接入的 Aptoide 启用，保留老渠道原有流程，避免扩大本次改动的影响范围。
                // 这里只保存账号充值记录；验单、发货及防止重复发钻石由 Aptoide 支付处理逻辑负责。
                if (request.RechargeInfo.OrderInfo != null && request.RechargeInfo.OrderInfo.StartsWith("Aptoide:", StringComparison.Ordinal))
                {
                    // 找不到账号时返回失败，让调用方保留待确认订单，后续重试。
                    if (resulets.Count == 0)
                    {
                        response.Error = ErrorCode.ERR_Error;
                        reply();
                        return;
                    }
                    // 补单、超时重试可能重复提交同一订单，按订单号去重，避免重复累计充值金额。
                    if (!resulets[0].PlayerInfo.RechargeInfos.Exists(item => item.OrderInfo == request.RechargeInfo.OrderInfo))
                        resulets[0].PlayerInfo.RechargeInfos.Add(request.RechargeInfo);
                    resulets[0].TotalRecharge = resulets[0].GetTotalRecharge();
                    // 即使订单已记录，也再次等待保存完成，覆盖上次保存失败但内存已添加记录的重试情况。
                    // 调用方确认记录已保存后，才能向客户端返回成功并允许消费 Aptoide 订单。
                    await Game.Scene.GetComponent<DBComponent>().Save<DBCenterAccountInfo>(zone, resulets[0]);
                    reply();
                    return;
                }
                // 老渠道保持原有的追加记录、异步保存流程，本次不调整其行为。
                resulets[0].PlayerInfo.RechargeInfos.Add(request.RechargeInfo);
                resulets[0].TotalRecharge = resulets[0].GetTotalRecharge(); 
                Game.Scene.GetComponent<DBComponent>().Save<DBCenterAccountInfo>(scene.DomainZone(), resulets[0]).Coroutine();
                reply();
            }

            await ETTask.CompletedTask;
        }
    }
}
