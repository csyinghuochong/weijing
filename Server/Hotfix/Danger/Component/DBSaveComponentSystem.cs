using System;

using System.Collections.Generic;

namespace ET
{
    [Timer(TimerType.DBSaveTimer)]
    public class DBSaveTimer : ATimer<DBSaveComponent>
    {
        public override void Run(DBSaveComponent self)
        {
            try
            {
                self.SceondCheck();
            }
            catch (Exception e)
            {
                Log.Error($"move timer error: {self.Id}\n{e}");
            }
        }
    }

    [ObjectSystem]
    public class DBSaveComponentAwakeSystem : AwakeSystem<DBSaveComponent>
    {
        public override void Awake(DBSaveComponent self)
        {
            self.DBInterval = -1;
            self.NoFindPath = 0;
            self.EntityChangeTypeSet.Clear();
        }
    }

    [ObjectSystem]
    public class DBSaveComponentDestroySystem : DestroySystem<DBSaveComponent>
    {
        public override void Destroy(DBSaveComponent self)
        {
            TimerComponent.Instance?.Remove(ref self.Timer);
        }
    }

    [ObjectSystem]
    public class UnitGetComponentSystem : GetComponentSystem<Unit>
    {
        public override void GetComponent(Unit unit, Entity componet)
        {
            Type type = componet.GetType();
            
            if (!typeof(IUnitCache).IsAssignableFrom(type))
            {
                return;
            }
            unit.GetComponent<DBSaveComponent>()?.AddChange(type);
        }
    }

    public static class DBSaveComponentSystem
    {
        /// <summary>
        /// 复用通用保存协议，仅保存调用方明确传入的组件，等待数据库保存完成后返回。
        /// 不清空 EntityChangeTypeSet，其他待保存数据仍由原自动保存流程负责。
        /// </summary>
        public static async ETTask SaveComponents(this DBSaveComponent self, params Entity[] components)
        {
            Unit unit = self.GetParent<Unit>();
            M2D_SaveUnit request = new M2D_SaveUnit { UnitId = unit.Id, WaitForSave = true };
            HashSet<Type> savedTypes = new HashSet<Type>();
            foreach (Entity component in components)
            {
                if (component == null || component.IsDisposed || component.Id != unit.Id || !(component is IUnitCache))
                    throw new InvalidOperationException("待保存组件不存在或不属于当前角色。");
                if (!savedTypes.Add(component.GetType())) continue;
                request.EntityTypes.Add(component.GetType().FullName);
                request.EntityBytes.Add(MongoHelper.ToBson(component));
            }
            D2M_SaveUnit response = (D2M_SaveUnit)await ActorMessageSenderComponent.Instance.Call(
                DBHelper.GetDbCacheId(unit.DomainZone()), request);
            if (response.Error != ErrorCode.ERR_Success)
                throw new InvalidOperationException("角色组件尚未保存成功。");
        }
       
        public static void AddChange(this DBSaveComponent self, Type t)
        {
            self.EntityChangeTypeSet.Add(t);
        }

        public static void UpdateCacheDB(this DBSaveComponent self)
        {
            try
            {
                if (self.EntityChangeTypeSet.Count <= 0)
                {
                    return;
                }
                Unit unit = self.GetParent<Unit>();
                if (unit.IsRobot())
                {
                    return;
                }

                long dbCacheId = DBHelper.GetDbCacheId(unit.DomainZone());
                M2D_SaveUnit message = new M2D_SaveUnit() { UnitId = unit.Id };
                foreach (Type type in self.EntityChangeTypeSet)
                {
                    Entity entity = unit.GetComponent(type);
                    if (entity == null || entity.IsDisposed)
                    {
                        continue;
                    }
                    message.EntityTypes.Add(type.FullName);
                    message.EntityBytes.Add(MongoHelper.ToBson(entity));
                }
                if (unit.Id == DBHelper.DebugUnitId)
                {
                    Log.Warning($"{unit.Id}:  {message.EntityTypes.Contains("UserInfoComponent")}  DBHelperSaveBd ");
                }
                self.EntityChangeTypeSet.Clear();
                MessageHelper.CallActor(dbCacheId, message).Coroutine();
            }
            catch (Exception ex)
            {
                Log.Error("更新缓存服Unit数据出错: " + ex.ToString());
            }
        }

