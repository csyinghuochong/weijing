using System;
using System.Collections.Generic;
using System.Net;
using System.Web;

namespace ET
{
    public static class LoginHelper
    {

        public static async ETTask<int> Queue(Scene zoneScene, string address)
        {
            Q2C_EnterQueue q2C_EnterGame = null;
            Session queueSession = null;
            
            try
            {
                C2Q_EnterQueue c2Q_EnterQueue= new C2Q_EnterQueue()
                {
                    AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId
                };
                queueSession = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                zoneScene.GetComponent<SessionComponent>().Session = queueSession;
                q2C_EnterGame = (Q2C_EnterQueue)await queueSession.Call(c2Q_EnterQueue);

            }
            catch (Exception e)
            {
                queueSession?.Dispose();
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            queueSession.AddComponent<PingComponent>();
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> Login(Scene zoneScene, string address, string account, string password, bool relink, string token, string thirdLogin, string devivename)
        {
            Log.ILog.Debug($"login: {account}   {password}    {thirdLogin}");
            AccountInfoComponent playerComponent = zoneScene.GetComponent<AccountInfoComponent>();
            if (TimeHelper.ClientNow() - playerComponent.LastTime < 1000)
            {
                return ErrorCode.ERR_OperationOften;
            }
            playerComponent.LastTime = TimeHelper.ClientNow();
            A2C_LoginAccount a2CLoginAccount = null;
            Session accountSession = null;

            try
            {
                //password = MD5Helper.StringMD5(password);
                int age_type = zoneScene.GetComponent<AccountInfoComponent>().Age_Type;
                string deviceid = zoneScene.GetComponent<AccountInfoComponent>().DeviceID;
                string oaid = zoneScene.GetComponent<AccountInfoComponent>().OAID;
                string humeChannel = zoneScene.GetComponent<AccountInfoComponent>().HumeChannel;
                accountSession = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                a2CLoginAccount = (A2C_LoginAccount)await accountSession.Call(new C2A_LoginAccount() { 
                    AccountName = account,
                    Password = password,
                    Token = token,
                    ThirdLogin = thirdLogin, 
                    Relink = relink,
                    age_type = age_type,
                    DeviceID = deviceid,
                    OAID = oaid,
                    DeviceName = devivename,
                    HumeChannel = humeChannel
            });
            }
            catch (Exception e)
            {
                accountSession?.Dispose();
                Log.Error(e.ToString());

#if !NOT_UNITY
                EventType.LoginException.Instance.ZoneScene = zoneScene;
                EventType.LoginException.Instance.Exception = e.ToString();
                EventSystem.Instance.PublishClass(EventType.LoginException.Instance);
#endif

                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CLoginAccount.Error == ErrorCode.ERR_EnterQueue)
            {
                playerComponent.AccountId = a2CLoginAccount.AccountId;
                accountSession?.Dispose();
                Queue(zoneScene, a2CLoginAccount.QueueAddres).Coroutine();
                EventType.EnterQueue.Instance.ErrorCore = a2CLoginAccount.Error;
                EventType.EnterQueue.Instance.AccountId = a2CLoginAccount.AccountId;
                EventType.EnterQueue.Instance.ZoneScene = zoneScene;
                EventType.EnterQueue.Instance.Value = a2CLoginAccount.QueueNumber.ToString();
                Game.EventSystem.PublishClass(EventType.EnterQueue.Instance);
                return a2CLoginAccount.Error;
            }
            if (a2CLoginAccount.Error != ErrorCode.ERR_Success)
            {
                accountSession?.Dispose();
                EventType.LoginError.Instance.ErrorCore = a2CLoginAccount.Error;
                EventType.LoginError.Instance.AccountId = a2CLoginAccount.AccountId;
                EventType.LoginError.Instance.ZoneScene = zoneScene;
                EventType.LoginError.Instance.Value = "0";
                Game.EventSystem.PublishClass(EventType.LoginError.Instance);
                return a2CLoginAccount.Error;
            }

            playerComponent.AccountId = a2CLoginAccount.AccountId;
            playerComponent.Password = password;
            playerComponent.PlayerInfo = a2CLoginAccount.PlayerInfo;
            playerComponent.CreateRoleList = a2CLoginAccount.RoleLists;
            playerComponent.Token = a2CLoginAccount.Token;
            playerComponent.ClintFindPath = a2CLoginAccount.ClintFindPath;
            playerComponent.TaprepRequest = a2CLoginAccount.TaprepRequest;
            playerComponent.TodayCreateRole = a2CLoginAccount.TodayCreateRole;
            playerComponent.RelinkRecord = a2CLoginAccount.RelinkRecord;
            playerComponent.NewRegister = a2CLoginAccount.NewRegister;
            zoneScene.GetComponent<SessionComponent>().Session = accountSession;
            accountSession.AddComponent<PingComponent>();

            int totalrecharge = 0;
            for (int i = 0; i < a2CLoginAccount.PlayerInfo.RechargeInfos.Count; i++)
            {
                totalrecharge += a2CLoginAccount.PlayerInfo.RechargeInfos[i].Amount;
            }
            Log.ILog.Debug($"totalrecharge:{totalrecharge}");

            if (!relink)
            {
                EventType.LoginFinish.Instance.ZoneScene = zoneScene;
                Game.EventSystem.PublishClass(EventType.LoginFinish.Instance);
            }
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> GetRealmKey(Scene zoneScene)
        {
            A2C_GetRealmKey a2CGetRealmKey = null;
            try
            {
                a2CGetRealmKey = (A2C_GetRealmKey)await zoneScene.GetComponent<SessionComponent>().Session.Call(new C2A_GetRealmKey()
                {
                    Token = zoneScene.GetComponent<AccountInfoComponent>().Token,
                    AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId,
                    ServerId = zoneScene.GetComponent<AccountInfoComponent>().ServerId
                });
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CGetRealmKey.Error != ErrorCode.ERR_Success)
            {
                Log.Error(a2CGetRealmKey.Error.ToString());
                return a2CGetRealmKey.Error;
            }

            zoneScene.GetComponent<AccountInfoComponent>().RealmKey = a2CGetRealmKey.RealmKey;
            zoneScene.GetComponent<AccountInfoComponent>().RealmAddress = a2CGetRealmKey.RealmAddress;
            zoneScene.GetComponent<SessionComponent>().Session.GetComponent<PingComponent>().DisconnectType = -1;
            zoneScene.GetComponent<SessionComponent>().Session.Dispose();
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> EnterGame(Scene zoneScene, string devicename, bool relink , int plaform)
        {
            string realmAddress = zoneScene.GetComponent<AccountInfoComponent>().RealmAddress;
            // 1. 连接Realm，获取分配的Gate
            R2C_LoginRealm r2CLogin;
            
            Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(realmAddress));
            try
            {
                r2CLogin = (R2C_LoginRealm)await session.Call(new C2R_LoginRealm()
                {
                    AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId,
                    RealmTokenKey = zoneScene.GetComponent<AccountInfoComponent>().RealmKey
                });
            }
            catch (Exception e)
            {
                Log.Error(e);
                session?.Dispose();
                return ErrorCode.ERR_LoginRealm;
            }
            session?.Dispose();
            if (r2CLogin.Error != ErrorCode.ERR_Success)
            {
                return r2CLogin.Error;
            }

            AccountInfoComponent accountInfoComponent = zoneScene.GetComponent<AccountInfoComponent>();

            if (plaform == 7)
            {
                //r2CLogin.GateAddress:  39.96.194.143:20567
                Log.ILog.Debug($"r2CLogin.GateAddress: plaform == 7 {r2CLogin.GateAddress}");

                string[] ipinfos = r2CLogin.GateAddress.Split(':');
                IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.LogicServerGoogle).AddressList;
                r2CLogin.GateAddress = $"{xxc[0]}:{ipinfos[1]}";
                //HintHelp.GetInstance().ShowHint($"switchip:  {xxc[0]}");
            }
            if (plaform == 1 && ServerHelper.IsBanHaoServer(accountInfoComponent.ServerId)) //版号
            {
                Log.ILog.Debug($"r2CLogin.accountInfoComponent.VersionMode == 2");

                string[] ipinfos = r2CLogin.GateAddress.Split(':');
                IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.LogicServerBanHao).AddressList;
                r2CLogin.GateAddress = $"{xxc[0]}:{ipinfos[1]}";
            }
            Log.ILog.Debug($"r2CLogin.GateAddress:  {r2CLogin.GateAddress}");

            Session gateSession = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(r2CLogin.GateAddress));
            gateSession.AddComponent<PingComponent>();
            zoneScene.GetComponent<SessionComponent>().Session = gateSession;
            // 2. 开始连接Gate
            long currentRoleId = zoneScene.GetComponent<AccountInfoComponent>().CurrentRoleId;
            long accountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId;
            G2C_LoginGameGate g2CLoginGate = null;
            try
            {
                g2CLoginGate = (G2C_LoginGameGate)await gateSession.Call(new C2G_LoginGameGate() { Key = r2CLogin.GateSessionKey, Account = accountId, RoleId = currentRoleId });

            }
            catch (Exception e)
            {
                Log.Error(e);
                zoneScene.GetComponent<SessionComponent>().Session.Dispose();
                return ErrorCode.ERR_NetWorkError;
            }
            if (g2CLoginGate.Error != ErrorCode.ERR_Success)
            {
                zoneScene.GetComponent<SessionComponent>().Session.Dispose();
                return g2CLoginGate.Error;
            }

            //3. 角色正式请求进入游戏逻辑服
            G2C_EnterGame g2CEnterGame = null;
            try
            {
                Log.ILog.Debug($"gateSession:  {gateSession.RemoteAddress}");
                g2CEnterGame = (G2C_EnterGame)await gateSession.Call(new C2G_EnterGame() { 
                    MapId= 1,
                    Relink = relink,
                    UserID = currentRoleId,
                    DeviceName = devicename,
                    Version = OuterOpcode.C2Center_QueryAccountRequest,
                    AccountId = accountId,
                    Platform = plaform,
                    Simulator = accountInfoComponent.Simulator,
                    Root = accountInfoComponent.Root,
                    DeviceID = accountInfoComponent.DeviceID,
                    IsRecharge = accountInfoComponent.GetRecharge(),
                    CurSystemLanguage = accountInfoComponent.CurSystemLanguage,
                    CurSystemRegionCode = accountInfoComponent.CurSystemRegionCode,
                    ByIPRegionCode = accountInfoComponent.ByIPRegionCode,
                    UnityVersion = accountInfoComponent.UnityVersion,
                    BigVersion = accountInfoComponent.BigVersion,   
                    PlatformTwo = accountInfoComponent.PlatformTwo,
                    OAID = accountInfoComponent.OAID,
                });
            }
            catch (Exception e)
            {
                Log.Error(e);
                zoneScene.GetComponent<SessionComponent>().Session.Dispose();
                return ErrorCode.ERR_NetWorkError;
            }

            if (g2CEnterGame.Error != ErrorCode.ERR_Success)
            {
                Log.Error($"g2CEnterGame.Error.:{g2CEnterGame.Error} {accountInfoComponent.Account}");
                return g2CEnterGame.Error;
            }

            if (relink)
            {
                EventType.RelinkSucess.Instance.ZoneScene = zoneScene;
                Game.EventSystem.PublishClass(EventType.RelinkSucess.Instance);
            }
            else
            {
                accountInfoComponent.MyId = g2CEnterGame.MyId;
                accountInfoComponent.IsPopUp = g2CEnterGame.IsPopUp;
                accountInfoComponent.PopUpInfo = g2CEnterGame.PopUpInfo;
                accountInfoComponent.AccountId = g2CEnterGame.AccInfoID > 0 ? g2CEnterGame.AccInfoID : accountInfoComponent.AccountId;
                // 等待场景切换完成[创建了主Unit]
                await zoneScene.GetComponent<ObjectWait>().Wait<WaitType.Wait_SceneChangeFinish>();

                //请求角色数据
                await NetHelper.RequestUserInfo(zoneScene);
                //请求背包数据
                await NetHelper.RequestBagInfo(zoneScene);
                //请求宠物数据
                await NetHelper.RequestAllPets(zoneScene);
                //请求任务数据
                await NetHelper.RequestIniTask(zoneScene);
                //请求技能设置
                await NetHelper.RequestSkillSet(zoneScene);
                //请求好友数据
                await NetHelper.RequestFriendInfo(zoneScene);
                //请求活动数据
                await NetHelper.RequestActivityInfo(zoneScene);
                //成就
                await NetHelper.RequestChengJiuData(zoneScene);
                //家园
                //await NetHelper.RequestJiaYuanInfo(zoneScene);

                int trynumber = 0;
                while (true)
                {
                    trynumber++;

                    if (zoneScene.IsDisposed)
                    {
                        break;
                    }

                    if (ConfigComponent.Instance.IsLoadFinish())
                    {
                        trynumber = 30;
                    }
                    if (trynumber >= 30)
                    {
                        Log.ILog.Debug($"ConfigComponent.Instance.IsLoadFinish");
                        EventType.EnterMapFinish.Instance.ZoneScene = zoneScene;
                        Game.EventSystem.PublishClass(EventType.EnterMapFinish.Instance);
                        break;
                    }
                    await TimerComponent.Instance.WaitAsync(1000);
                }
            }
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<bool> RealName(Scene zoneScene, string address, long accountId, string name, string idCardNO)
        {
            try
            {
                // 创建一个ETModel层的Session
                A2C_RealNameResponse r2CLogin;
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CLogin = (A2C_RealNameResponse)await session.Call(new C2A_RealNameRequest() { AccountId = accountId, IdCardNO = idCardNO, Name = name });
                }
                session.Dispose();

                return r2CLogin.Error == 0;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return false;
            }
        }

