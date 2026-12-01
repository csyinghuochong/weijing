using System;

namespace ET
{
    public class G2D_SaveUnitHandler : AMActorRpcHandler<Scene, M2D_SaveUnit,D2M_SaveUnit>
    {
        protected override async ETTask Run(Scene scene, M2D_SaveUnit request, D2M_SaveUnit response, Action reply)
        {
            try
            {
                // 老调用不设置标记，保持原来的异步保存、立即回复流程。
                // 关键业务明确要求等待时，必须落库完成后才能回复，异常由下方 catch 返回。
                if (request.WaitForSave)
                    await UpdateUnitCacheAsync(scene, request, response);
                else
                    UpdateUnitCacheAsync(scene, request, response).Coroutine();
                reply();
                await ETTask.CompletedTask;
            }
            catch (Exception e)
            {
                response.Error = ErrorCode.ERR_Error;
                response.Message = e.ToString();
                reply();
            }
        }


        private async ETTask UpdateUnitCacheAsync(Scene scene, M2D_SaveUnit request, D2M_SaveUnit response)
        {
            if (request.WaitForSave && request.EntityTypes.Count != request.EntityBytes.Count)
                throw new InvalidOperationException("待保存组件类型与数据数量不一致。");
            DBCacheComponent unitCacheComponent = scene.Domain.GetComponent<DBCacheComponent>();
            using (ListComponent<Entity> entityList = ListComponent<Entity>.Create())
            {
                for (int index = 0; index < request.EntityTypes.Count; ++index)
                {
                    Type type = Game.EventSystem.GetType(request.EntityTypes[index]);
                    Entity entity = (Entity)MongoHelper.FromBson(type, request.EntityBytes[index]);
                    if (request.WaitForSave && (entity == null || entity.Id != request.UnitId || !(entity is IUnitCache)))
                        throw new InvalidOperationException("待保存组件与角色不匹配。");
                    entityList.Add(entity);
                }
                await unitCacheComponent.AddOrUpdate(request.UnitId, entityList);
            }

        }

    }
}
