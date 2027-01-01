using System;
using System.Collections.Generic;

namespace ET
{
    public static class ServerHelper
    {

        private static int Platform = -1;   //平台
        private static int VersionMode = 0;

        private static List<ServerItem> ServerItems = new List<ServerItem>();

        //public static string LocalIp = "192.168.1.16"; 
        public static string LocalIp = "127.0.0.1";


        //Alpha = 0,              //仅内部人员使用。一般不向外部发布
        //Beta = 1,               //公开测试版
        //BanHao = 2,
        public static string GetServerIpList(bool innerNet, int zone)
        {
            ServerItem serverItem = GetGetServerItem(innerNet, zone);
            return serverItem.ServerIp;
        }

        public static ServerItem GetGetServerItem(bool innerNet, int zone)
        {
            ServerItem serverItem = null;
            List<ServerItem> serverItems = GetServerList();
            for (int i = 0; i < serverItems.Count; i++)
            {
                if (serverItems[i].ServerId == zone)
                {
                    serverItem = serverItems[i];
                }
            }
            return serverItem;
        }


        public static long GetOpenServerTime(bool innerNet, int zone)
        {
            ServerItem serverItem = GetGetServerItem(innerNet, zone);
            if (serverItem == null)
            {
                Log.Error($"serverItem == null {zone}");
                return 0;
            }
            return serverItem.ServerOpenTime;
        }

        public static int GetOpenServerDay(bool innerNet, int zone)
        {
            long serverNow = TimeHelper.ServerNow();
            long openSerTime = GetOpenServerTime(innerNet, zone);
            if (openSerTime == 0 || serverNow < openSerTime)
            {
                return 0;
            }

            int openserverDay = DateDiff_Time(serverNow, openSerTime);
            return openserverDay;
        }

        public static int DateDiff_Time(long time1, long time2)
        {
            DateTime d1 = TimeInfo.Instance.ToDateTime(time1);
            DateTime d2 = TimeInfo.Instance.ToDateTime(time2);
            DateTime d3 = Convert.ToDateTime(string.Format("{0}-{1}-{2}", d1.Year, d1.Month, d1.Day));

            DateTime d4 = Convert.ToDateTime(string.Format("{0}-{1}-{2}", d2.Year, d2.Month, d2.Day));
            int days = (d3 - d4).Days + 1;
            return days;
        }


        public const string LogicServer = "weijinggameserver.weijinggame.com";//"weijinggameserver.weijinggame.com"

        //ec2-52-35-43-8.us-west-2.compute.amazonaws.com    52.35.43.8      172.31.44.172  亚马逊 美国 -俄勒冈州
        //ec2-23-20-18-54.compute-1.amazonaws.com           23.20.18.54     172.31.21.19   亚马逊 美国 -弗吉尼亚州
        //othercountry2.weijinggame.com                     8.221.119.18    172.31.183.49  阿里云 美国 -弗吉尼亚州
        //                                                  47.251.252.96   172.20.250.253 阿里云  美国 -加利福尼亚州  距离俄勒冈州 近一点  玩家ip也在俄勒冈州
        //                                                  47.86.59.101    172.20.227.82 阿里云  香港
        public const string LogicServerGoogle = "47.86.59.101"; //"8.221.110.80"; ///"47.77.221.152"; //"47.86.59.101";香港    //"othercountry.weijinggame.com";  
        public const string LogicServerBanHao = "47.94.107.92";

        public static string GetLogicServer(bool innerNet)
        {
            if (Platform == -1)
            {
                Console.WriteLine("Platform == -1");
            }

            if (innerNet)
            {
                return LocalIp;
            }

            if (Platform == 7)
            {
                return LogicServerGoogle;
            }

            return VersionMode == 1 ? LogicServer : LogicServerBanHao;

            //switch (versionMode)
            //{
            //    case VersionMode.BanHao:
            //        return innerNet ? ComHelp.LocalIp : LogicServerBanHao;
            //    default:
            //        return innerNet ? ComHelp.LocalIp : LogicServer;

            //}
        }