        public static void OnRelogin(this DBSaveComponent self, long gateSessionId)
        {
            Unit unit = self.GetParent<Unit>();
            string offLineInfo = $"{unit.DomainZone()}区： " +
               $"unit.id: {unit.GetComponent<UserInfoComponent>().Id} : " +
               $" {unit.GetComponent<UserInfoComponent>().UserInfo.Name} : " +
               $"{TimeHelper.DateTimeNow().ToString()}   二次登陆";

            if (!unit.IsRobot())
            {
                LogHelper.LoginInfo(offLineInfo);
                //需要通知其他服务器吗？
                Log.Debug(offLineInfo);
            }
            unit.GetComponent<UnitGateComponent>().PlayerState = PlayerState.Game;
        }

        public static  void OnOffLine(this DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            string offLineInfo = $"{unit.DomainZone()}区： " +
               $"unit.id: {unit.GetComponent<UserInfoComponent>().Id} : " +
               $" {unit.GetComponent<UserInfoComponent>().UserInfo.Name} : " +
               $"{TimeHelper.DateTimeNow().ToString()}   离线";

            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();

            if (numericComponent.GetAsLong(NumericType.Now_Stall) > 0)
            {
                long stallId = numericComponent.GetAsLong(NumericType.Now_Stall);
                Unit unitstall = unit.GetParent<UnitComponent>().Get(stallId);
                if (unitstall != null)
                {
                    unitstall.AddComponent<DeathTimeComponent, long>(TimeHelper.Hour * 6);
                }
            }

            UserInfoComponent userInfoComponent = unit.GetComponent<UserInfoComponent>();
            DataCollationComponent dataCollationComponent = unit.GetComponent<DataCollationComponent>();
            string oaid = unit.GetComponent<DataCollationComponent>().OAID;
            string lastgametime =   TimeHelper.DateTimeNow().ToString();
            numericComponent.ApplyValue(NumericType.LastGameTime, TimeHelper.ServerNow(), false);
            userInfoComponent.OnOffLine();
            dataCollationComponent.OnOffLine(lastgametime);
            unit.GetComponent<UnitGateComponent>().PlayerState = PlayerState.None;
            if (!unit.IsRobot())
            {
                LogHelper.LoginInfo(offLineInfo);
                Log.Warning(offLineInfo);
                self.UpdateCacheDB();
                DBHelper.UpdateLastGameTime(oaid, 
                    lastgametime,
                    userInfoComponent.UserInfo.AccInfoID,
                    userInfoComponent.RemoteAddress,
                    userInfoComponent.UserInfo.Lv,
                    self.OnLineTime).Coroutine();
            }
        }

        public static void OnLogin(this DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            string offLineInfo = $"{unit.DomainZone()}区： " +
               $"unit.id: {unit.GetComponent<UserInfoComponent>().Id} : " +
               $" {unit.GetComponent<UserInfoComponent>().UserInfo.Name} : " +
               $"{  TimeHelper.DateTimeNow().ToString()}   登录";
            if (!unit.IsRobot())
            {
                LogHelper.LoginInfo(offLineInfo);
                Log.Warning(offLineInfo);
                self.LogTest();
            }
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            //if (numericComponent.GetAsLong(NumericType.LastGameTime) == 0)
            //{
            //    numericComponent.ApplyValue(NumericType.LastGameTime, TimeHelper.ServerNow(), false);
            //}
            numericComponent.ApplyValue(NumericType.LastGameTime, TimeHelper.ServerNow(), false);
            unit.GetComponent<UnitGateComponent>().PlayerState = PlayerState.Game;
        }

        public static void LogTest(this DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit.IsRobot())
            {
                return;
            }
            ActivityComponent activityComponent = unit.GetComponent<ActivityComponent>();
            LogHelper.LogDebug($"活动领取： {activityComponent.ActivityReceiveIds.Count}  {activityComponent.QuTokenRecvive.Count}");
            LogHelper.LogDebug($"活跃任务： {unit.GetComponent<TaskComponent>().TaskCountryList.Count}");
        }

