using System;
using System.Collections.Generic;

namespace ET
{

    public class HttpGetRouterResponse : Entity
    {
        public List<string> Realms = new List<string>();
        public List<string> Routers = new List<string>();
    }

    //{"data":{"description":"参数错误","error_code":10002},"message":"error"}
    public sealed class TikTokOAuth
    {
        public int code;        //返回码
        public string message;  //说明
        public TikTokOAuthData data;
    }


    public sealed class TikTokOAuthData
    {
        public int error_code;
        public string description;
        public string access_token;
        public string message;  //说明
        public string open_id;
    }


    public sealed class TikTokCode
    {
        public int code;        //返回码
        public string message;  //说明
        public string log_id;   //调用链id

        public TikTokData data;
    }

    public sealed class TikTokData
    {
        public string sdk_open_id;      //用户唯一标识
        public int age_type;        //实名年龄段
    }

    public sealed class TikTokPay
    {
        public int code;        //返回码
        public string message;  //说明
        public string sdk_param;   //调用链id
    }

    public struct ActivityTimer
    {
        public long BeginTime;
        public int FunctionId;
        public int FunctionType; //1开始 2结束
    }

    public sealed class SMSSVerifyResult
    {
        //认证结果
        public int status;

        public string error;
    }

    public struct PropertyValue
    {
        public int HideID;
        public long HideValue;
    }

    public class BossDevelopment
    {
        public string Name;
        public int Level;
        public float AttributeAdd;    //属性加成
        public float ReviveTimeAdd;     //复活时间
        public float DropAdd;           //掉落加成
        public int KillNumber;          //击杀次数
        public float ExpAdd;
    }

    public struct JianDingDate
    {
        public int MaxNum;
        public int MinNum;
    }

    public struct ActivityTipConfig
    {
        public long OpenTime;
        public long CloseTime;
        public string Conent;
        public string UIType;
        public List<int> OpenDay;
    }

    public struct WorldSayConfig
    {
        public int Time;
        public string Conent;
        public long ServerTime;
        public List<int> OpenDay;
    }

    public struct BuyCellCost
    {
        public string Cost;
        public string Get;
    }

    //家园收购
    public struct JiaYuanPurchase
    {
        public int ItemID;
        public int ItemNum;
        public int BuyMinZiJin;
        public int BuyMaxZiJin;
    }


    public struct ActivityTreeStageItem
    {
        public int GrowthValue;
        public string Name;
        public string Reward;
    }

    public struct ActivityTreeTendItem
    {
        public int GrowthValueLower;
        public int GrowthValueUpper;
        public int Reward;
    }

    public struct ActivityOrderItem
    {
        public int Level;
        public int LevelWeight;
        public int Weight;
        public string Give;
        public string Get;
        public string DropID;
    }

    public struct ChouKa2Item
    {
        public int ItemID;
        public int Numer;
        public int Weight;
        public List<string> Items;
    }

    public struct LiBaoListItem
    {
        public string Value; ///购买消耗
        public string Value2;  //礼包道具
        public string Name;
    }

    public struct PetMiningItem
    {
        public float X;
        public float Y;
    }

    public struct CollectionWord
    {
        public string Words;
        public string Reward;
    }

    public struct TimerChouKaItemn
    {
        public int Interval;    //秒
        public int Weight;      //权重
        public string ItemInfo; 
    }

    public static class CombatResultEnum
    {
        public const int None = 0;
        public const int Win = 1;
        public const int Fail = 2;
    }

    public static class CampEnum
    {
        public const int CampMonster1 = 0;
        public const int CampPlayer_1 = 1;
        public const int CampPlayer_2 = 2;
    }

    public static class DownLoadTypeEnum
    {
        public const int Default = 0;
        public const int ADS = 11;
    }

    public static class LoginTypeEnum
    {
        public const int RegisterLogin = 0;     //注册账号登录
        public const int WeixLogin = 1;         //微信登录
        public const int QQLogin = 2;           //QQ登录
        public const int PhoneCodeLogin = 3;         //短信验证吗登录
        public const int PhoneNumLogin = 4;        //手机号登录
        public const int TapTap = 5;                //taptap登录
        public const int TikTok = 6;                //抖音登录
        public const int Apple = 7;                 //Apple登录
        public const int QuDao = 8;
        public const int Google = 9;
        public const int TikTokGuanFu = 10;
        public const int XiaoQi = 11;
    }

    public static class PayTypeEnum
    {
        public const int WeiXinPay = 1;
        public const int AliPay = 2;
        public const int QuDaoPay = 3;
        public const int IOSPay = 4;
        public const int TikTok = 5;
        public const int Google = 6;
        public const int XiaoQi = 7;
        public const int Aptoide = 8;
    }

    public static class ReddotType
    {
        public const int Friend = 100;
        public const int FriendApply = 101;
        public const int FriendChat = 102;
        public const int UnionMy = 110;
        public const int UnionApply = 111;


        public const int Team = 200;
        public const int TeamApply = 201;

        public const int Email = 300;

        /// <summary>
        /// 角色属性点
        /// </summary>
        public const int RolePoint = 400;

        /// <summary>
        /// 技能点
        /// </summary>
        public const int SkillUp = 500;

        /// <summary>
        /// 宠物战斗
        /// </summary>
        public const int PetSet = 600;
        public const int PetMine = 601;

        public const int Welfare = 700;
        public const int WelfareLogin = 701;
        public const int WelfareTask = 702;
        public const int WelfareDraw = 703;

        //活动
        public const int Activity = 800;
        public const int SingleRecharge = 801;

        //限时活动
        public const int NewYear = 900;
        public const int ActivityV1Task = 901;

        //有新的宠物之核
        public const int PetHeXinAdd = 1000;

        //宠物背包有新的宠物
        public const int PetBagAdd = 1100;
    }

    public enum GameSettingEnum
    {
        None = 0,
        Music,
        Sound,
        YanGan,         //1移动 2固定
        MusicVolume,    //音乐大小
        SoundVolume,    //音效大小
        FenBianlLv = 6,     //分辨率[1流暢 2一般]
        HighFps = 7,         //0 30帧 1 60帧
        Click = 8,
        Shadow = 9,
        RandomHorese = 10,  //随机坐骑
        OneSellSet = 11,    //一键出售
        AttackMode = 12,
        AttackTarget = 13,
        Smooth = 14,         //流畅模式
        NoShowOther = 15,          //显示其他玩家
        AutoAttack = 16,         //自动攻击
        OneSellSet2 = 17,    // 一键出售 低级、中级、。。。
        HideLeftBottom = 18, //进入野外和个人副本 组队副本 左下角的功能图标自动隐藏 回到主城自动显示
        FirstUnionName = 19,         //优先显示家族称号
        SkillAttackPlayerFirst = 20, //技能优先攻击玩家
        PickSet = 21,               // 自动拾取过滤
        JiaYuanSet = 22,    

        //挂机相关设置
        GuaJiSell = 201,      //一键出售  
        GuaJiRang = 202,      //挂机范围
        GuaJiAutoUseItem = 203,     //自动使用药剂
        GuaJiAutoUseSkill = 204, // 按照设置顺序自动使用技能
    }

    //1：普通
    //2：精英
    //3：BOSS
    //4：怪物召唤
    //5：场景物【场景怪 能量台子 传送门】

    public static class MonsterTypeEnum
    {
        public const int None = 0;
        public const int Normal = 1;
        public const int Elite = 2;
        public const int Boss = 3;
        public const int ZhaoHuan = 4;
        public const int SceneItem = 5;
    }


}