        /// <summary>
        /// 合区后的区
        /// </summary>
        /// <param name="banhao"></param>
        /// <param name="zone"></param>
        /// <returns></returns>
        public static int GetNewServerId(int zone)
        {
            List<ServerItem> serverItems_1 = GetServerList();
            string serverip = string.Empty;
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (serverItems_1[i].ServerId == zone)
                {
                    serverip = serverItems_1[i].ServerIp;
                    break;
                }
            }
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (serverItems_1[i].ServerIp == serverip && serverItems_1[i].Show == 1)
                {
                    zone = serverItems_1[i].ServerId;
                    break;
                }
            }
            return zone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="innerNet"></param>
        /// <param name="zone"></param>
        /// <returns></returns>
        public static int GetOldServerId(int zone)
        {
            List<ServerItem> serverItems_1 = GetServerList();

            string serverip = string.Empty;
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (serverItems_1[i].ServerId == zone)
                {
                    serverip = serverItems_1[i].ServerIp;
                    break;
                }
            }
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (serverItems_1[i].ServerIp == serverip)
                {
                    zone = serverItems_1[i].ServerId;
                }
            }
            return zone;
        }

        public static bool IsOldServer(int zone)
        {
            List<ServerItem> serverItems_1 = GetServerList();
            string serverip = string.Empty;
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (serverItems_1[i].ServerId == zone)
                {
                    serverip = serverItems_1[i].ServerIp;
                    break;
                }
            }

            int servernumber = 0;
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (serverItems_1[i].ServerIp == serverip)
                {
                    servernumber++;
                }
            }
            return servernumber > 1;
        }


        //Game.Options.StartConfig
        public static void InitServerList(string startConfig)
        {
            string ip = string.Empty;
            ServerItems.Clear();
            List<ServerItem> serverItems_1 = ServerItems;

            Log.ILog.Debug($"startConfig:  {startConfig}");

            ///国内服务器
            if (startConfig.Contains("Localhost") || startConfig.Contains("Beta"))
            {
                Platform = 0;
                VersionMode = 1;

                if (startConfig.Contains("Localhost"))
                {
                    ip = GetLogicServer(true);
                }
                if (startConfig.Contains("Beta"))
                {
                    ip = GetLogicServer(false);
                }


                //128服 指定的主播账号才可以进入。。
                serverItems_1.Add(new ServerItem() { ServerId = 128, ServerIp = $"{ip}:20425", ServerName = "主播专服", ServerOpenTime = 1731236400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });

                //serverItems_1.Add(new ServerItem() { ServerId = 2, ServerIp = $"{ip}:20325", ServerName = "审核专区", ServerOpenTime = 1662189906681, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 3, ServerIp = $"{ip}:20325", ServerName = "审核专区", ServerOpenTime = 1662189906681, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 4, ServerIp = $"{ip}:20325", ServerName = "审核专区", ServerOpenTime = 1662189906681, New = 0, Show = 0 });

                serverItems_1.Add(new ServerItem() { ServerId = 5, ServerIp = $"{ip}:20335", ServerName = "先锋一区", ServerOpenTime = 1669435366360, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 6, ServerIp = $"{ip}:20335", ServerName = "先锋二区", ServerOpenTime = 1669435366360, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 7, ServerIp = $"{ip}:20335", ServerName = "先锋三区", ServerOpenTime = 1669435366360, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 8, ServerIp = $"{ip}:20335", ServerName = "先锋四区", ServerOpenTime = 1669435366360, New = 0, Show = 0 });

                serverItems_1.Add(new ServerItem() { ServerId = 9, ServerIp = $"{ip}:20345", ServerName = "先锋五区", ServerOpenTime = 1671793200000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 10, ServerIp = $"{ip}:20345", ServerName = "先锋六区", ServerOpenTime = 1671793200000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 11, ServerIp = $"{ip}:20345", ServerName = "先锋七区", ServerOpenTime = 1671793200000, New = 0, Show = 0 });


                //2026/09/11 19:00:00 1789124400000 合区 兔年大吉-金榜题名  12/32
                serverItems_1.Add(new ServerItem() { ServerId = 12, ServerIp = $"{ip}:20355", ServerName = "兔年大吉", ServerOpenTime = 1676012400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 13, ServerIp = $"{ip}:20355", ServerName = "玉兔新春", ServerOpenTime = 1676012400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 14, ServerIp = $"{ip}:20355", ServerName = "元宵佳节", ServerOpenTime = 1676012400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 15, ServerIp = $"{ip}:20355", ServerName = "金戈铁马", ServerOpenTime = 1676012400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 16, ServerIp = $"{ip}:20355", ServerName = "世外桃源", ServerOpenTime = 1676012400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 17, ServerIp = $"{ip}:20355", ServerName = "名扬四海", ServerOpenTime = 1674212400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 18, ServerIp = $"{ip}:20355", ServerName = "华灯初上", ServerOpenTime = 1677841200000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 19, ServerIp = $"{ip}:20355", ServerName = "灯火阑珊", ServerOpenTime = 1678446000000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 20, ServerIp = $"{ip}:20355", ServerName = "似水流年", ServerOpenTime = 1679050800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 21, ServerIp = $"{ip}:20355", ServerName = "秋水人家", ServerOpenTime = 1679655600000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 22, ServerIp = $"{ip}:20355", ServerName = "烟雨云烟", ServerOpenTime = 1680260400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 23, ServerIp = $"{ip}:20355", ServerName = "烟雨云烟", ServerOpenTime = 1680850800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 24, ServerIp = $"{ip}:20355", ServerName = "碧空之歌", ServerOpenTime = 1681470000000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 25, ServerIp = $"{ip}:20355", ServerName = "灰烬使者", ServerOpenTime = 1682074800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 26, ServerIp = $"{ip}:20355", ServerName = "劳动光荣", ServerOpenTime = 1682679600000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 27, ServerIp = $"{ip}:20355", ServerName = "逐风者", ServerOpenTime = 1683284400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 28, ServerIp = $"{ip}:20355", ServerName = "命运之剑", ServerOpenTime = 1683889200000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 29, ServerIp = $"{ip}:20355", ServerName = "紫禁之巅", ServerOpenTime = 1684494000000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 30, ServerIp = $"{ip}:20355", ServerName = "天空之城", ServerOpenTime = 1685073900000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 31, ServerIp = $"{ip}:20355", ServerName = "遗忘之海", ServerOpenTime = 1685703600000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 32, ServerIp = $"{ip}:20355", ServerName = "金榜题名", ServerOpenTime = 1686308400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 33, ServerIp = $"{ip}:20355", ServerName = "鱼跃龙门", ServerOpenTime = 1686913200000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 34, ServerIp = $"{ip}:20355", ServerName = "龙舟竞渡", ServerOpenTime = 1687494600000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 35, ServerIp = $"{ip}:20355", ServerName = "梦境之地", ServerOpenTime = 1688122800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 36, ServerIp = $"{ip}:20355", ServerName = "叹息森林", ServerOpenTime = 1688702700000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 37, ServerIp = $"{ip}:20355", ServerName = "风之国度", ServerOpenTime = 1688789100000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 38, ServerIp = $"{ip}:20355", ServerName = "燃烧之刃", ServerOpenTime = 1689314400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 39, ServerIp = $"{ip}:20355", ServerName = "北海之都", ServerOpenTime = 1689937200000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 40, ServerIp = $"{ip}:20355", ServerName = "曙光之城", ServerOpenTime = 1690542000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 41, ServerIp = $"{ip}:20355", ServerName = "世界之树", ServerOpenTime = 1691146800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 42, ServerIp = $"{ip}:20355", ServerName = "雷霆之路", ServerOpenTime = 1691730000000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 43, ServerIp = $"{ip}:20355", ServerName = "花开彼岸", ServerOpenTime = 1692356400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 44, ServerIp = $"{ip}:20355", ServerName = "天涯海角", ServerOpenTime = 1692937800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 45, ServerIp = $"{ip}:20355", ServerName = "长相思", ServerOpenTime = 1693566000000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 46, ServerIp = $"{ip}:20355", ServerName = "执子之手", ServerOpenTime = 1694170800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 47, ServerIp = $"{ip}:20355", ServerName = "与子偕老", ServerOpenTime = 1694752200000, New = 0, Show = 0 });


                //2026/09/11 19:00:00 1789124400000 合区 流云若梦-繁星之梦  48/64
                serverItems_1.Add(new ServerItem() { ServerId = 48, ServerIp = $"{ip}:20365", ServerName = "流云若梦", ServerOpenTime = 1695380400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 49, ServerIp = $"{ip}:20365", ServerName = "欢度国庆", ServerOpenTime = 1695961800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 50, ServerIp = $"{ip}:20365", ServerName = "金戈铁马", ServerOpenTime = 1696566600000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 51, ServerIp = $"{ip}:20365", ServerName = "迷雾森林", ServerOpenTime = 1697171400000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 52, ServerIp = $"{ip}:20365", ServerName = "希望之树", ServerOpenTime = 1697799600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 53, ServerIp = $"{ip}:20365", ServerName = "梦境之海", ServerOpenTime = 1698381000000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 54, ServerIp = $"{ip}:20365", ServerName = "百年风华", ServerOpenTime = 1698985800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 55, ServerIp = $"{ip}:20365", ServerName = "盛世如愿", ServerOpenTime = 1699590600000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 56, ServerIp = $"{ip}:20365", ServerName = "精灵国度", ServerOpenTime = 1700195400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 57, ServerIp = $"{ip}:20365", ServerName = "梦回华夏", ServerOpenTime = 1700800200000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 58, ServerIp = $"{ip}:20365", ServerName = "璀璨之境", ServerOpenTime = 1701405000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 59, ServerIp = $"{ip}:20365", ServerName = "遗忘森林", ServerOpenTime = 1702009800000, New = 0, Show = 0 });
                serverItems_1.Add(new ServerItem() { ServerId = 60, ServerIp = $"{ip}:20365", ServerName = "希望之光", ServerOpenTime = 1702614600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 61, ServerIp = $"{ip}:20365", ServerName = "斗战胜佛", ServerOpenTime = 1703242800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 62, ServerIp = $"{ip}:20365", ServerName = "万里华夏", ServerOpenTime = 1703847600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 63, ServerIp = $"{ip}:20365", ServerName = "万里华夏", ServerOpenTime = 1704427200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 64, ServerIp = $"{ip}:20365", ServerName = "繁星之梦", ServerOpenTime = 1705057200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 65, ServerIp = $"{ip}:20365", ServerName = "天下无双", ServerOpenTime = 1705662000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 66, ServerIp = $"{ip}:20365", ServerName = "万里冰封", ServerOpenTime = 1705914000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 67, ServerIp = $"{ip}:20365", ServerName = "天空之城", ServerOpenTime = 1706243400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 68, ServerIp = $"{ip}:20365", ServerName = "梦境森林", ServerOpenTime = 1706589000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 69, ServerIp = $"{ip}:20365", ServerName = "勇者之路", ServerOpenTime = 1706871600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 70, ServerIp = $"{ip}:20365", ServerName = "碧蓝之海", ServerOpenTime = 1707217200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 71, ServerIp = $"{ip}:20365", ServerName = "龙年大吉", ServerOpenTime = 1707476400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 72, ServerIp = $"{ip}:20365", ServerName = "新年快乐", ServerOpenTime = 1707735600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 73, ServerIp = $"{ip}:20365", ServerName = "恭喜发财", ServerOpenTime = 1708081200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 74, ServerIp = $"{ip}:20365", ServerName = "龙凤呈祥", ServerOpenTime = 1708340400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 75, ServerIp = $"{ip}:20365", ServerName = "万家灯火", ServerOpenTime = 1708686000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 76, ServerIp = $"{ip}:20365", ServerName = "花好月圆", ServerOpenTime = 1708945200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 77, ServerIp = $"{ip}:20365", ServerName = "名扬四海", ServerOpenTime = 1709290800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 78, ServerIp = $"{ip}:20365", ServerName = "烟雨云烟", ServerOpenTime = 1709550000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 79, ServerIp = $"{ip}:20365", ServerName = "九霄云外", ServerOpenTime = 1709895600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 烽烟四起-诗情画意  80/89
                serverItems_1.Add(new ServerItem() { ServerId = 80, ServerIp = $"{ip}:20535", ServerName = "烽烟四起", ServerOpenTime = 1710154800000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 81, ServerIp = $"{ip}:20535", ServerName = "燃烧之地", ServerOpenTime = 1710500400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 82, ServerIp = $"{ip}:20535", ServerName = "万水千山", ServerOpenTime = 1710824400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 83, ServerIp = $"{ip}:20535", ServerName = "梦想之城", ServerOpenTime = 1711105200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 85, ServerIp = $"{ip}:20535", ServerName = "春意阑珊", ServerOpenTime = 1711710000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 86, ServerIp = $"{ip}:20535", ServerName = "光芒万丈", ServerOpenTime = 1711969200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 87, ServerIp = $"{ip}:20535", ServerName = "岁月如歌", ServerOpenTime = 1712228400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 88, ServerIp = $"{ip}:20535", ServerName = "龙飞凤舞", ServerOpenTime = 1712574000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 89, ServerIp = $"{ip}:20535", ServerName = "诗情画意", ServerOpenTime = 1712919600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 90, ServerIp = $"{ip}:20535", ServerName = "问鼎江湖", ServerOpenTime = 1713178800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 91, ServerIp = $"{ip}:20535", ServerName = "万里山河", ServerOpenTime = 1713524400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 92, ServerIp = $"{ip}:20535", ServerName = "征服之海", ServerOpenTime = 1713783600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 93, ServerIp = $"{ip}:20535", ServerName = "梦想之旅", ServerOpenTime = 1714129200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 94, ServerIp = $"{ip}:20535", ServerName = "时光如梭", ServerOpenTime = 1714388400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 95, ServerIp = $"{ip}:20535", ServerName = "披星戴月", ServerOpenTime = 1714734000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 96, ServerIp = $"{ip}:20535", ServerName = "繁花满地", ServerOpenTime = 1714993200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 97, ServerIp = $"{ip}:20535", ServerName = "萤火森林", ServerOpenTime = 1715338800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 98, ServerIp = $"{ip}:20535", ServerName = "前程似锦", ServerOpenTime = 1715598000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 99, ServerIp = $"{ip}:20535", ServerName = "皓月千里", ServerOpenTime = 1715943600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 100, ServerIp = $"{ip}:20535", ServerName = "希望之城", ServerOpenTime = 1716202800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 101, ServerIp = $"{ip}:20535", ServerName = "长风破浪", ServerOpenTime = 1716548400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 102, ServerIp = $"{ip}:20535", ServerName = "璀璨星空", ServerOpenTime = 1717153200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 103, ServerIp = $"{ip}:20535", ServerName = "翡翠之光", ServerOpenTime = 1717758000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 104, ServerIp = $"{ip}:20535", ServerName = "琉璃之海", ServerOpenTime = 1718362800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });


                ///外挂区
                serverItems_1.Add(new ServerItem() { ServerId = 84, ServerIp = $"{ip}:20625", ServerName = "龙的传人", ServerOpenTime = 1711364400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 锦绣山河-太平盛世  105/121
                serverItems_1.Add(new ServerItem() { ServerId = 105, ServerIp = $"{ip}:20395", ServerName = "锦绣山河", ServerOpenTime = 1718967600000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 106, ServerIp = $"{ip}:20395", ServerName = "巨龙之魂", ServerOpenTime = 1719572400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 107, ServerIp = $"{ip}:20395", ServerName = "海纳百川", ServerOpenTime = 1720177200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 108, ServerIp = $"{ip}:20395", ServerName = "夏日之歌", ServerOpenTime = 1720436400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 109, ServerIp = $"{ip}:20395", ServerName = "星辰大海", ServerOpenTime = 1720782000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 110, ServerIp = $"{ip}:20395", ServerName = "繁花似锦", ServerOpenTime = 1721041200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 111, ServerIp = $"{ip}:20395", ServerName = "流年不负", ServerOpenTime = 1721386800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 112, ServerIp = $"{ip}:20395", ServerName = "海之王国", ServerOpenTime = 1721991600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 113, ServerIp = $"{ip}:20395", ServerName = "纵横驰骋", ServerOpenTime = 1722596400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 114, ServerIp = $"{ip}:20395", ServerName = "晴空万里", ServerOpenTime = 1723201200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 115, ServerIp = $"{ip}:20395", ServerName = "九州四海", ServerOpenTime = 1723806000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 116, ServerIp = $"{ip}:20395", ServerName = "熔火之心", ServerOpenTime = 1724410800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 117, ServerIp = $"{ip}:20395", ServerName = "朝花夕拾", ServerOpenTime = 1725015600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 118, ServerIp = $"{ip}:20395", ServerName = "决胜千里", ServerOpenTime = 1725620400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 119, ServerIp = $"{ip}:20395", ServerName = "龙焰平原", ServerOpenTime = 1726225200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 120, ServerIp = $"{ip}:20395", ServerName = "埋骨之地", ServerOpenTime = 1726830000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 121, ServerIp = $"{ip}:20395", ServerName = "太平盛世", ServerOpenTime = 1727434800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 122, ServerIp = $"{ip}:20395", ServerName = "欢度国庆", ServerOpenTime = 1728039600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 123, ServerIp = $"{ip}:20395", ServerName = "春花秋月", ServerOpenTime = 1728644400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 124, ServerIp = $"{ip}:20395", ServerName = "光明之旅", ServerOpenTime = 1729249200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 125, ServerIp = $"{ip}:20395", ServerName = "断桥残雪", ServerOpenTime = 1729854000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 126, ServerIp = $"{ip}:20395", ServerName = "南屏晚钟", ServerOpenTime = 1730458800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 127, ServerIp = $"{ip}:20395", ServerName = "璀璨梦境", ServerOpenTime = 1731063600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 129, ServerIp = $"{ip}:20395", ServerName = "永恒结界", ServerOpenTime = 1731668400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 130, ServerIp = $"{ip}:20395", ServerName = "巅峰对决", ServerOpenTime = 1732273200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 131, ServerIp = $"{ip}:20395", ServerName = "花满楼", ServerOpenTime = 1732878000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 132, ServerIp = $"{ip}:20395", ServerName = "星辰之怒", ServerOpenTime = 1733482800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 133, ServerIp = $"{ip}:20395", ServerName = "奇迹之光", ServerOpenTime = 1734087600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 134, ServerIp = $"{ip}:20395", ServerName = "风暴之怒", ServerOpenTime = 1734692400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 135, ServerIp = $"{ip}:20395", ServerName = "永恒之境", ServerOpenTime = 1735297200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 136, ServerIp = $"{ip}:20395", ServerName = "烽火狼烟", ServerOpenTime = 1735902000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 137, ServerIp = $"{ip}:20395", ServerName = "千山万水", ServerOpenTime = 1736506800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 138, ServerIp = $"{ip}:20395", ServerName = "凤凰于飞", ServerOpenTime = 1737111600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 吉祥如意-雷霆万钧  139/155
                serverItems_1.Add(new ServerItem() { ServerId = 139, ServerIp = $"{ip}:20475", ServerName = "吉祥如意", ServerOpenTime = 1737716400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 140, ServerIp = $"{ip}:20475", ServerName = "新年快乐", ServerOpenTime = 1738321200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 141, ServerIp = $"{ip}:20475", ServerName = "恭喜发财", ServerOpenTime = 1738926000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 142, ServerIp = $"{ip}:20475", ServerName = "元宵佳节", ServerOpenTime = 1739530800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 143, ServerIp = $"{ip}:20475", ServerName = "湖光月色", ServerOpenTime = 1740135600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 144, ServerIp = $"{ip}:20475", ServerName = "无尽王国", ServerOpenTime = 1740740400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 145, ServerIp = $"{ip}:20475", ServerName = "一统山河", ServerOpenTime = 1741345200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 146, ServerIp = $"{ip}:20475", ServerName = "星辰坠落", ServerOpenTime = 1741950000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 147, ServerIp = $"{ip}:20475", ServerName = "紫禁之巅", ServerOpenTime = 1742554800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 148, ServerIp = $"{ip}:20475", ServerName = "威震天下", ServerOpenTime = 1743159600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 149, ServerIp = $"{ip}:20475", ServerName = "春暖花开", ServerOpenTime = 1743764400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 150, ServerIp = $"{ip}:20475", ServerName = "破晓之战", ServerOpenTime = 1744369200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 151, ServerIp = $"{ip}:20475", ServerName = "龙裔国度", ServerOpenTime = 1744974000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 152, ServerIp = $"{ip}:20475", ServerName = "秘境森林", ServerOpenTime = 1745578800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 153, ServerIp = $"{ip}:20475", ServerName = "荣耀之路", ServerOpenTime = 1746183600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 154, ServerIp = $"{ip}:20475", ServerName = "龙息之境", ServerOpenTime = 1746788400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 155, ServerIp = $"{ip}:20475", ServerName = "雷霆万钧", ServerOpenTime = 1747393200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 156, ServerIp = $"{ip}:20475", ServerName = "龙翔九天", ServerOpenTime = 1747998000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 157, ServerIp = $"{ip}:20475", ServerName = "神谕森林", ServerOpenTime = 1748602800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 158, ServerIp = $"{ip}:20475", ServerName = "泰坦神殿", ServerOpenTime = 1749207600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 159, ServerIp = $"{ip}:20475", ServerName = "星辰之巅", ServerOpenTime = 1749812400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 160, ServerIp = $"{ip}:20475", ServerName = "微风草原", ServerOpenTime = 1750417200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 161, ServerIp = $"{ip}:20475", ServerName = "时光镇", ServerOpenTime = 1751022000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 162, ServerIp = $"{ip}:20475", ServerName = "棉花糖", ServerOpenTime = 1751626800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 163, ServerIp = $"{ip}:20475", ServerName = "破晓战歌", ServerOpenTime = 1752231600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 164, ServerIp = $"{ip}:20475", ServerName = "翡翠仙境", ServerOpenTime = 1752836400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 165, ServerIp = $"{ip}:20475", ServerName = "繁花谷", ServerOpenTime = 1753441200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 166, ServerIp = $"{ip}:20475", ServerName = "萤火森林", ServerOpenTime = 1754046000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 167, ServerIp = $"{ip}:20475", ServerName = "青云之巅", ServerOpenTime = 1754650800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 168, ServerIp = $"{ip}:20475", ServerName = "时光之歌", ServerOpenTime = 1755255600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 169, ServerIp = $"{ip}:20475", ServerName = "决战之巅", ServerOpenTime = 1755860400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 170, ServerIp = $"{ip}:20475", ServerName = "迷雾森境", ServerOpenTime = 1756465200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 星辰殿堂-生命之树  172/180
                serverItems_1.Add(new ServerItem() { ServerId = 172, ServerIp = $"{ip}:20585", ServerName = "星辰殿堂", ServerOpenTime = 1757070000000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 173, ServerIp = $"{ip}:20585", ServerName = "童话森林", ServerOpenTime = 1757674800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 174, ServerIp = $"{ip}:20585", ServerName = "龙息之谷", ServerOpenTime = 1758279600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 175, ServerIp = $"{ip}:20585", ServerName = "星界回廊", ServerOpenTime = 1758884400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 176, ServerIp = $"{ip}:20585", ServerName = "普天同庆", ServerOpenTime = 1759489200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 177, ServerIp = $"{ip}:20585", ServerName = "长安旧梦", ServerOpenTime = 1760094000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 178, ServerIp = $"{ip}:20585", ServerName = "风暴之地", ServerOpenTime = 1760698800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 179, ServerIp = $"{ip}:20585", ServerName = "巨刃降临", ServerOpenTime = 1761303600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 180, ServerIp = $"{ip}:20585", ServerName = "生命之树", ServerOpenTime = 1761908400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 181, ServerIp = $"{ip}:20585", ServerName = "浮生若梦", ServerOpenTime = 1762513200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 182, ServerIp = $"{ip}:20585", ServerName = "泰坦之锤", ServerOpenTime = 1763118000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 183, ServerIp = $"{ip}:20585", ServerName = "圣光神域", ServerOpenTime = 1763722800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 184, ServerIp = $"{ip}:20585", ServerName = "炽焰神殿", ServerOpenTime = 1764327600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 185, ServerIp = $"{ip}:20585", ServerName = "山河万里", ServerOpenTime = 1764932400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 186, ServerIp = $"{ip}:20585", ServerName = "忘川彼岸", ServerOpenTime = 1765537200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 187, ServerIp = $"{ip}:20585", ServerName = "花涧语", ServerOpenTime = 1766142000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 九天境-金马迎春  188/196
                serverItems_1.Add(new ServerItem() { ServerId = 188, ServerIp = $"{ip}:20405", ServerName = "九天境", ServerOpenTime = 1766746800000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 189, ServerIp = $"{ip}:20405", ServerName = "吉星高照", ServerOpenTime = 1767351600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 190, ServerIp = $"{ip}:20405", ServerName = "逐月谷", ServerOpenTime = 1767956400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 191, ServerIp = $"{ip}:20405", ServerName = "沧澜神域", ServerOpenTime = 1768561200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 192, ServerIp = $"{ip}:20405", ServerName = "剑啸山河", ServerOpenTime = 1769166000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 193, ServerIp = $"{ip}:20405", ServerName = "精灵之森", ServerOpenTime = 1769770800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 194, ServerIp = $"{ip}:20405", ServerName = "龙焰王座", ServerOpenTime = 1770375600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 195, ServerIp = $"{ip}:20405", ServerName = "逐鹿天下", ServerOpenTime = 1770980400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 196, ServerIp = $"{ip}:20405", ServerName = "金马迎春", ServerOpenTime = 1771585200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 197, ServerIp = $"{ip}:20405", ServerName = "御剑天涯", ServerOpenTime = 1772190000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 198, ServerIp = $"{ip}:20405", ServerName = "马踏山河", ServerOpenTime = 1772794800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 199, ServerIp = $"{ip}:20405", ServerName = "烽火逐鹿", ServerOpenTime = 1773399600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 200, ServerIp = $"{ip}:20405", ServerName = "梦幻湖畔", ServerOpenTime = 1774004400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 211, ServerIp = $"{ip}:20405", ServerName = "月见之森", ServerOpenTime = 1774609200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 212, ServerIp = $"{ip}:20405", ServerName = "天地同归", ServerOpenTime = 1775214000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 213, ServerIp = $"{ip}:20405", ServerName = "盛世华章", ServerOpenTime = 1775818800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 烽火王座-沧澜城  214/216
                serverItems_1.Add(new ServerItem() { ServerId = 214, ServerIp = $"{ip}:20565", ServerName = "烽火王座", ServerOpenTime = 1776402000000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 215, ServerIp = $"{ip}:20565", ServerName = "凌云九霄", ServerOpenTime = 1777028400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 216, ServerIp = $"{ip}:20565", ServerName = "沧澜城", ServerOpenTime = 1777633200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 217, ServerIp = $"{ip}:20565", ServerName = "惊鸿", ServerOpenTime = 1778238000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 观星台-九天揽星  218/220
                serverItems_1.Add(new ServerItem() { ServerId = 218, ServerIp = $"{ip}:20445", ServerName = "观星台", ServerOpenTime = 1778842800000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 219, ServerIp = $"{ip}:20445", ServerName = "星月同辉", ServerOpenTime = 1779426000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 220, ServerIp = $"{ip}:20445", ServerName = "九天揽星", ServerOpenTime = 1780052400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 221, ServerIp = $"{ip}:20445", ServerName = "世外桃源", ServerOpenTime = 1780657200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 绿茵世界-永恒秘境  222/224
                serverItems_1.Add(new ServerItem() { ServerId = 222, ServerIp = $"{ip}:20615", ServerName = "绿茵世界", ServerOpenTime = 1781262000000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 223, ServerIp = $"{ip}:20615", ServerName = "飞龙在天", ServerOpenTime = 1781866800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 224, ServerIp = $"{ip}:20615", ServerName = "永恒秘境", ServerOpenTime = 1782471600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 225, ServerIp = $"{ip}:20615", ServerName = "陌上花开", ServerOpenTime = 1783076400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 一剑惊鸿-长安故梦  226/228
                serverItems_1.Add(new ServerItem() { ServerId = 226, ServerIp = $"{ip}:20665", ServerName = "一剑惊鸿", ServerOpenTime = 1783681200000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 227, ServerIp = $"{ip}:20665", ServerName = "逐光", ServerOpenTime = 1784286000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 228, ServerIp = $"{ip}:20665", ServerName = "长安故梦", ServerOpenTime = 1784890800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 229, ServerIp = $"{ip}:20665", ServerName = "星尘圣殿", ServerOpenTime = 1785495600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/09/11 19:00:00 1789124400000 合区 风语神殿-霜烬王座  230/231
                serverItems_1.Add(new ServerItem() { ServerId = 230, ServerIp = $"{ip}:20495", ServerName = "风语神殿", ServerOpenTime = 1786100400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 231, ServerIp = $"{ip}:20495", ServerName = "霜烬王座", ServerOpenTime = 1786705200000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 神之岛屿-炽焰圣殿  232/233
                serverItems_1.Add(new ServerItem() { ServerId = 232, ServerIp = $"{ip}:20515", ServerName = "神之岛屿", ServerOpenTime = 1787310000000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 233, ServerIp = $"{ip}:20515", ServerName = "炽焰圣殿", ServerOpenTime = 1787914800000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 不朽之城-希望之光  234/235
                serverItems_1.Add(new ServerItem() { ServerId = 234, ServerIp = $"{ip}:20555", ServerName = "不朽之城", ServerOpenTime = 1788519600000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 235, ServerIp = $"{ip}:20555", ServerName = "希望之光", ServerOpenTime = 1789124400000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 月光神域-霜火之巅  236/237
                serverItems_1.Add(new ServerItem() { ServerId = 236, ServerIp = $"{ip}:20375", ServerName = "月光神域", ServerOpenTime = 1789729200000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 237, ServerIp = $"{ip}:20375", ServerName = "霜火之巅", ServerOpenTime = 1790334000000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2026/11/13 19:00:00 1794567600000 合区 盛世华章-翡翠之地  238/239
                serverItems_1.Add(new ServerItem() { ServerId = 238, ServerIp = $"{ip}:20415", ServerName = "盛世华章", ServerOpenTime = 1790938800000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 239, ServerIp = $"{ip}:20415", ServerName = "翡翠之地", ServerOpenTime = 1791543600000, New = 0, Show = 0, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                serverItems_1.Add(new ServerItem() { ServerId = 240, ServerIp = $"{ip}:20455", ServerName = "青野拾光", ServerOpenTime = 1792148400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 241, ServerIp = $"{ip}:20465", ServerName = "逐光之路", ServerOpenTime = 1792753200000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 242, ServerIp = $"{ip}:20485", ServerName = "苍风之誓", ServerOpenTime = 1793358000000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 243, ServerIp = $"{ip}:20505", ServerName = "谁与争锋", ServerOpenTime = 1793962800000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 244, ServerIp = $"{ip}:20525", ServerName = "风之禾野", ServerOpenTime = 1794567600000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 245, ServerIp = $"{ip}:20385", ServerName = "风雨同归", ServerOpenTime = 1795172400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 246, ServerIp = $"{ip}:20435", ServerName = "幻想之境", ServerOpenTime = 1795777200000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 247, ServerIp = $"{ip}:20545", ServerName = "烈焰之心", ServerOpenTime = 1796382000000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 248, ServerIp = $"{ip}:20595", ServerName = "万界之门", ServerOpenTime = 1796986800000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 249, ServerIp = $"{ip}:20605", ServerName = "迷雾之森", ServerOpenTime = 1797591600000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
                serverItems_1.Add(new ServerItem() { ServerId = 250, ServerIp = $"{ip}:20635", ServerName = "祈愿星谷", ServerOpenTime = 1798196400000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });


                //2027/01/01 19:00:00 1798801200000 合区 xx-xx  xx/xx
                //2027/01/01 19:00:00 1798801200000 新区 鸿运当头 251
                //201-210为特殊区服
                serverItems_1.Add(new ServerItem() { ServerId = 251, ServerIp = $"{ip}:20645", ServerName = "鸿运当头", ServerOpenTime = 1798801200000, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 8, 100, 20001 } });
            }

            //google服务器
            if (startConfig.Contains("Google"))
            {
                Platform = 7;
                VersionMode = 1;

                //谷歌服务器
                //2025/09/03 19:00:00 1756897200000 新区 ValorArena 171

                ip = GetLogicServer(false);
                serverItems_1.Add(new ServerItem() { ServerId = 171, ServerIp = $"{ip}:20575", ServerName = "ValorArena", ServerOpenTime = 1756897200000, New = 0, Show = 1, PlatformList = new List<int>() { 7 } });
            }

            //banhao服务器
            if (startConfig.Contains("BanHao"))
            {
                Platform = 1;
                VersionMode = 2;

                Console.WriteLine($"BanHao:  3");

                ip = GetLogicServer(false);
                serverItems_1.Add(new ServerItem() { ServerId = 3, ServerIp = $"{ip}:20325", ServerName = "审核专区", ServerOpenTime = 1662189906681, New = 0, Show = 1, PlatformList = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 20001 } });
            }

            if (Platform == -1)
            {
                Log.Error("Platform == -1");
            }


            //危境英文名perilous realm 

            //PlatformHelper.GetPlatformName(); 所有渠道ID定义
            List<int> allserverId = new List<int>();
            for (int i = 0; i < serverItems_1.Count; i++)
            {
                if (allserverId.Contains(serverItems_1[i].ServerId))
                {
                    Console.WriteLine($"服务器ID冲突： {serverItems_1[i].ServerId}");
                }
                else
                {
                    allserverId.Add(serverItems_1[i].ServerId);
                }
            }
        }

        public static void UpdateServerList()
        {

        }

        public static bool IsGoogleServer(int zone)
        {
            return Platform == 7;
        }

        public static bool IsBanHaoServer(int zone)
        {
            return VersionMode == 2;
        }

        public static List<ServerItem> GetServerList()
        {
#if NOT_UNITY
            if (ServerItems.Count == 0)
            {
                InitServerList(Game.Options.StartConfig);
            }
#endif
            return ServerItems;
        }


        public static void SetServerList(List<ServerItem> serverItems)
        {
            ServerItems = serverItems;
        }
    }
}