        public static int OnDisconnect(this DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            string offLineInfo = $"{unit.DomainZone()}区： " +
              $"unit.id: {unit.GetComponent<UserInfoComponent>().Id} : " +
              $" {unit.GetComponent<UserInfoComponent>().UserInfo.Name} : " +
              $"{  TimeHelper.DateTimeNow().ToString()}  移除";

            Scene scene = unit.DomainScene();
            int sceneTypeEnum = scene.GetComponent<MapComponent>().SceneTypeEnum;
            if (sceneTypeEnum == SceneTypeEnum.MainCityScene)
            {
                unit.RecordPostion(sceneTypeEnum, ComHelp.MainCityID());
            }
            unit.GetComponent<EnergyComponent>().OnDisconnect();
            TransferHelper.BeforeTransfer(unit, 2);
            if (!unit.IsRobot())
            {
                self.LogTest();
                self.UpdateCacheDB();
                LogHelper.LoginInfo(offLineInfo);
                LogHelper.LogDebug(offLineInfo);
            }

            long unitId = unit.Id;
            UserInfo userInfo = unit.GetComponent<UserInfoComponent>().UserInfo;
            long userId = userInfo.UserId;
            unit.GetParent<UnitComponent>().Remove(unitId);

            Game.EventSystem.Publish(new EventType.PlayerDisconnect() { DomainScene = scene, UnitId = userId });
           
            return ErrorCode.ERR_Success;
        }

        /// <summary>
        /// 异常退出
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static async ETTask OnKickPlayer(this Unit unit, bool other)
        {
            await unit.RemoveLocation();

            if (other)
            {
                //通知Chat服
                await ServerMessageHelper.SendServerMessage(DBHelper.GetChatServerId(unit.DomainZone()), NoticeType.PlayerExit, unit.Id.ToString());
                //通知其他服
            }

            DBSaveComponent dBSaveComponent = unit.GetComponent<DBSaveComponent>();
            if (dBSaveComponent != null)
            {
                dBSaveComponent.OnDisconnect();
            }
            else
            {
                unit.GetParent<UnitComponent>().Remove(unit.Id);
            }
        }

        public static void Activeted(this DBSaveComponent self)
        {
            TimerComponent.Instance?.Remove(ref self.Timer);
            self.Timer = TimerComponent.Instance.NewRepeatedTimer(TimeHelper.Second, TimerType.DBSaveTimer, self);

            //Console.WriteLine($" self.SceondIndex: {self.SceondIndex} ");
        }

        //public static void Check_2(this DBSaveComponent self)
        //{
        //    if (self.LastDBTime == 0)
        //    {
        //        return;
        //    }
        //    if (TimeHelper.ServerNow() - self.LastDBTime >= TimeHelper.Minute)
        //    {
        //        self.Check();
        //    }
        //}

        public static void SceondCheck(this DBSaveComponent self)
        {
            self.SceondIndex++;
            if (self.SceondIndex >= 60)
            { 
                self.SceondIndex = 0;
                self.MinuteCheck();
            }

            Unit unit = self.GetParent<Unit>();
            if (unit.GetComponent<UnitGateComponent>().PlayerState!= PlayerState.None)
            {
                unit.GetComponent<ActivityComponent>().Check();
            }
        }

        public static bool MinuteCheck(this DBSaveComponent self)
        {
            //self.LastDBTime = TimeHelper.ServerNow();
            Unit unit = self.GetParent<Unit>();
            if (self.NoFindPath >= 60)
            {
                self.NoFindPath = 0;
                M2C_KickPlayerMessage m2C_KickPlayer = new M2C_KickPlayerMessage();
                MessageHelper.SendToClient(unit, m2C_KickPlayer);

                Log.Debug($"MinuteCheck:  {unit.DomainZone()} {unit.Id}");
                unit.OnKickPlayer(false).Coroutine();
            }
            self.NoFindPath++;
            int saveInterval = RandomHelper.RandomNumber(20, 30);
            if (self.DBInterval == -1 || self.DBInterval >= saveInterval)
            {
                self.DBInterval = 0;
                self.UpdateCacheDB();
            }
            self.DBInterval++;
            self.OnLineTime++;
            unit.GetComponent<TaskComponent>().Check();
            unit.GetComponent<UserInfoComponent>().Check();
            unit.GetComponent<DataCollationComponent>().Check();
            unit.GetComponent<TitleComponent>().OnCheckTitle(true);
            return false;
        }
    }
}
