using cn.sharesdk.unity3d;
using ET.EventType;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ET
{
	[Event]
	public class YinSiAgree_OnApply: AEventClass<EventType.YinSiAgree>
	{
		protected override void Run(object cls)
		{
			EventType.YinSiAgree args = cls as EventType.YinSiAgree;

			UI uilogin = UIHelper.GetUI(args.ZoneScene, UIType.UILogin);
			if (uilogin != null)
			{
				uilogin.GetComponent<UILoginComponent>().OnYinSiYinSiAgree();
			}
		}
	}


	public class UILoginComponentAwakeSystem : AwakeSystem<UILoginComponent>
	{

		public void TestQulity()
		{
			QualitySettings.vSyncCount = 0;
		}

		public override void Awake(UILoginComponent self)
		{
			try
			{
                bool taptap = false;
                int bigversion = GlobalHelp.GetBigVersion();
				int platform = GlobalHelp.GetPlatform();

                if (GlobalHelp.GetBigVersion() >= 23)
                {
                    Screen.autorotateToLandscapeLeft = true;
                    Screen.autorotateToLandscapeRight = true;
                    Screen.autorotateToPortrait = false;
                    Screen.autorotateToPortraitUpsideDown = false;
                    Screen.orientation = ScreenOrientation.AutoRotation;
                }

                Log.ILog.Debug($"bigversion == {bigversion}   appversionx: {Application.version}");
#if UNITY_IPHONE || UNITY_IOS
				if (bigversion == 26 && Application.version == "2.7.0")
                {
                    self.IOSReview = true;
                }
                else
                {
                    self.IOSReview = false;
                }
				if(Application.version == "10.0.0")
				{
					self.IOSReview = true;
				}
#endif

#if UNITY_ANDROID
				//            if (bigversion < 18)
				//{
				//	string apk_Extension = (platform == 5 || platform == 6) ? "tiktok" : "taptap";
				//                apk_Extension  = apk_Extension  + ".apk";
				//    string apk_Url =	"http://verification.weijinggame.com/weijing/apk/weijing_" + apk_Extension;
				//                Application.OpenURL(apk_Url);	
				//	return;
				//}
#endif

				if (!string.IsNullOrEmpty(Application.unityVersion)  && Application.unityVersion.Contains("2020"))
				{
#if UNITY_IPHONE || UNITY_IOS
					Application.OpenURL("https://apps.apple.com/cn/app/id1510177862");
					return;
#endif

					PopupTipHelp.OpenPopupTip_2(self.ZoneScene(), "系统提示", "请尽快去对应平台下载最新安装包", null).Coroutine();
                }

                self.InitSdk();
				

                Application.runInBackground = true;
                //关闭垂直同步
                libx.Assets.MAX_BUNDLES_PERFRAME = 32;
                // Screen.sleepTimeout = SleepTimeout.NeverSleep;
                self.ZoneScene().GetComponent<MapComponent>().SetMapInfo((int)SceneTypeEnum.LoginScene, 0, 0);
				self.LastLoginTime = 0;
				ReferenceCollector rc = self.GetParent<UI>().GameObject.GetComponent<ReferenceCollector>();
                self.ZhuCe = rc.Get<GameObject>("ZhuCe");
				self.ZhuCe.SetActive(false);
				self.Btn_Return = rc.Get<GameObject>("Btn_Return");
				self.Btn_Return.GetComponent<Button>().onClick.AddListener(() => { self.OnBtn_Return(); });
				
				ButtonHelp.AddListenerEx(self.ZhuCe.transform.Find("Btn_QQ").gameObject, () => { self.OnBtn_QQLogin(); });
                ButtonHelp.AddListenerEx(self.ZhuCe.transform.Find("Btn_WeChat").gameObject, () => { self.OnBtn_WeChatLogin(); });
				ButtonHelp.AddListenerEx(self.ZhuCe.transform.Find("Btn_ZhuCe").gameObject, () => { self.OnBtn_ZhuCe(); });
				ButtonHelp.AddListenerEx(self.ZhuCe.transform.Find("Btn_iPhone").gameObject, () => { self.OnBtn_iPhone(); });
				ButtonHelp.AddListenerEx(self.ZhuCe.transform.Find("Btn_TapTap").gameObject, () => { self.OnBtn_TapTap(); });
                ButtonHelp.AddListenerEx(self.ZhuCe.transform.Find("Btn_Apple").gameObject, () => { self.OnBtn_Apple(); });
                self.ZhuCe.transform.Find("Btn_ZhuCe").gameObject.SetActive(GlobalHelp.IsEditorMode);

                self.ButtonAppleLogin = rc.Get<GameObject>("ButtonAppleLogin");
                self.ButtonTapTapLogin = rc.Get<GameObject>("ButtonTapTapLogin");
                ButtonHelp.AddListenerEx(self.ButtonTapTapLogin, () => { self.OnBtn_TapTap(); });
                ButtonHelp.AddListenerEx(self.ButtonAppleLogin, () => { self.OnBtn_Apple(); });

                self.ButtonAppleLogin.SetActive(platform == 20001);
                self.ButtonTapTapLogin.SetActive(platform == 1);

                self.DeleteAccountBtn = rc.Get<GameObject>("DeleteAccountBtn");
				self.DeleteAccountBtn.SetActive(false);
				ButtonHelp.AddListenerEx(self.DeleteAccountBtn, () => { self.OnDeleteAccountBtn(); });

#if UNITY_ANDROID
                taptap = bigversion >= 15 && platform == 1;
#endif
               
                self.AccountText = rc.Get<GameObject>("AccountText");

				self.AccountText.GetComponent<Text>().text = GlobalHelp.IsBanHaoMode ? "注册账号" : "切换账号";


				if (self.IOSReview && bigversion == 26)
				{

				
#if UNITY_IPHONE || UNITY_IOS
					self.DeleteAccountBtn.SetActive(true);
					self.AccountText.GetComponent<Text>().text = "注册账号";

#endif
				}


                self.ZhuCe.transform.Find("Btn_TapTap").gameObject.SetActive(taptap);
                self.ZhuCe.transform.Find("Btn_Apple").gameObject.SetActive(bigversion >= 21 && platform == 20001);

                Log.ILog.Debug($"self.IOSReview:  {self.IOSReview}  appversion: {Application.version}  bigversion:{bigversion}   platform:{platform}");

                self.YanZheng = rc.Get<GameObject>("YanZheng");
				self.SendYanzheng = rc.Get<GameObject>("SendYanzheng");
				self.IPhone = rc.Get<GameObject>("IPhone");
				self.YanZheng.SetActive(false);
				self.SendYanzheng.SetActive(false);
				self.IPhone.SetActive(false);
				self.ButtonCommitCode = rc.Get<GameObject>("ButtonCommitCode");
				self.ButtonGetCode = rc.Get<GameObject>("ButtonGetCode");
				self.TextPhoneCode = rc.Get<GameObject>("TextPhoneCode");
				self.PhoneNumber = rc.Get<GameObject>("PhoneNumber");
				ButtonHelp.AddListenerEx(self.ButtonCommitCode, () => { self.OnButtonCommitCode(); });
				ButtonHelp.AddListenerEx(self.ButtonGetCode, () => { self.OnButtonGetCode(); });

				self.BanHanNode = rc.Get<GameObject>("BanHanNode");
				self.HideNode = rc.Get<GameObject>("HideNode");

				self.ButtonOtherLogin = rc.Get<GameObject>("ButtonOtherLogin");
				self.ButtonYiJianLogin = rc.Get<GameObject>("ButtonYiJianLogin");
				self.TextPhoneNumber = rc.Get<GameObject>("TextPhoneNumber");
				self.TextPhoneNumber.GetComponent<Text>().text = string.Empty;
                self.ThirdLoginBg = rc.Get<GameObject>("ThirdLoginBg");
				self.YiJianDengLu = rc.Get<GameObject>("YiJianDengLu");
				self.YiJianDengLu.SetActive(false);
				//切换替他登录方式 });
				ButtonHelp.AddListenerEx(self.ButtonOtherLogin, self.OnButtonOtherLogin);
				ButtonHelp.AddListenerEx(self.ButtonYiJianLogin, self.OnButtonYiJianLogin);

				GameObject.Find("Global").GetComponent<SMSSDemo>().CommitCodeSucessHandler = (string text) => { self.OnCommitCodeHandler(text); };
				GameObject.Find("Global").GetComponent<Init>().OnGetPhoneNumHandler = (string text) => { self.OnGetPhoneNum(text); };
                GameObject.Find("Global").GetComponent<Init>().OnGetPermissionsHandler = self.onRequestPermissionsResult;

                self.RealNameButton = rc.Get<GameObject>("RealNameButton");
				self.RealNameButton.GetComponent<Button>().onClick.AddListener(self.OnRealNameButton);

				self.loginBtn = rc.Get<GameObject>("LoginBtn");
				ButtonHelp.AddListenerEx(self.loginBtn, self.OnLogin);

				self.ServerBtn = rc.Get<GameObject>("ServerBtn");
                ButtonHelp.AddListenerEx(self.ServerBtn, self.OnServerBtn);

                self.registerBtn = rc.Get<GameObject>("CreateAccountBtn");
				self.registerBtn.GetComponent<Button>().onClick.AddListener(self.OnRegister);
                self.registerBtn.SetActive(platform != 5 && platform!=8 && platform != 100);

                self.UIAgeTip = rc.Get<GameObject>("UIAgeTip");
				self.UIAgeTip.SetActive(false);

                self.buttonAgeTip = rc.Get<GameObject>("buttonAgeTip");
				self.buttonAgeTip.GetComponent<Button>().onClick.AddListener(self.OnButton_ShowAgeTip);

                self.UIAgeTip.transform.Find("UIAgeTipClose").GetComponent<Button>().onClick.AddListener(self.OnButton_CloseAgeTip);
                self.UIAgeTip.transform.Find("ButtonClose").GetComponent<Button>().onClick.AddListener(self.OnButton_CloseAgeTip);

                self.Account = rc.Get<GameObject>("Account");
				self.Password = rc.Get<GameObject>("Password");

				self.ObjNoticeBtn = rc.Get<GameObject>("NoticeBtn");
				self.ObjSelectBtn = rc.Get<GameObject>("SelectBtn");
				self.SelectServerName = rc.Get<GameObject>("SelectServerName");
				self.TextYanzheng = rc.Get<GameObject>("TextYanzheng");

				self.ObjNoticeBtn.GetComponent<Button>().onClick.AddListener(() => { self.OnNotice(); });
				self.ObjSelectBtn.GetComponent<Button>().onClick.AddListener(() => { self.OnSelectServerList(); });

                if (platform == 7 || GameSettingLanguge.Language != 0)
                {
                    self.registerBtn.SetActive(false);
                    self.ObjNoticeBtn.SetActive(false);
                }


                self.YongHuXieYiClose = rc.Get<GameObject>("YongHuXieYiClose");
				self.YongHuXieYi = rc.Get<GameObject>("YongHuXieYi");
				self.YinSiXieYi = rc.Get<GameObject>("YinSiXieYi");
				self.YinSiXieYiClose = rc.Get<GameObject>("YinSiXieYiClose");
				self.YinSiToggle = rc.Get<GameObject>("YinSiToggle");
				self.TextButton_2 = rc.Get<GameObject>("TextButton_2");
				self.TextButton_1 = rc.Get<GameObject>("TextButton_1");
				self.TextButton_IcpBeiAn = rc.Get<GameObject>("TextButton_IcpBeiAn");

                self.TextYinsiNew = rc.Get<GameObject>("TextYinsiNew").GetComponent<Text>();
				self.TextYinsiNew.gameObject.SetActive(false);
                self.YongHuXieYi.SetActive(false);
				self.YinSiXieYi.SetActive(false);

				self.TextButton_2_2 = rc.Get<GameObject>("TextButton_2_2");
				self.TextButton_2_1 = rc.Get<GameObject>("TextButton_2_1");
				self.YinSiToggle2 = rc.Get<GameObject>("YinSiToggle2");
				self.TextYongHuItem = rc.Get<GameObject>("TextYongHuItem");
				if (platform == 6)
				{
					self.YinSiToggle2.GetComponent<Toggle>().isOn = false;
                    self.ZhuCe.transform.Find("Btn_iPhone").gameObject.SetActive(false);	
                }
                if (platform == 100)
                {
                    self.YinSiToggle.gameObject.SetActive(true);
                    self.YinSiToggle.GetComponent<Toggle>().isOn = false;
                }
				self.TextButton_IcpBeiAn.SetActive(platform == 9);

                self.TextButton_1.GetComponent<Button>().onClick.AddListener(() =>
				{
                    if (platform == 100)
					{
                        UILoginHelper.OpenURL_YonHuText(platform);
					}
					else
					{
                        self.YongHuXieYi.SetActive(true);
                    }
				});
				self.TextButton_2.GetComponent<Button>().onClick.AddListener(() =>
				{
					if (platform == 100 || platform == 7)
					{
                        UILoginHelper.OpenURL_YingSiText(platform);
					}
					else
					{
                        self.YinSiXieYi.SetActive(true);
                    }
				});
				self.TextButton_2_2.GetComponent<Button>().onClick.AddListener(() => { self.YongHuXieYi.SetActive(true); });
				self.TextButton_2_1.GetComponent<Button>().onClick.AddListener(() => { self.YinSiXieYi.SetActive(true); });
				self.YongHuXieYiClose.GetComponent<Button>().onClick.AddListener(() => { self.YongHuXieYi.SetActive(false); });
				self.YinSiXieYiClose.GetComponent<Button>().onClick.AddListener(() => { self.YinSiXieYi.SetActive(false); });
				self.TextButton_IcpBeiAn.GetComponent<Button>().onClick.AddListener(self.OnClickTextButton_IcpBeiAn);

                self.TextYongHuItem.SetActive(false);
                int platForm = GlobalHelp.GetPlatform();
                string pageHtml = UILoginHelper.GetYonHuText(platForm);
                UILoginHelper.ShowTextList(self.TextYongHuItem, pageHtml);

                self.LoginErrorNumber = 0;
				self.Loading = rc.Get<GameObject>("Loading");
				UI uirotate = self.AddChild<UI, string, GameObject>("RightPositionSet", rc.Get<GameObject>("Img_Loading"));
				uirotate.AddComponent<UIRotateComponent>();
				self.UIRotateComponent = uirotate;
				self.Loading.SetActive(false);

				if (GlobalHelp.GetPlatform() == 7 || GameSettingLanguge.Language == 1)
				{
					rc.Get<GameObject>("Img_GameName_ZH").SetActive(false);
					rc.Get<GameObject>("Img_GameName_EN").SetActive(true);
					rc.Get<GameObject>("YinSiButon").SetActive(false);
					rc.Get<GameObject>("Text_DiTip").SetActive(false);
					rc.Get<GameObject>("buttonAgeTip").SetActive(false);
				}
				
				GameSettingLanguge.Instance.InitRandomName().Coroutine();
				self.AccountInfoComponent = self.DomainScene().GetComponent<AccountInfoComponent>();

				if (bigversion >= 18)
				{
					EventType.LoginCheckRoot.Instance.ZoneScene = self.ZoneScene();
					EventSystem.Instance.PublishClass(EventType.LoginCheckRoot.Instance);
				}
				else
				{
					self.AccountInfoComponent.Root = IPHoneHelper.IsRoot() ? 1 : 0;
					self.AccountInfoComponent.Simulator = IPHoneHelper.IsSimulator() ? 1 : 0;	
                }
				self.AccountInfoComponent.BigVersion = bigversion;
				self.AccountInfoComponent.UnityVersion = Application.unityVersion;

             
                pageHtml = UILoginHelper.GetYingSiTextNew(platForm);
                UILoginHelper.ShowTextList(self.TextYinsiNew.gameObject, pageHtml);

                //Game.Scene.GetComponent<SoundComponent>().PlayBgmSound(self.ZoneScene(), (int)SceneTypeEnum.LoginScene);
                self.InitLoginType();
                self.RequestAllServer().Coroutine();

				if (platform == 100 && !string.IsNullOrEmpty(self.Account.GetComponent<InputField>().text))
				{
                    self.YinSiToggle.GetComponent<Toggle>().isOn = true;
                }

                if ((bigversion >= 14 && bigversion < 16) && string.IsNullOrEmpty(PlayerPrefsHelp.GetString("UIYinSi0627")))
                {
                    UIHelper.Create(self.ZoneScene(), UIType.UIYinSi).Coroutine();
					PlayerPrefsHelp.SetString("UIYinSi0627", "1");
                }
#if UNITY_EDITOR
                //if (self.Password.GetComponent<InputField>().text == "6")
                self.AccountInfoComponent.Age_Type = 100;

				//self.TestTapHttp_2().Coroutine();
#endif

                Log.ILog.Debug($"GetBigVersion.:{GlobalHelp.GetBigVersion()}  GetPlatform:{GlobalHelp.GetPlatform()} IsEditorMode:{GlobalHelp.IsEditorMode}");

                if (GlobalHelp.GetBigVersion() >= 21
					&& GlobalHelp.GetPlatform()  == 1)
				{
                    if (GlobalHelp.IsEditorMode)
                    {
						self.OnGetDeviceOAID(SystemInfo.deviceUniqueIdentifier);
                    }
                    else
                    {
                        EventType.TapTapGetOAID.Instance.ZoneScene = self.ZoneScene();
                        Game.EventSystem.PublishClass(EventType.TapTapGetOAID.Instance);
                    }
				}
                // 抖音官服包（Platform==8）读取分包渠道号，登录时随协议上报到游戏服务器。
                // 老包无对应桥接方法，事件处理器内部反射会安全跳过，不会崩溃。
                if (GlobalHelp.GetPlatform() == 8)
                {
                    EventType.GetHumeChannel.Instance.ZoneScene = self.ZoneScene();
                    Game.EventSystem.PublishClass(EventType.GetHumeChannel.Instance);
                }
                if (GlobalHelp.GetBigVersion() >= 24)
                {
                    Log.ILog.Debug("eventType.GetSysRegionInfo.Instance");
                    EventType.GetSysRegionInfo.Instance.ZoneScene = self.ZoneScene();
                    Game.EventSystem.PublishClass(EventType.GetSysRegionInfo.Instance);
                }
                if (GlobalHelp.GetBigVersion() >= 25)
                {
                    Log.ILog.Debug("eventType.NetworkChangeDetector.Instance");
                    EventType.NetworkChangeDetector.Instance.ZoneScene = self.ZoneScene();
                    Game.EventSystem.PublishClass(EventType.NetworkChangeDetector.Instance);
                }

                if (GlobalHelp.VersionMode == VersionMode.BanHao)
				{
					self.registerBtn.SetActive(false);
                    self.ObjNoticeBtn.SetActive(false);
                    self.ServerBtn.SetActive(false);
                }
            }


            catch (Exception E)
			{
				Log.Error(E.ToString());
			}
		}
	}
	
	public static class UILoginComponentSystem
    {

		public static void OnClickTextButton_IcpBeiAn(this UILoginComponent self)
		{
			Application.OpenURL("https://beian.miit.gov.cn/#/Integrated/recordQuery");
		}

        public static void InitSdk(this UILoginComponent self)
		{

            //#if !UNITY_EDITOR
            GameObject sharesdk = GameObject.Find("Global");
            ShareSDK ssdk = sharesdk.GetComponent<ShareSDK>();
            ssdk.authHandler = self.OnAuthResultHandler;
            ssdk.showUserHandler = self.OnGetUserInfoResultHandler;
            self.ssdk = ssdk;
			//MobSDK mobsdk = sharesdk.GetComponent<MobSDK>();
			//#endif


#if UNITY_ANDROID
			if (GlobalHelp.GetPlatform() > 1)
			{
				return;
			}

			bool oldtapsdk = true; // GlobalHelp.GetBigVersion() <= 23;
            if (oldtapsdk)
			{
                EventType.TapTapSdkInit.Instance.ZoneScene = self.ZoneScene();
                EventSystem.Instance.PublishClass(EventType.TapTapSdkInit.Instance);
            }
            else
			{
                EventType.TapTapSdkInit_V20.Instance.ZoneScene = self.ZoneScene();
                EventSystem.Instance.PublishClass(EventType.TapTapSdkInit_V20.Instance);
            }
#endif
        }

        /// <summary>
        /// 返回各平台用户信息
        /// </summary>
        /// <param name="reqID"></param>
        /// <param name="state"></param>
        /// <param name="type"></param>
        /// <param name="result"></param>
        public static void OnGetUserInfoResultHandler(this UILoginComponent self, int reqID, ResponseState state, cn.sharesdk.unity3d.PlatformType type, Hashtable result)
        {
            Log.ILog.Debug("get user info result:");
            Log.ILog.Debug((MiniJSON.jsonEncode(result)));
            Log.ILog.Debug(("get user info sucess ! platform :" + type));
            if (type == cn.sharesdk.unity3d.PlatformType.WeChat)
            {
                Log.ILog.Debug(("get user info:   " + MiniJSON.jsonEncode(self.ssdk.GetAuthInfo(type))));
                if (state == ResponseState.Success)
                {
                    result = self.ssdk.GetAuthInfo(type);
					string openId = string.Empty;
                    string userId = string.Empty;
#if UNITY_ANDROID
                    openId = result["openID"].ToString();  //openID == userID
                    Log.ILog.Debug("get user info openId :" + openId);
                    userId = result["unionID"].ToString();
                    Log.ILog.Debug("get user info userId :" + userId);
#elif UNITY_IPHONE
					openId = result["uid"].ToString();  //openID == userID
					Log.ILog.Debug("get user info openId :" + openId);
					userId = result["token"].ToString();
					Log.ILog.Debug("get user info userId :" + userId);
#endif
                    self.OnGetUserInfo($"wx{openId};wx{userId}");
                }
                else
                {
                    self.OnGetUserInfo("fail");
                }
            }
            if (type == cn.sharesdk.unity3d.PlatformType.QQ)
            {
                Log.ILog.Debug("get user info:   " + MiniJSON.jsonEncode(self.ssdk.GetAuthInfo(type)));
                if (state == ResponseState.Success)
                {
                    result = self.ssdk.GetAuthInfo(type);
					string openId = string.Empty;
                    string userId = string.Empty;
#if UNITY_ANDROID
                    openId = result["unionID"].ToString();
                    userId = result["userID"].ToString();
#elif UNITY_IPHONE
					openId = result["uid"].ToString();
					userId = result["token"].ToString();
#endif
                    Log.ILog.Debug($"openId: {openId}:  userId:{userId}");
                    self.OnGetUserInfo($"qq{openId};qq{userId}");
                }
                else
                {
                    self.OnGetUserInfo("fail");
                }
            }
        }

        /// <summary>
        /// 授权返回
        /// </summary>
        /// <param name="reqID"></param>
        /// <param name="state"></param>
        /// <param name="type"></param>
        /// <param name="result"></param>
        public static void OnAuthResultHandler(this UILoginComponent self, int reqID, ResponseState state, cn.sharesdk.unity3d.PlatformType type, Hashtable result)
		{
			Log.ILog.Debug("OnAuthResultHandler:" + MiniJSON.jsonEncode(result));
			if (state != cn.sharesdk.unity3d.ResponseState.Success)
			{
				self.OnAuthorize("fail");
				return;
			}

			switch (type)
			{
				case cn.sharesdk.unity3d.PlatformType.WeChat:
					self.OnAuthorize($"sucess");
					break;
				case cn.sharesdk.unity3d.PlatformType.QQ:
					self.OnAuthorize($"sucess");
					break;
				default:
					break;
			}
		}

        /// <summary>
        /// 获取各平台用户信息
        /// </summary>
        /// <param name="fenxiangtype"></param>
        public static void GetUserInfo(this UILoginComponent self ,string fenxiangtype)
		{

#if !UNITY_EDITOR
			Log.ILog.Debug($"sharesdk GetUserInfo Request");

			switch (fenxiangtype)
			{
				case "1":
					self.ssdk.GetUserInfo(cn.sharesdk.unity3d.PlatformType.WeChat);
					break;
				case "2":
					self.ssdk.GetUserInfo(cn.sharesdk.unity3d.PlatformType.QQ);
					break;
			}
#else
			string add = fenxiangtype == "1" ? "wx" : "qq";
			self.OnGetUserInfo($"{add}{PhoneNumberHelper.getRandomTel()};{add}{PhoneNumberHelper.getRandomTel()}");
#endif
		}

		public static  void OnDeleteAccountBtn(this UILoginComponent sel)
		{
			UIHelper.Create(sel.ZoneScene(), UIType.UIDeleteAccount).Coroutine();
		}

		public static void OnBtn_Return(this UILoginComponent self)
		{
			if (self.ZhuCe.activeSelf)
			{
				self.ZhuCe.SetActive(false);
				self.ThirdLoginBg.SetActive(false);
				self.HideNode.SetActive(true);
			}
			else
			{
				self.ZhuCe.SetActive(true);
				self.YiJianDengLu.SetActive(false);
				self.IPhone.SetActive(false);
			}
		}

		public static void InitLoginType(this UILoginComponent self)
		{
            string lastloginType = PlayerPrefsHelp.GetString(PlayerPrefsHelp.LastLoginType);
			if (string.IsNullOrEmpty(lastloginType))
			{
				self.LoginType =  LoginTypeEnum.PhoneNumLogin.ToString();    //默认手机号一键登录
			}
			else
			{
				self.LoginType = lastloginType;
			}
			self.LoginType = GlobalHelp.IsBanHaoMode ? LoginTypeEnum.RegisterLogin.ToString() : self.LoginType;
			if (self.IOSReview && GlobalHelp.GetBigVersion() == 26)
			{
#if UNITY_IPHONE || UNITY_IOS
			self.LoginType =  LoginTypeEnum.RegisterLogin.ToString();
#endif
			}

            //抖音只有一个登录方式
            if (GlobalHelp.GetBigVersion() >= 17 && GlobalHelp.GetPlatform() == 5)
            {
#if UNITY_ANDROID
                self.LoginType = LoginTypeEnum.TikTok.ToString();

                //self.ThirdLoginBg.SetActive(false);
                //self.ZhuCe.SetActive(false);
                //self.YiJianDengLu.SetActive(true);
                //self.Account.SetActive(true);
                //self.Password.SetActive(true);
                //self.HideNode.SetActive(false);
#endif
            }
            if (GlobalHelp.GetBigVersion() >= 23 && (GlobalHelp.GetPlatform() == 7 || GlobalHelp.GetPlatform() == 10))
            {
                self.LoginType = LoginTypeEnum.Google.ToString();

                self.ThirdLoginBg.SetActive(false);
                self.ZhuCe.SetActive(false);
                self.YiJianDengLu.SetActive(false);
                self.Account.SetActive(false);
                self.Password.SetActive(false);
                self.HideNode.SetActive(true);
            }
            if (GlobalHelp.GetBigVersion() >= 23 && GlobalHelp.GetPlatform() == 8)
            {
                self.LoginType = LoginTypeEnum.TikTok.ToString();

                self.ThirdLoginBg.SetActive(false);
                self.ZhuCe.SetActive(false);
                self.YiJianDengLu.SetActive(false);
                self.Account.SetActive(false);
                self.Password.SetActive(false);
                self.HideNode.SetActive(true);
            }

            if (GlobalHelp.GetBigVersion() >= 23 && GlobalHelp.GetPlatform() == 100)
			{
                self.LoginType = LoginTypeEnum.QuDao.ToString();

                self.ThirdLoginBg.SetActive(false);
                self.ZhuCe.SetActive(false);
                self.YiJianDengLu.SetActive(false);
                self.Account.SetActive(false);
                self.Password.SetActive(false);
                self.HideNode.SetActive(true);
            }

            if (GlobalHelp.GetBigVersion() >= 27 && GlobalHelp.GetPlatform() == 9)
            {
                self.LoginType = LoginTypeEnum.XiaoQi.ToString();

                self.ThirdLoginBg.SetActive(false);
                self.ZhuCe.SetActive(false);
                self.YiJianDengLu.SetActive(false);
                self.Account.SetActive(false);
                self.Password.SetActive(false);
                self.HideNode.SetActive(true);

                // 切换小号回到登录后，自动再调一次小7登录拿新 token
                self.TryX7ReloginAfterSwitch();
            }

			self.Account.GetComponent<InputField>().text = PlayerPrefsHelp.GetString(PlayerPrefsHelp.LastAccount(self.LoginType));
			self.Password.GetComponent<InputField>().text = PlayerPrefsHelp.GetString(PlayerPrefsHelp.LastPassword(self.LoginType));

            Log.ILog.Debug($"InitLoginType, lastloginType:  {lastloginType} self.LoginType :{self.LoginType}  ");
            Log.ILog.Debug($"InitLoginType, Account:  {self.Account.GetComponent<InputField>().text} Password :{self.Password.GetComponent<InputField>().text}  ");

            self.ServerBtn.SetActive( GMHelp.GmAccount.Contains(self.Account.GetComponent<InputField>().text) );
        }

        public static void TryX7ReloginAfterSwitch(this UILoginComponent self)
        {

#if XiaoQi9
            if (GlobalHelp.GetPlatform() != 9 || !X7LoginHelper.PendingRelogin)
            {
                return;
            }


            X7LoginHelper.PendingRelogin = false;
            Log.ILog.Debug("TryX7ReloginAfterSwitch: XiaoQiSignIn");
            EventType.XiaoQiSignIn.Instance.ZoneScene = self.ZoneScene();
            EventType.XiaoQiSignIn.Instance.AccesstokenHandler = (string text) => { self.OnX7LoginSuccessHandler(text).Coroutine(); };
            EventSystem.Instance.PublishClass(EventType.XiaoQiSignIn.Instance);
#endif
		}

        //public const int RegisterLogin = 0;     //注册账号登录
        //public const int WeixLogin = 1;         //微信登录
        //public const int QQLogin = 2;           //QQ登录
        //public const int PhoneCodeLogin = 3;         //短信验证吗登录
        //public const int PhoneNumLogin = 4;        //手机号登录
        //public const int TapTap = 5;                //taptap登录
        public static void UpdateLoginType(this UILoginComponent self)
		{
			Log.ILog.Debug($"UpdateLoginType : {self.LoginType}");

			self.AccountReversal = string.Empty;
			self.ThirdLoginBg.SetActive(true);
			self.YiJianDengLu.SetActive(int.Parse(self.LoginType) == LoginTypeEnum.PhoneNumLogin);
			string lastAccount = PlayerPrefsHelp.GetString(PlayerPrefsHelp.LastAccount(self.LoginType));

			bool uppos = GlobalHelp.IsBanHaoMode || LoginTypeEnum.RegisterLogin.ToString() == self.LoginType;
			if (self.IOSReview && GlobalHelp.GetBigVersion() == 26)
			{
#if UNITY_IPHONE || UNITY_IOS
			uppos = true;
#endif
			}

			self.BanHanNode.transform.localPosition = uppos ? new Vector3(0f, -20f, 0f) : new Vector3(0f,160f,0f);
            if (self.YiJianDengLu.activeSelf)
			{
#if UNITY_IPHONE || UNITY_IOS
				self.YiJianDengLu.transform.Find("ButtonYiJianLogin").gameObject.SetActive(false);
				self.YiJianDengLu.transform.Find("ButtonOtherLogin").transform.localPosition = new Vector3(0f,-37f,0f);
#endif
            }

            switch (int.Parse(self.LoginType))
			{
				case LoginTypeEnum.RegisterLogin:
					self.ZhuCe.SetActive(false);
					self.ThirdLoginBg.SetActive(false);
					self.Account.SetActive(true);
					self.Password.SetActive(true);
					self.HideNode.SetActive(true);
					break;
				case LoginTypeEnum.WeixLogin:
				case LoginTypeEnum.QQLogin:
					self.GetUserInfo(self.LoginType);
					break;
				case LoginTypeEnum.TapTap:
					if (GlobalHelp.IsEditorMode)
					{
						self.OnGetTapUserInfo("taptaptest");
                    }
					else
					{
                        EventType.TapTapLogin.Instance.ZoneScene = self.ZoneScene();
                        EventType.TapTapLogin.Instance.LoginType = self.LoginType;
                        EventSystem.Instance.PublishClass(EventType.TapTapLogin.Instance);
                    } 
                    //self.GetTapUserInfo(self.LoginType).Coroutine();
                    //               if (GlobalHelp.GetBigVersion() <= 23)
                    //{

                    //}
                    //else
                    //{
                    //                   self.GetTapUserInfo_2(self.LoginType).Coroutine();
                    //               }
                    break;
				case LoginTypeEnum.QuDao:
                    self.ThirdLoginBg.SetActive(false);
#if !UNITY_EDITOR
					EventType.QuDaoLoginRequest.Instance.ZoneScene = self.ZoneScene();
                    EventSystem.Instance.PublishClass(EventType.QuDaoLoginRequest.Instance);
#endif
                    break;
				case LoginTypeEnum.TikTok:
                    self.ThirdLoginBg.SetActive(false);
					if (GlobalHelp.GetPlatform() == 5)
					{
						Log.ILog.Debug($"GlobalHelp.GetPlatform() == 5");
#if !UNITY_EDITOR
						EventType.TikTokGetAccesstoken.Instance.ZoneScene = self.ZoneScene();
						EventSystem.Instance.PublishClass(EventType.TikTokGetAccesstoken.Instance);
#endif
                    }
                    if (GlobalHelp.GetPlatform() == 8)
                    {

                        Log.ILog.Debug($"GlobalHelp.GetPlatform() == 8");
#if !UNITY_EDITOR
                        EventType.TikTokGetAuthorizeCode.Instance.ZoneScene = self.ZoneScene();
                        EventSystem.Instance.PublishClass(EventType.TikTokGetAuthorizeCode.Instance);
#endif
                    }
                    break;;
                case LoginTypeEnum.Google:
                    self.ThirdLoginBg.SetActive(false);
                    EventType.GoogleSignIn.Instance.ZoneScene = self.ZoneScene();
                    EventType.GoogleSignIn.Instance.AccesstokenHandler = (string text) => { self.OnRecvGoogleSignIn(text); };
                    EventSystem.Instance.PublishClass(EventType.GoogleSignIn.Instance);
                    break;
				case LoginTypeEnum.XiaoQi:
                    self.ThirdLoginBg.SetActive(false);
                    EventType.XiaoQiSignIn.Instance.ZoneScene = self.ZoneScene();
                    EventType.XiaoQiSignIn.Instance.AccesstokenHandler = (string text) => { self.OnX7LoginSuccessHandler(text).Coroutine(); };
                    EventSystem.Instance.PublishClass(EventType.XiaoQiSignIn.Instance);
                    break;
                case LoginTypeEnum.PhoneCodeLogin:
					if (string.IsNullOrEmpty(lastAccount))
					{
						self.ZhuCe.SetActive(false);
						self.IPhone.SetActive(true);
						self.HideNode.SetActive(false);
						self.SendYanzheng.SetActive(true);
						self.YanZheng.SetActive(false);
                        GlobalHelp.OnButtonGetPhoneNum();
                    }
					else
					{
						self.OnCommitCodeHandler(lastAccount);
					}
					break;
				case LoginTypeEnum.PhoneNumLogin:
					if (string.IsNullOrEmpty(lastAccount))
					{
						//GlobalHelp.OnButtonGetPhoneNum();
					}
					else
					{
						self.OnGetPhoneNum(lastAccount);
						//self.OnButtonYiJianLogin();
					}
					break;
                case LoginTypeEnum.Apple:
                    EventType.AppleSignIn.Instance.ZoneScene = self.ZoneScene();
					EventType.AppleSignIn.Instance.Account = lastAccount;
                    EventType.AppleSignIn.Instance.AppleSignInHandler = (string text) => { self.OnGetAppleSignInfo(text); };
                    EventSystem.Instance.PublishClass(EventType.AppleSignIn.Instance);
                    break;
            }
		}


        public static string GetPhoneZone(this UILoginComponent self)
		{
			return "86";
		}

		public static void OnButtonOtherLogin(this UILoginComponent self)
		{
            if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
            {
                FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
                return;
            }
            self.ThirdLoginBg.SetActive(true);
			self.YiJianDengLu.SetActive(false);
			self.ZhuCe.SetActive(true);
			self.HideNode.SetActive(false);
		}

        public static void onRequestPermissionsResult(this UILoginComponent self, string permissons)
        {
            Log.ILog.Debug($"UILoginComponent.onRequestPermissionsResultx: {permissons}");
           
			if (permissons.Contains("READ_PHONE_NUMBERS_1") )
			{
				self.CalltGetPhoneNum().Coroutine();
			}
			else
			{
				Log.ILog.Debug($"UILoginComponent.valus.no valid"); 
            }
        }

		public static async ETTask CalltGetPhoneNum(this UILoginComponent self)
		{
			await TimerComponent.Instance.WaitAsync(100);
            Log.ILog.Debug($"UILoginComponent.CalltGetPhoneNum");
            GlobalHelp.OnButtonGetPhoneNum();
        }

        public static void OnGetPhoneNum(this UILoginComponent self, string phoneNum)
        {
            if (self.LoginType == LoginTypeEnum.PhoneNumLogin.ToString())
			{
				if (string.IsNullOrEmpty(phoneNum) || phoneNum.Length < 10)
				{
					FloatTipManager.Instance.ShowFloatTip("请选择其他登录方式！");
					return;
				}

                self.TextPhoneNumber.GetComponent<Text>().text = phoneNum;
                self.Account.GetComponent<InputField>().text = phoneNum;
                self.Password.GetComponent<InputField>().text = self.LoginType;
                self.ZhuCe.SetActive(false);
                self.YiJianDengLu.SetActive(false);
                self.ThirdLoginBg.SetActive(false);
                self.Account.SetActive(false);
                self.Password.SetActive(false);
            }

			if (self.LoginType == LoginTypeEnum.PhoneCodeLogin.ToString())
			{
				self.PhoneNumber.GetComponent<InputField>().text = phoneNum;
            }
        }

        public static void OnButtonYiJianLogin(this UILoginComponent self)
        {
            if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
            {
                FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
                return;
            }
            string phoneNum = self.TextPhoneNumber.GetComponent<Text>().text;
            if (string.IsNullOrEmpty(phoneNum))
            {
				GlobalHelp.OnButtonGetPhoneNum();
                return;
            }
        }

		public static void ShowNotice(this UILoginComponent self)
		{
			AccountInfoComponent accountInfoComponent = self.ZoneScene().GetComponent<AccountInfoComponent>();

			if (!accountInfoComponent.ShowNotice)
			{
				return;
			}

			if (GameSettingLanguge.Language == 0)
			{
				string noticeVersion = accountInfoComponent.NoticeVersion;
				if (noticeVersion != PlayerPrefsHelp.GetString(PlayerPrefsHelp.WJa_LastNotice))
				{
					PlayerPrefsHelp.SetString(PlayerPrefsHelp.WJa_LastNotice, noticeVersion);
					self.OnNotice();
				}
			}
			else
			{
                string noticeVersion_EN = accountInfoComponent.NoticeVersion_EN;
                if (noticeVersion_EN != PlayerPrefsHelp.GetString(PlayerPrefsHelp.WJa_LastNotice_EN))
                {
                    PlayerPrefsHelp.SetString(PlayerPrefsHelp.WJa_LastNotice_EN, noticeVersion_EN);
                    self.OnNotice();
                }
            }
		}

		public static async ETTask RequestAllServer(this UILoginComponent self)
		{
			//请求服务器列表信息s
			try
			{
				int erroCode = ErrorCode.ERR_Success;
				long instanceid = self.InstanceId;
				string account = self.Account.GetComponent<InputField>().text;
				int platform = GlobalHelp.GetPlatform();
                if (GlobalHelp.IsOutNetMode)
				{
					erroCode = await LoginHelper.OnServerListAsyncRelease(self.DomainScene(), GlobalHelp.VersionMode, account, platform, 0);
				}
				else
				{
					erroCode = await LoginHelper.OnServerListAsyncDebug(self.DomainScene(), GlobalHelp.VersionMode, account	, platform);
				}
				if (instanceid != self.InstanceId)
				{
					return;
				}
				if (erroCode == ErrorCode.ERR_StopServer)
				{
					//FloatTipManager.Instance.ShowFloatTip(self.GetGongGaoText());
					PopupTipHelp.OpenPopupTip_3( self.ZoneScene(), "系统提示" , UILoginHelper.GetGongGaoText(), null).Coroutine();
                    return;
                }
				if (erroCode != ErrorCode.ERR_Success)
				{
					string msg = Application.internetReachability == NetworkReachability.NotReachable ? "请检查网络！: " : UILoginHelper.GetGongGaoText();
                    PopupTipHelp.OpenPopupTip_3(self.ZoneScene(), "系统提示", msg, null).Coroutine();
                    return;
				}
				self.ShowNotice();

				ServerItem serverItem = self.AccountInfoComponent.AllServerList[self.AccountInfoComponent.AllServerList.Count - 1];
				List<int> myids = new List<int>();
				int myserver = PlayerPrefsHelp.GetInt(PlayerPrefsHelp.MyServerID);
				myserver = ServerHelper.GetNewServerId(myserver);

				for (int i = 0; i < self.AccountInfoComponent.AllServerList.Count; i++)
				{
					if (self.AccountInfoComponent.AllServerList[i].ServerId == myserver)
					{
						serverItem = self.AccountInfoComponent.AllServerList[i];
						myids.Add(serverItem.ServerId);
						break;
					}
				}
				self.OnSelectServer(serverItem);
                self.UpdateLoginType();
            }
			catch (Exception ex)
			{
				Log.Debug(ex.ToString());
				FloatTipManager.Instance.ShowFloatTip("请检查网络！: ");
			}
		}

		public static void OnRealNameButton(this UILoginComponent self)
		{
			UIHelper.Create( self.DomainScene(), UIType.UIRealName ).Coroutine();
		}

		public static void OnBtn_QQLogin(this UILoginComponent self)
		{
			if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
			{
				FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
				return;
			}

			self.LoginType = LoginTypeEnum.QQLogin.ToString();
			self.UpdateLoginType();
		}

		public static void OnBtn_Apple(this UILoginComponent self)
		{
            if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
            {
                FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
                return;
            }
            PlayerPrefs.DeleteKey("AppleUserId");
            self.LoginType = LoginTypeEnum.Apple.ToString();
            self.UpdateLoginType();
        }

        public static void OnBtn_TapTap(this UILoginComponent self)
        {
            if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
            {
                FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
                return;
            }
            self.LoginType = LoginTypeEnum.TapTap.ToString();
            self.UpdateLoginType();
        }

        public static void OnBtn_WeChatLogin(this UILoginComponent self)
		{
			if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
			{
				FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
				return;
			}
			self.LoginType = LoginTypeEnum.WeixLogin.ToString();
			self.UpdateLoginType();
		}

		public static void OnBtn_ZhuCe(this UILoginComponent self)
		{
			if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
			{
				FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
				return;
			}
			self.LoginType = LoginTypeEnum.RegisterLogin.ToString();
			UIHelper.Create(self.DomainScene(), UIType.UIRegister).Coroutine();
			self.UpdateLoginType();
		}

		public static void OnBtn_iPhone(this UILoginComponent self)
		{
			if (!self.YinSiToggle2.GetComponent<Toggle>().isOn)
			{
				FloatTipManager.Instance.ShowFloatTip("请选勾选用户隐私协议！");
				return;
			}
			self.LoginType = LoginTypeEnum.PhoneCodeLogin.ToString();

			self.UpdateLoginType();
		}

        public static void OnShareHandler(this UILoginComponent self, bool share)
		{ 
			
		}

		/// <summary>
		/// 各平台授权
		/// </summary>
		/// <param name="fenxiangtype"></param>
		public static void Authorize(this UILoginComponent self, string fenxiangtype)
		{
			switch (fenxiangtype)
			{
				case "1":
					self.ssdk.Authorize(cn.sharesdk.unity3d.PlatformType.WeChat);
					break;
				case "2":
					self.ssdk.Authorize(cn.sharesdk.unity3d.PlatformType.QQ);
					break;
			}
		}

        public static void OnGetTapUserInfo(this UILoginComponent self, string platinfo)
        {
            if (string.IsNullOrEmpty(platinfo))
            {
                return;
            }

			self.AccountReversal = StringBuilderHelper.Encrypt(platinfo);
            self.Account.GetComponent<InputField>().text = platinfo;
            self.Password.GetComponent<InputField>().text = self.LoginType;
            self.ZhuCe.SetActive(false);
            self.YiJianDengLu.SetActive(false);
            self.ThirdLoginBg.SetActive(false);
            self.Account.SetActive(false);
            self.Password.SetActive(false);
            self.HideNode.SetActive(true);
        }

		public static async ETTask OnX7LoginSuccessHandler(this UILoginComponent self, string tokenkey)
		{
			Log.ILog.Debug($"OnX7LoginSuccessHandler, tokenkey: {tokenkey}");

            if (string.IsNullOrEmpty(tokenkey))
            {
                FloatTipManager.Instance.ShowFloatTip($"获取用户信息失败， 请选择其他登陆方式！");
                return;
            }

            self.LoginType = LoginTypeEnum.XiaoQi.ToString();


			if (GlobalHelp.IsInnerNetMode)
			{
				self.AccountReversal = StringBuilderHelper.Encrypt(tokenkey);
                self.Account.GetComponent<InputField>().text = tokenkey;
                self.Password.GetComponent<InputField>().text = self.LoginType;
                self.ZhuCe.SetActive(false);
                self.YiJianDengLu.SetActive(false);
                self.ThirdLoginBg.SetActive(false);
                self.Account.SetActive(false);
                self.Password.SetActive(false);
                self.HideNode.SetActive(true);
                self.AccountInfoComponent.Age_Type = 100;
                return;
			}


			C2A_XiaoQiCheckLogin c2A_XiaoQiCheckLogin = new C2A_XiaoQiCheckLogin();
            c2A_XiaoQiCheckLogin.tokenkey = tokenkey;

            Session accountSession = self.ZoneScene().GetComponent<NetKcpComponent>().Create(NetworkHelper.ToIPEndPoint(self.ServerInfo.ServerIp));
            A2C_XiaoQiCheckLogin a2C_TikTokVerifyUser = (A2C_XiaoQiCheckLogin)await accountSession.Call(c2A_XiaoQiCheckLogin);
            if (a2C_TikTokVerifyUser.Error != ErrorCode.ERR_Success)
            {
                self.ZoneScene().GetComponent<AccountInfoComponent>().Age_Type = -1;
                self.Account.GetComponent<InputField>().text = string.Empty;
                self.Password.GetComponent<InputField>().text = string.Empty;
                FloatTipManager.Instance.ShowFloatTip("小7登录验证失败！");
				return;	
            }


            X7CheckLoginResponse response = JsonHelper.FromJson<X7CheckLoginResponse>(a2C_TikTokVerifyUser.longResule);
            if (response == null || response.errno != 0 || response.data == null || string.IsNullOrEmpty(response.data.guid))
            {
                self.ZoneScene().GetComponent<AccountInfoComponent>().Age_Type = -1;
                self.Account.GetComponent<InputField>().text = string.Empty;
                self.Password.GetComponent<InputField>().text = string.Empty;

                string errMsg = response?.errormsg;
                FloatTipManager.Instance.ShowFloatTip(string.IsNullOrEmpty(errMsg) ? "小7登录验证失败" : errMsg);
                return;
            }

            self.ZoneScene().GetComponent<AccountInfoComponent>().Age_Type = 100;
         
            string guid = response.data.guid;
            Log.ILog.Debug($"X7CheckLogin success, guid: {guid}, username: {response.data.username}");

            self.AccountReversal = StringBuilderHelper.Encrypt(guid);
            self.Account.GetComponent<InputField>().text = guid;
            self.Password.GetComponent<InputField>().text = self.LoginType;
            self.ZhuCe.SetActive(false);
            self.YiJianDengLu.SetActive(false);
            self.ThirdLoginBg.SetActive(false);
            self.Account.SetActive(false);
            self.Password.SetActive(false);
            self.HideNode.SetActive(true);
            self.AccountInfoComponent.Age_Type = 100;
            Log.ILog.Debug($"OnX7LoginSuccessHandler: guid={guid}, loginType={self.LoginType}");
        }

        public static void OnRecvGoogleSignIn(this UILoginComponent self, string appuserinfo)
        {
            if (string.IsNullOrEmpty(appuserinfo))
            {
                FloatTipManager.Instance.ShowFloatTip($"获取用户信息失败， 请选择其他登陆方式！");
                return;
            }
            self.LoginType = LoginTypeEnum.Google.ToString();
            self.Account.GetComponent<InputField>().text = appuserinfo;
			self.Password.GetComponent<InputField>().text = self.LoginType;
            self.ZhuCe.SetActive(false);
            self.YiJianDengLu.SetActive(false);
            self.ThirdLoginBg.SetActive(false);
            self.Account.SetActive(false);
            self.Password.SetActive(false);
            self.HideNode.SetActive(true);
			self.AccountInfoComponent.Age_Type = 100;
			Log.ILog.Debug($"OnRecvGoogleSignIn:  {appuserinfo}  {self.LoginType}");
        }


        public static void OnGetAppleSignInfo(this UILoginComponent self,  string appuserinfo)
		{
			if (string.IsNullOrEmpty(appuserinfo))
			{
                FloatTipManager.Instance.ShowFloatTip($"获取用户信息失败， 请选择其他登陆方式！");
                return;
            }

            self.LoginType = LoginTypeEnum.Apple.ToString();
            self.Account.GetComponent<InputField>().text = appuserinfo;
            self.Password.GetComponent<InputField>().text = self.LoginType;
            self.ZhuCe.SetActive(false);
            self.YiJianDengLu.SetActive(false);
            self.ThirdLoginBg.SetActive(false);
            self.Account.SetActive(false);
            self.Password.SetActive(false);
            self.HideNode.SetActive(true);
        }

        //QQ/WeiXin Login
        public static void OnGetUserInfo(this UILoginComponent self, string platinfo)
		{
			if (platinfo == "fail" || string.IsNullOrEmpty(platinfo) )
			{
				FloatTipManager.Instance.ShowFloatTip($"获取用户信息失败: {platinfo}");
				self.Authorize(self.LoginType);
				return;
			}

            string[] planids = platinfo.Split(';');  //openid, unionid
            if (self.LoginType != "1" && self.LoginType != "2")
			{
                if (planids[0].Contains("wx"))
                {
                    self.LoginType = "1";
                }
                if (planids[0].Contains("qq"))
				{
					self.LoginType = "2";
                }
            }
			self.AccountReversal = StringBuilderHelper.Encrypt(planids[0]);	
			self.Account.GetComponent<InputField>().text = planids[0];
			self.Password.GetComponent<InputField>().text = self.LoginType;
			self.ZhuCe.SetActive(false);
			self.YiJianDengLu.SetActive(false);
			self.ThirdLoginBg.SetActive(false);
			self.Account.SetActive(false);
			self.Password.SetActive(false);
			self.HideNode.SetActive(true);
		}

		public static void OnAuthorize(this UILoginComponent self, string platinfo)
		{
			if (platinfo == "fail" || string.IsNullOrEmpty(platinfo))
			{
                FloatTipManager.Instance.ShowFloatTip($"授权失败: {platinfo}");
                //self.Authorize(self.LoginType);
			}
			else
			{
				self.GetUserInfo(self.LoginType);
			}
			//string[] planids = platinfo.Split(';');  //openid, unionid
			//self.Account.GetComponent<InputField>().text = planids[0];
			//self.Password.GetComponent<InputField>().text = self.LoginType;
			//self.RequestLogin(planids[0], self.LoginType,self.LoginType).Coroutine();
			//Log.ILog.Debug($"Login: {planids[0]} {self.LoginType}");
		}


        public static void OnButtonGetCode(this UILoginComponent self)
        {
            string phoneNum = self.PhoneNumber.GetComponent<InputField>().text;
            if (string.IsNullOrEmpty(phoneNum) || phoneNum.Length < 3)
            {
                return;
            }

            string head = phoneNum.Substring(0, 3);
            if (GMHelp.IllegalPhone.Contains(head))
            {
                FloatTipManager.Instance.ShowFloatTip("此号码不支持注册,请使用其他方式登录游戏！");
                return;
            }
			//if (GMHelp.LianTongPhone.Contains(head))
			//{
			//	self.ZoneScene().GetComponent<AccountInfoComponent>().SmsVerifyType = 1;
   //         }

            if (self.ZoneScene().GetComponent<AccountInfoComponent>().SmsVerifyType == 0)
            {
                GlobalHelp.OnButtonGetCode(phoneNum);
            }
            else
            {
                LoginHelper.SendSmsVerifyCode(self.ZoneScene(), GlobalHelp.IsInnerNetMode,  GlobalHelp.VersionMode, phoneNum, GlobalHelp.GetPlatform(), 0).Coroutine();
            }

            self.TextYanzheng.GetComponent<Text>().text = $"已向手机号{phoneNum}发送短信验证";
            self.SendYanzheng.SetActive(false);
            self.YanZheng.SetActive(true);
        }

        public static void OnButtonCommitCode(this UILoginComponent self)
		{
            string phone = self.PhoneNumber.GetComponent<InputField>().text;
            string code = self.TextPhoneCode.GetComponent<InputField>().text;

			if (self.ZoneScene().GetComponent<AccountInfoComponent>().SmsVerifyType == 0)
			{
				if (GlobalHelp.IsEditorMode)
				{
#if UNITY_EDITOR
					self.OnCommitCodeHandler(phone);
					return;
#endif
				}
				else
				{
					GlobalHelp.OnButtonCommbitCode(self.OnCommitCodeHandler, phone, code);
				}
			}
			else
			{
				self.CheckSmsVerifyCode(phone, code).Coroutine();
            }
		}

		private static async ETTask CheckSmsVerifyCode(this UILoginComponent self, string phone, string code)
        {
			int errorcode = await LoginHelper.CheckSmsVerifyCode(self.ZoneScene(), GlobalHelp.IsInnerNetMode, GlobalHelp.VersionMode, phone, code, GlobalHelp.GetPlatform(), 0);
			if (errorcode == ErrorCode.ERR_Success)
			{
                self.LoginType = LoginTypeEnum.PhoneCodeLogin.ToString();
                self.Account.GetComponent<InputField>().text = phone;
                self.Password.GetComponent<InputField>().text = self.LoginType;
                self.IPhone.SetActive(false);
                self.ThirdLoginBg.SetActive(false);
                self.ZhuCe.SetActive(false);
                self.HideNode.SetActive(true);
            }
        }

		public static void OnCommitCodeHandler(this UILoginComponent self, string phone)
		{
			if (string.IsNullOrEmpty(phone))
			{
				FloatTipManager.Instance.ShowFloatTipDi("验证失败！");
				return;
			}

			self.LoginType = LoginTypeEnum.PhoneCodeLogin.ToString();
			self.Account.GetComponent<InputField>().text = phone;
			self.Password.GetComponent<InputField>().text = self.LoginType;
			self.IPhone.SetActive(false);
			self.ThirdLoginBg.SetActive(false);
            self.YiJianDengLu.SetActive(false);
            self.ZhuCe.SetActive(false);
			self.HideNode.SetActive(true);
		}

		public static void OnServerBtn(this UILoginComponent self)
		{
			UIHelper.Create( self.ZoneScene(), UIType.UIServerShow ).Coroutine();
		}


        public static void  OnLogin(this UILoginComponent self)
		{
			if (!self.YinSiToggle.GetComponent<Toggle>().isOn)
			{
				UIHelper.Create(self.ZoneScene(), UIType.UIYinSi).Coroutine();

				return;
			}

			string account = self.Account.GetComponent<InputField>().text;
			string password = self.Password.GetComponent<InputField>().text;
			Log.ILog.Debug($"Login: {account} {password}");
			self.RequestLogin(account, password, self.LoginType);
		}

		public static void OnYinSiYinSiAgree(this UILoginComponent self)
		{
			if (self.YinSiToggle.gameObject.activeSelf)
			{
				self.YinSiToggle.GetComponent<Toggle>().isOn = true;
			}
		}


		/// <summary>
		/// 实名认证返回
		/// </summary>
		/// <param name="self"></param>
		public static void OnReLogin(this UILoginComponent self)
		{
			string account = self.AccountInfoComponent.Account;
			string password = self.AccountInfoComponent.Password;
			Log.ILog.Debug($"Login: {account} {password}");
			self.RequestLogin(account, password, self.AccountInfoComponent.LoginType);
		}

		public static  void RequestLogin(this UILoginComponent self, string account ,string password, string loginType)
		{
			if (self.ServerInfo == null)
			{
				self.RequestAllServer().Coroutine();
				return;
			}

            int platform = GlobalHelp.GetPlatform();
            if ((platform == 100 || platform == 9) && string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
			{
				Log.ILog.Debug($"platform == {platform} && string.IsNullOrEmpty(account) or password");
				self.UpdateLoginType();
                return;
            }

            if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
			{
                FloatTipManager.Instance.ShowFloatTip(platform == 100 ? "请重新登陆" :  "请选择登录方式");
				return;
			}
			if (TimeHelper.ClientNow() - self.LastLoginTime < 3000)
			{
				return;
			}
			long loginErrorTime = 0;
            long serverTime = TimeHelper.ServerNow();
            string errorTime = PlayerPrefsHelp.GetString(PlayerPrefsHelp.LoginErrorTime);
			if (!ComHelp.IfNull(errorTime))
			{
				loginErrorTime = long.Parse(errorTime);
			}
			if (serverTime < loginErrorTime)
			{
				FloatTipManager.Instance.ShowFloatTip("稍后登录！");
				return;
			}
			if (GlobalHelp.GetPlatform() == 5 && self.AccountInfoComponent.Age_Type < 0)
			{
                FloatTipManager.Instance.ShowFloatTip("稍后登录！");
                return;
            }


			if (!string.IsNullOrEmpty(self.AccountReversal))
			{
				string accountReversal = StringBuilderHelper.Decrypt(self.AccountReversal);
                if (! accountReversal.Equals(account))
				{
					self.LoginErrorNumber++;
					if (self.LoginErrorNumber >= 10)
					{
						PlayerPrefsHelp.SetString( PlayerPrefsHelp.LoginErrorTime,  (serverTime + TimeHelper.Hour).ToString() );
					}
                    if (self.LoginErrorNumber >= 30)
                    {
                        PlayerPrefsHelp.SetString(PlayerPrefsHelp.LoginErrorTime, (serverTime + TimeHelper.OneDay).ToString());
                    }
                    FloatTipManager.Instance.ShowFloatTip("数据异常！");
                    return;
                }
            }
           
            self.Loading.SetActive(true);
			account = account.Replace(" ", "");
			password = password.Replace(" ", "");
			self.LastLoginTime = TimeHelper.ClientNow();
			self.AccountInfoComponent.ServerId = self.ServerInfo.ServerId;
			self.AccountInfoComponent.ServerIp = self.ServerInfo.ServerIp;
			self.AccountInfoComponent.ServerName = self.ServerInfo.ServerName;
			self.AccountInfoComponent.Account = account;
			self.AccountInfoComponent.Password = password;
			self.AccountInfoComponent.LoginType = loginType;

			if (GlobalHelp.GetPlatform() != 5)
			{
                self.AccountInfoComponent.DeviceID = SystemInfo.deviceUniqueIdentifier;
            }
			Log.ILog.Debug($"DeviceID:{self.AccountInfoComponent.DeviceID}");

            self.UIRotateComponent.GameObject.SetActive(true);
			self.UIRotateComponent.GetComponent<UIRotateComponent>().StartRotate(true);

			PlayerPrefsHelp.SetInt(PlayerPrefsHelp.MyServerID, self.ServerInfo.ServerId);
			PlayerPrefsHelp.SetOldServerIds(self.ServerInfo.ServerId);
			PlayerPrefsHelp.SetString(PlayerPrefsHelp.LastLoginType, self.LoginType);
			PlayerPrefsHelp.SetString(PlayerPrefsHelp.LastAccount(self.LoginType), account);
			PlayerPrefsHelp.SetString(PlayerPrefsHelp.LastPassword(self.LoginType), password);

			//if (GlobalHelp.GetBigVersion() >= 20
			//	&& GlobalHelp.GetPlatform() != 5
			//	&& !GlobalHelp.IsEditorMode)
			//{
   //             EventType.TapTapAuther.Instance.ZoneScene = self.ZoneScene();
   //             EventType.TapTapAuther.Instance.Account = account;
   //             Game.EventSystem.PublishClass(EventType.TapTapAuther.Instance);
   //         }
			//else
            {
                if (self.LoginType == "3" || self.LoginType == "4")
                {
                    password = "3";
                    loginType = "3";
                }
                if (self.LoginType == "6" || self.LoginType == "10")
                {
                    password = "6";
                    loginType = "6";
                }
		
                self.RequestLoginV20(account, password, loginType).Coroutine();
            }
        }

        /// <summary>
        /// 接收 Mono 层 HumeSDK 读出的分包渠道号，保存到 AccountInfoComponent，
        /// 登录时由 LoginHelper 随 C2A_LoginAccount 上报到游戏服务器。
        /// </summary>
        public static void OnGetHumeChannel(this UILoginComponent self, string channel)
        {
            self.AccountInfoComponent.HumeChannel = channel ?? string.Empty;
            Log.ILog.Debug($"OnGetHumeChannel:{channel}");
        }

		public static void OnGetDeviceOAID(this UILoginComponent self, string oaid)
		{
			self.AccountInfoComponent.OAID = oaid;
            Log.ILog.Debug($"OnGetDeviceOAID:{oaid}");

			if (!PlayerPrefs.GetString("SendHotUpdate_0119c").Equals("1"))
			{
                PlayerPrefs.SetString("SendHotUpdate_0119c", "1");
                LoginHelper.SendHotUpdatecomplete(self.ZoneScene(), GlobalHelp.IsOutNetMode, GlobalHelp.VersionMode).Coroutine();
            }
        }

        public static async ETTask TestTapHttp_2(this UILoginComponent self)
        {
            string taphost = !GlobalHelp.IsOutNetMode ?  "127.0.0.1": "39.96.194.143";
            int tapport = !GlobalHelp.IsOutNetMode ? ComHelp.TapHttpIneer : ComHelp.TapHttpOuter;
			string callback = $"http://{taphost}:{tapport}/wjtaprepcallback";

            string url = $"http://{taphost}:{tapport}/wjtaprepjiance?OAID=58bcedf9-fdff-4333-ce8f-ffeedfef4514&adset_id=&adset_net=&callback=https%3A%2F%2Ftap-op.tapapis.cn%2Frep%2Fbe%2Fv1%2Fopen%2Fconvert_track%2Factive%3Fdevice_code%3D1%26tap_project_id%3D271100%26tap_track_id%3D527087767763576587&conversion_type=&creative_id=&device=1&device_brand=&device_model=&game_id=271100&game_name=&idfa=&ip=&sub_channel=rep&tap_project_id=271100&tap_track_id=527087767763576587&time=1723698391";
            //string url = $"http://{taphost}:{tapport}/wjtaprepjiance?idfa=asedfstUfe&time=1605432321&ip=10.33.25.54&anid={SystemInfo.deviceUniqueIdentifier}&game_id=13&game_name=游戏名称&adset_id=132214&adset_net=计划名称&device_brand=苹果&device_model=iPhone3,2&creative_id=131232&conversion_type=TapRep&device=1&OAID=&callback={callback}&tap_track_id=xYTKx4rSFFWx&tap_project_id=13";
            Log.ILog.Debug($"TestTapHttp_2 url : {url}");
            string routerInfo = await HttpClientHelper.Get(url);
            Log.ILog.Debug($"TestTapHttp_2 reponse: {routerInfo}");
            //formjson
        }

        public static async ETTask RequestLoginV20(this UILoginComponent self, string account, string password, string loginType)
		{
           
            long serverTime = TimeHelper.ServerNow();
			string deviveInfo = $"{UnityEngine.SystemInfo.deviceModel}_{UnityEngine.Screen.width}:{UnityEngine.Screen.height}";
            int loginError = await LoginHelper.Login(
                self.DomainScene(),
                self.ServerInfo.ServerIp,
                account,
                password,
                false,
                string.Empty,
                loginType,
				deviveInfo);
			
            if (loginError == ErrorCode.ERR_Success)
			{

#if UNITY_ANDROID
                //登陆成功 ，会自动注册账号
                AccountInfoComponent accountInfoComponent = self.ZoneScene().GetComponent<AccountInfoComponent>();

				Log.ILog.Debug($"GetPlatform:  {GlobalHelp.GetPlatform()}");

                if (GlobalHelp.GetPlatform() == 1)
                {
                    Log.ILog.Debug($"TaprepRequest:  {accountInfoComponent.TaprepRequest}");
                    Log.ILog.Debug($"TapRepRegister:  {PlayerPrefsHelp.GetString(PlayerPrefsHelp.TapRepRegister)}");
                }

                if (GlobalHelp.GetPlatform() == 1 && !string.IsNullOrEmpty(accountInfoComponent.TaprepRequest) && string.IsNullOrEmpty(PlayerPrefsHelp.GetString(PlayerPrefsHelp.TapRepRegister)))
				{
                    PlayerPrefsHelp.SetString(PlayerPrefsHelp.TapRepRegister, TimeHelper.ClientNow() + "");
					//tapreq 激活
					await TapSDKHelper.TapReqEvent(accountInfoComponent.TaprepRequest, 1, string.Empty);

                    //tapreq 注册
                    await TapSDKHelper.TapReqEvent(accountInfoComponent.TaprepRequest, 2, string.Empty);
                }

				if (GlobalHelp.GetPlatform() == 8 && accountInfoComponent.NewRegister == 1)
                {
                    EventType.TikTokAccountRegister.Instance.ZoneScene = self.ZoneScene();
					EventType.TikTokAccountRegister.Instance.GameUserID = accountInfoComponent.Account;

                    EventSystem.Instance.PublishClass(EventType.TikTokAccountRegister.Instance);
                }

                if (GlobalHelp.GetPlatform() == 8)  
                {
                    EventType.TikTokAccountLogin.Instance.ZoneScene = self.ZoneScene();
                    EventType.TikTokAccountLogin.Instance.GameUserID = accountInfoComponent.Account;
					EventType.TikTokAccountLogin.Instance.LastLoginTime = TimeHelper.ClientNow();
                    EventSystem.Instance.PublishClass(EventType.TikTokAccountLogin.Instance);
                }
#endif
            }
			else
			{
                self.LoginErrorNumber++;
                self.Loading?.SetActive(false);
                self.UIRotateComponent.GameObject.SetActive(false);
                self.UIRotateComponent.GetComponent<UIRotateComponent>().StartRotate(false);

                if (self.LoginErrorNumber >= 50)
                {
                    PlayerPrefsHelp.SetString(PlayerPrefsHelp.LoginErrorTime, (serverTime + TimeHelper.Minute * 10).ToString());
                }
            }
        }

        public static void OnButton_ShowAgeTip(this UILoginComponent self)
		{
            self.UIAgeTip.SetActive(true);
        }

		public static void OnButton_CloseAgeTip(this UILoginComponent self)
		{
			self.UIAgeTip.SetActive(false);
		}

		public static void OnLoginInfoExpire(this UILoginComponent self)
		{
			self.OnRegister();
            if (GlobalHelp.GetPlatform() == 5 || GlobalHelp.GetPlatform() == 100)
            {
                self.UpdateLoginType();
            }
        }

        public static void OnRegister(this UILoginComponent self)
		{
			Log.ILog.Debug("UILoginComponent.OnRegister");
			self.AccountReversal = string.Empty;
			bool register = false;
			if (self.IOSReview && GlobalHelp.GetBigVersion() == 26)
			{
#if UNITY_IPHONE || UNITY_IOS
				register = true;
#endif
			}
			if (GlobalHelp.IsBanHaoMode)
			{
				register = true;
			}

			if (register)
			{
				UIHelper.Create(self.ZoneScene(), UIType.UIRegister).Coroutine();
			}
			else
			{
				int platform = GlobalHelp.GetPlatform();
				//抖音和渠道包不可能有微信qq登陆 所以不需要移除
				if (platform!=5 && platform!=100)
				{
                    GlobalHelp.PemoveAccount("1");
                    GlobalHelp.PemoveAccount("2");
                }
				PlayerPrefsHelp.SetString(PlayerPrefsHelp.LastLoginType, "");
				self.ThirdLoginBg.SetActive(true);
				self.ZhuCe.SetActive(true);
				self.YiJianDengLu.SetActive(false);
				self.Account.SetActive(false);
				self.Password.SetActive(false);
				self.HideNode.SetActive(false);
			}

			self.ResetPlayerPrefs(LoginTypeEnum.RegisterLogin.ToString());
			self.ResetPlayerPrefs(LoginTypeEnum.WeixLogin.ToString());
			self.ResetPlayerPrefs(LoginTypeEnum.QQLogin.ToString());
			self.ResetPlayerPrefs(LoginTypeEnum.PhoneCodeLogin.ToString());
			self.ResetPlayerPrefs(LoginTypeEnum.PhoneNumLogin.ToString());
            self.ResetPlayerPrefs(LoginTypeEnum.TapTap.ToString());
            self.ResetPlayerPrefs(LoginTypeEnum.TikTok.ToString());
            self.ResetPlayerPrefs(LoginTypeEnum.QuDao.ToString());
            self.ResetPlayerPrefs(LoginTypeEnum.Google.ToString());
            self.ResetPlayerPrefs(LoginTypeEnum.TikTokGuanFu.ToString());
            self.ResetPlayerPrefs(LoginTypeEnum.XiaoQi.ToString());
            self.InitLoginType();
		}

		public static void ResetPlayerPrefs(this UILoginComponent self, string loingType)
		{
			PlayerPrefsHelp.SetString(PlayerPrefsHelp.LastAccount(loingType), "");
			PlayerPrefsHelp.SetString(PlayerPrefsHelp.LastPassword(loingType), "");
		}

		public static void OnSelectServer(this UILoginComponent self, ServerItem serverId)
		{
			self.ServerInfo = serverId;
			self.SelectServerName.GetComponent<Text>().text = GameSettingLanguge.LoadLocalization(serverId.ServerName);
		}

		public static void  OnNotice(this UILoginComponent self)
		{
			//if (self.PlayerComponent.NoticeStr == null)
			//{
			//	await LoginHelper.OnNoticeAsync(self.DomainScene(), self.ServerInfo.ServerIp);
			//}

			//if (self.PlayerComponent.NoticeStr != null)
			//{
			//	PopupTipHelp.OpenPopupTip(self.DomainScene(), GameSettingLanguge.LoadLocalization("游戏公告"), self.PlayerComponent.NoticeStr,
			//	null,
			//	null
			//	).Coroutine();
			//}
			UIHelper.Create( self.ZoneScene(), UIType.UINotice).Coroutine();
		}

		public static void OnSelectServerList(this UILoginComponent self)
		{
			Log.Info("点击显示服务器列表...");
			//LoginHelper.OnNoticeAsync(self.DomainScene(), ConstValue.LoginAddress).Coroutine();
			UIHelper.Create(self.DomainScene(), UIType.UISelectServer).Coroutine();
		}

	}
}