        //创建角色
        public static async ETTask<A2C_CreateRoleData> CreateRole(Scene zoneScene, int createOcc, string createName)
        {
            A2C_CreateRoleData g2cCreateRole = null;
            try
            {
                AccountInfoComponent accountInfoComponent = zoneScene.GetComponent<AccountInfoComponent>();
                g2cCreateRole = (A2C_CreateRoleData)await zoneScene.GetComponent<SessionComponent>().Session.Call(new C2A_CreateRoleData()
                {
                    CreateOcc = createOcc,
                    CreateName = createName,
                    AccountId = accountInfoComponent.AccountId,
                    OAID = accountInfoComponent.OAID,
                });
                return g2cCreateRole;
            }
            catch (Exception ex)
            {
                Log.Info(ex.ToString());
                return g2cCreateRole;
            }
        }

        //移除账号
        public static async ETTask<int> DeleteAccount(Scene zoneScene, bool outNet, VersionMode versionCode, string account, string password, int platform, int serverid)
        {
            try
            {
                // 创建一个ETModel层的Session
                Center2C_DeleteAccountResponse r2CRegister;
                IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(!outNet)).AddressList;
                //走的中心服
                string address = outNet ? $"{xxc[0]}:{GetAccountCenterPort(versionCode)}" : $"{ServerHelper.LocalIp}:{GetAccountCenterPort(versionCode)}";
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CRegister = (Center2C_DeleteAccountResponse)await session.Call(new C2Center_DeleteAccountRequest { Account = account, Password = password });
                }
                session.Dispose();
                return ErrorCode.ERR_Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_Error;
            }
        }


        public static async ETTask<int> SendHotUpdatecomplete(Scene zoneScene, bool outNet, VersionMode versionCode)
        {
            try
            {
                // 创建一个ETModel层的Session
                Center2C_HotUpdatecompleteResponse c2Center_Hot;
                IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(!outNet)).AddressList;
                AccountInfoComponent accountInfoComponent = zoneScene.GetComponent<AccountInfoComponent>();
                //走的中心服
                string address = outNet ? $"{xxc[0]}:{GetAccountCenterPort(versionCode)}" : $"{ServerHelper.LocalIp}:{GetAccountCenterPort(versionCode)}";
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    c2Center_Hot = (Center2C_HotUpdatecompleteResponse)await session.Call(new C2Center_HotUpdatecompleteRequest 
                    { 
                        OAID = accountInfoComponent.OAID,
                        Time = TimeHelper.ClientNow()
                });
                }
                session.Dispose();
                return ErrorCode.ERR_Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_Error;
            }
        }

        //注册账号
        public static async ETTask<int> Register(Scene zoneScene, bool outNet,  VersionMode versionCode, string account, string password, int platform, int serverid)
        {
            try
            {
                // 创建一个ETModel层的Session
                Center2C_Register r2CRegister;
                string address = string.Empty;

                //if (versionCode == VersionMode.BanHao)
                //{
                //    address = outNet ? $"47.94.107.92:{GetAccountCenterPort(versionCode)}" : $"{ComHelp.LocalIp}:{GetAccountCenterPort(versionCode)}";
                //}

                IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(!outNet)).AddressList;
                address = outNet ? $"{xxc[0]}:{GetAccountCenterPort(versionCode)}" : $"{ServerHelper.LocalIp}:{GetAccountCenterPort(versionCode)}";

                //走的中心服

                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CRegister = (Center2C_Register)await session.Call(new C2Center_Register() { Account = account, Password = password });
                }
                session.Dispose();

                if (r2CRegister.Error == ErrorCode.ERR_AccountAlreadyRegister)
                {
                    Log.Info($"注册失败,账号已被注册: {account}");
                    return r2CRegister.Error;
                }

                return ErrorCode.ERR_Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_Error;
            }
        }


        //请求公告显示
        public static async ETTask OnNoticeAsync(Scene zoneScene, string address)
        {

            try
            {
                A2C_Notice r2CNotice;
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CNotice = (A2C_Notice)await session.Call(new C2A_Notice() { });
                    zoneScene.GetComponent<AccountInfoComponent>().NoticeText = r2CNotice.Message;
                }
                session.Dispose();

            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        /// <summary>
        /// 账号中心服
        /// </summary>
        /// <param name="versionMode"></param>
        /// <returns></returns>
        public static int GetAccountCenterPort(VersionMode versionMode)
        {
            if (versionMode == VersionMode.Alpha)
            {
                return 20204;
            }
            return 20304;
        }

        //账号服
        public static int GetAccountPort(VersionMode versionMode)
        {
            if (versionMode == VersionMode.Alpha)
            {
                return 20205;
            }
            return 20325;
        }

        public static async ETTask<int> SendSmsVerifyCode(Scene zoneScene, bool innerNet, VersionMode versionMode,  string phoneNum, int platform, int serverid)
        {
            try
            {
                string address = string.Empty;
                if (innerNet)
                {
                    address = $"{ServerHelper.LocalIp}:{GetAccountCenterPort(versionMode)}";
                }
                else
                {
                    IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(innerNet)).AddressList;
                    address = $"{xxc[0]}:{GetAccountCenterPort(versionMode)}";
                }
                
 
                Log.Debug($"address: {address}");

                A2C_SendSmsVerifyCode r2CSelectServer;
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CSelectServer = (A2C_SendSmsVerifyCode)await session.Call(new C2A_SendSmsVerifyCode() { PhoneNumber = phoneNum });
                }
                session.Dispose();
                return r2CSelectServer.Error;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_NetWorkError;
            }
        }

        public static async ETTask<int> CheckSmsVerifyCode(Scene zoneScene, bool innerNet, VersionMode versionMode, string phoneNum, string code, int platform, int serverid)
        {
            try
            {
                string address = string.Empty;
                if (innerNet)
                {
                    address = $"{ServerHelper.LocalIp}:{GetAccountCenterPort(versionMode)}";
                }
                else
                {
                    IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(innerNet)).AddressList;
                    address = $"{xxc[0]}:{GetAccountCenterPort(versionMode)}";
                }
                //IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(innerNet, versionMode)).AddressList;
                //string address = $"{xxc[0]}:{GetAccountCenterPort(versionMode)}";

                A2C_CheckSmsVerifyCode r2CSelectServer;
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CSelectServer = (A2C_CheckSmsVerifyCode)await session.Call(new C2A_CheckSmsVerifyCode() { PhoneNumber = phoneNum, Code =code });
                }
                session.Dispose();
                return r2CSelectServer.Error;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_NetWorkError;
            }
        }

        //请求服务器列表【外网】
        public static async ETTask<int> OnServerListAsyncRelease(Scene zoneScene,VersionMode versionMode, string account, int platform, int serverid)
        {
            try
            {
                IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.GetLogicServer(false)).AddressList;

                string address = $"{xxc[0]}:{GetAccountCenterPort(versionMode)}";
                A2C_ServerList r2CSelectServer;

                Log.ILog.Debug($"address:  {address}");

                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    Log.ILog.Debug($"address session:  {NetworkHelper.ToIPEndPoint(address)} {session.RemoteAddress}");

                    long time_1 = TimeHelper.ClientNow();
                    Log.ILog.Debug($"time_1:  {time_1}");

                    r2CSelectServer = (A2C_ServerList)await session.Call(new C2A_ServerList() { Account = account });
                    CheckServerList(r2CSelectServer.ServerItems, versionMode);

                    long time_2 = TimeHelper.ClientNow();
                    Log.ILog.Debug($"time_2:  {time_2}");
                    Log.ILog.Debug($"time_ping:  {time_2 -time_1}");

                    //存储列表
                    OnRecvServerInfo(zoneScene, r2CSelectServer, platform);
                }
                session.Dispose();
                return r2CSelectServer.Error;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_NetWorkError;
            }
        }

        public static void CheckServerList(List<ServerItem> serverItems, VersionMode versionMode)
        {
            for (int i = serverItems.Count - 1; i >= 0; i--)
            {
                if (versionMode == VersionMode.BanHao)
                {
                    if (!ComHelp.IsBanHaoZone(serverItems[i].ServerId))
                    {
                        serverItems.RemoveAt(i);
                        continue;
                    }
                }
                if (versionMode == VersionMode.Alpha)
                {
                    if (!ComHelp.IsAlphaZone(serverItems[i].ServerId))
                    {
                        serverItems.RemoveAt(i);
                        continue;
                    }
                }
                if (versionMode == VersionMode.Beta)
                {
                    if (ComHelp.IsBanHaoZone(serverItems[i].ServerId)
                    || ComHelp.IsAlphaZone(serverItems[i].ServerId))
                    {
                        serverItems.RemoveAt(i);
                    }
                }

                string[] serverdomain = serverItems[i].ServerIp.Split(':');
                if (!serverdomain[0].Contains("127")
                 && !serverdomain[0].Contains("192")
                 && !serverdomain[0].Contains("39"))
                {
                    if (ServerHelper.IsBanHaoServer(serverItems[i].ServerId))
                    {
                        IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.LogicServerBanHao).AddressList;
                        serverItems[i].ServerIp = $"{xxc[0]}:{serverdomain[1]}";
                    }
                    else if (ServerHelper.IsGoogleServer(serverItems[i].ServerId))
                    {
                        IPAddress[] xxc = Dns.GetHostEntry(ServerHelper.LogicServerGoogle).AddressList;
                        serverItems[i].ServerIp = $"{xxc[0]}:{serverdomain[1]}";
                    }
                    else
                    {
                        IPAddress[] xxc = Dns.GetHostEntry(serverdomain[0]).AddressList;
                        serverItems[i].ServerIp = $"{xxc[0]}:{serverdomain[1]}";
                    }
                }

            }
        }

        public static void OnRecvServerInfo(Scene zoneScene, A2C_ServerList r2CSelectServer ,int platform)
        {
            AccountInfoComponent accountInfoComponent = zoneScene.GetComponent<AccountInfoComponent>();
            accountInfoComponent.TianQiValue = r2CSelectServer.Message;
            accountInfoComponent.AllServerList = r2CSelectServer.ServerItems;
            accountInfoComponent.NoticeVersion = r2CSelectServer.NoticeVersion;
            accountInfoComponent.NoticeText = r2CSelectServer.NoticeText;
            accountInfoComponent.NoticeVersion_EN = r2CSelectServer.NoticeVersion_EN;
            accountInfoComponent.NoticeText_EN = r2CSelectServer.NoticeText_EN;
            accountInfoComponent.SmsVerifyType = r2CSelectServer.SmsVerifyType;
            accountInfoComponent.ShowNotice = r2CSelectServer.ShowNotice;
            //苹果的强制为阿里云
            //if (platform == 20001)
            //{
            //    accountInfoComponent.SmsVerifyType =  1;
            //}
        }

        public static async ETTask<int> OnServerListAsyncDebug(Scene zoneScene, VersionMode versionMode, string account,int platform)
        {
            try
            {
                A2C_ServerList r2CSelectServer;
                string address = $"{ServerHelper.LocalIp}:{GetAccountCenterPort(versionMode)}";
                Session session = zoneScene.GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(address));
                {
                    r2CSelectServer = (A2C_ServerList)await session.Call(new C2A_ServerList() { Account = account });
                    CheckServerList(r2CSelectServer.ServerItems, versionMode);

                    //存储列表
                    OnRecvServerInfo(zoneScene, r2CSelectServer, platform);
                }
                session.Dispose();
                return r2CSelectServer.Error;
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_NetWorkError;
            }

        }

    }
}