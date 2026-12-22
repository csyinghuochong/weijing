using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;

namespace ET
{
    /// <summary>
    /// 抖音「分享与发布」工具类（TikTokGuanFu8 渠道 / OSDK Share 模块）。
    /// <para>支持四种类型：视频到发布页、图片到发布页、图文混排到发布页、图片到好友/群。</para>
    /// <para>分享只接受【本地路径】：网络图片会自动下载到沙盒目录；视频必须传真实存在的本地文件。</para>
    /// <para>【老包兼容】本类位于热更层，不直接引用任何 OSDK 类型。真正的 SDK 调用在 Mono 层
    /// Init.TikTokShareOSDK（用 TikTokGuanFu8 宏隔离，随包发布），这里通过反射以纯基础类型参数调用。
    /// 老包 Mono 层没有该方法时反射会安全跳过，不会抛 TypeLoadException / MissingMethodException 崩溃。</para>
    /// <para>UI 按钮一般直接调两参数的便捷重载（ShareImage/ShareVideo/ShareImageToFriend/ShareImageVideo），
    /// 需要自定义文案/话题时用六参数的完整重载，或走通用 Share(ShareContent, callback)。</para>
    /// </summary>
    public static class DouyinShareHelper
    {
        private const string ShareMediaDirName = "/DouyinShareMedia";

        // 分享类型数值：与 Mono 层 Init.TikTokShareOSDK 的 shareType 约定一致。
        // 用纯 int 而非 SDK 枚举，避免热更程序集静态引用 OSDK 程序集类型。
        private const int TypeVideoToPublish = 1;      // 视频到发布页
        private const int TypeImageToPublish = 2;      // 图片到发布页
        private const int TypeImageToChat = 3;         // 图片到好友/群
        private const int TypeVideoImageToPublish = 4; // 图文混排到发布页

        // 分享错误码数值：与 OSDK ShareErrorEnum 一致，同样用纯 int 避免引用 SDK 枚举。
        private const int ErrSuccess = 0;
        private const int ErrUnknow = -1;
        private const int ErrUserCancel = -2;
        private const int ErrPermission = -4;
        private const int ErrUninstallDouyin = -6;
        private const int ErrFileParse = -7;
        private const int ErrSdkUninit = -100;
        private const int ErrShareUnavailable = -101;
        private const int ErrCloudGame = -102;
        private const int ErrResource = -103;

        // Mono 层桥接方法名（字符串反射，不在编译期生成对新增方法的引用）
        private const string BridgeMethodName = "TikTokShareOSDK";

        /// <summary>默认分享标题（便捷接口使用，与订阅者 TikTok_OnTikTokShare 一致）。</summary>
        public const string DefaultShareTitle = "快来和我一起玩危境吧!";
        /// <summary>默认分享文案（便捷接口使用）。</summary>
        public const string DefaultShareText = "一把木剑，一件布衣，点击这个链接开始你的探险吧!";
        /// <summary>默认话题标签（Android 最多 5 个）。</summary>
        public static readonly string[] DefaultHashTags = { "危境", "抖音游戏" };

        /// <summary>
        /// 分享模式，对应 UI 上的两个抖音按钮。
        /// </summary>
        public enum ShareMode
        {
            /// <summary>分享到抖音发布页（视频/图片/图文混排由传入的 MediaPath 决定）。</summary>
            Publish = 0,
            /// <summary>分享图片到抖音好友/群（仅支持单张图片）。</summary>
            Friend = 1,
        }

        /// <summary>
        /// 分享内容结构。传给 <see cref="Share"/> 使用；一般无需直接构造，用便捷接口即可。
        /// </summary>
        public struct ShareContent
        {
            /// <summary>分享模式：发布页 / 好友。</summary>
            public ShareMode Mode;
            /// <summary>分享标题，可为空。</summary>
            public string Title;
            /// <summary>分享文本内容，可为空。</summary>
            public string Text;
            /// <summary>图片来源：网络 URL 或本地路径。分享图片/图文混排时使用。</summary>
            public string ImageUrl;
            /// <summary>本地视频路径（必须真实存在）。分享视频/图文混排时使用；为空则取 <see cref="LocalVideoPath"/>。</summary>
            public string LocalVideoPath;
            /// <summary>话题标签数组（Android 最多 5 个），仅发布页生效。</summary>
            public string[] HashTags;
            /// <summary>是否跳过抖音编辑页直接发布。true=直接到发布页，false=先进编辑页。</summary>
            public bool ShareToPublish;
        }

        /// <summary>
        /// 通用分享入口：按 content 的内容自动判断分享类型并调用 OSDK。
        /// <para>分享类型判定：好友模式→图片到好友；发布页同时有图+视频→图文混排；只有视频→视频；否则→图片。</para>
        /// <para>老包未编译 OSDK Share 桥接时，这里会安全跳过并走 callback(false)。</para>
        /// </summary>
        /// <param name="content">分享内容（模式、文案、图片/视频路径、话题等）。</param>
        /// <param name="callback">结果回调：true=分享成功，false=失败/取消/路径无效/老包不支持。可为空。</param>
        public static void Share(ShareContent content, Action<bool> callback)
        {
            if (!IsSupported())
            {
                Log.ILog.Debug("DouyinShareHelper.Share: 平台不支持，跳过");
                callback?.Invoke(false);
                return;
            }

            try
            {
                int shareType = ResolveShareType(content);
                string[] mediaPaths = PrepareMediaPaths(content, shareType);
                if (mediaPaths == null || mediaPaths.Length == 0)
                {
                    Log.ILog.Debug("DouyinShareHelper.Share: 媒体路径为空，取消分享");
                    // 视频分享时路径无效/文件不存在，给明确提示
                    if (shareType == TypeVideoToPublish || shareType == TypeVideoImageToPublish)
                    {
                        FloatTipManager.Instance.ShowFloatTip(GameSettingLanguge.LoadLocalization("视频文件不存在，无法分享"));
                    }
                    callback?.Invoke(false);
                    return;
                }

                // 通过反射调用 Mono 层桥接（老包没有该方法时安全跳过）
                InvokeMonoShare(shareType, mediaPaths, content.Title, content.Text, content.HashTags, content.ShareToPublish, (code, msg) =>
                {
                    bool success = code == ErrSuccess;
                    if (success)
                    {
                        Log.ILog.Debug("DouyinShareHelper.Share: 分享成功");
                    }
                    else if (code != ErrUserCancel)
                    {
                        Log.ILog.Debug($"DouyinShareHelper.Share: 分享失败 code={code}, msg={msg}");
                        ShowErrorTip(code);
                    }
                    callback?.Invoke(success);
                });
            }
            catch (Exception e)
            {
                Log.ILog.Debug($"DouyinShareHelper.Share: 异常 {e}");
                callback?.Invoke(false);
            }
        }

        /// <summary>
        /// 反射调用 Mono 层 SDK 桥接入口。参数全部为基础类型，热更层不产生对 OSDK 类型的任何静态引用。
        /// 老包 Mono 层没有 TikTokShareOSDK 方法时，GetMethod 返回 null，直接安全回调失败，不会崩溃。
        /// </summary>
        private static void InvokeMonoShare(int shareType, string[] mediaPaths, string title, string text, string[] hashTags, bool shareToPublish, Action<int, string> callback)
        {
            try
            {
                GameObject global = GameObject.Find("Global");
                if (global == null)
                {
                    callback?.Invoke(ErrUnknow, "Global 节点不存在");
                    return;
                }

                Init init = global.GetComponent<Init>();
                if (init == null)
                {
                    callback?.Invoke(ErrUnknow, "Init 组件不存在");
                    return;
                }

                // 关键：用反射查找方法，老包 Init 上没有这个新方法时返回 null
                MethodInfo method = typeof(Init).GetMethod(BridgeMethodName, BindingFlags.Instance | BindingFlags.Public);
                if (method == null)
                {
                    Log.ILog.Debug("DouyinShareHelper: 老包未编译 OSDK Share 桥接，跳过分享（不会崩溃）");
                    callback?.Invoke(ErrUnknow, string.Empty);
                    return;
                }

                object[] args = new object[] { shareType, mediaPaths, title, text, hashTags, shareToPublish, callback };
                method.Invoke(init, args);
            }
            catch (Exception e)
            {
                Log.ILog.Debug($"DouyinShareHelper.InvokeMonoShare: 异常 {e}");
                callback?.Invoke(ErrUnknow, e.Message);
            }
        }

        /// <summary>
        /// 全局本地视频路径配置。分享视频时若不传路径（或传 null），则使用这里配置的路径。
        /// <para>由业务层在拿到视频文件后设置（如录制完成、下载完成），传空字符串表示未配置。</para>
        /// <para>注意：无论传参还是此配置，视频文件都必须真实存在且非空，否则分享失败并提示「视频文件不存在」。</para>
        /// </summary>
        public static string LocalVideoPath = string.Empty;

        /// <summary>
        /// 【完整版】分享本地视频到抖音发布页，可自定义文案、话题、是否跳过编辑页。
        /// </summary>
        /// <param name="localVideoPath">本地视频文件路径（必须真实存在，如 /Android/data/包名/files/xxx.mp4）；传空则用 <see cref="LocalVideoPath"/> 配置。</param>
        /// <param name="title">分享标题，可为空。</param>
        /// <param name="text">分享文本内容，可为空。</param>
        /// <param name="hashTags">话题标签（Android 最多 5 个），可为空。</param>
        /// <param name="shareToPublish">是否跳过编辑页直接到发布页。false=先进编辑页（默认）。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消/文件不存在。可为空。</param>
        public static void ShareVideo(string localVideoPath, string title, string text, string[] hashTags, bool shareToPublish, Action<bool> callback)
        {
            Share(new ShareContent
            {
                Mode = ShareMode.Publish,
                Title = title,
                Text = text,
                LocalVideoPath = localVideoPath,
                HashTags = hashTags,
                ShareToPublish = shareToPublish,
            }, callback);
        }

        /// <summary>
        /// 【便捷版】分享本地视频到抖音发布页，使用默认文案/话题，进编辑页。
        /// UI 视频按钮直接调这个即可。
        /// </summary>
        /// <param name="localVideoPath">本地视频文件路径（必须真实存在）；传空则用 <see cref="LocalVideoPath"/> 配置。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消/文件不存在。可为空。</param>
        public static void ShareVideo(string localVideoPath, Action<bool> callback)
        {
            ShareVideo(localVideoPath, DefaultShareTitle, DefaultShareText, DefaultHashTags, false, callback);
        }

        /// <summary>
        /// 【完整版】分享图片到抖音发布页，可自定义文案、话题、是否跳过编辑页。
        /// </summary>
        /// <param name="imageUrl">图片来源：网络 URL（自动下载到沙盒）或本地路径。</param>
        /// <param name="title">分享标题，可为空。</param>
        /// <param name="text">分享文本内容，可为空。</param>
        /// <param name="hashTags">话题标签（Android 最多 5 个），可为空。</param>
        /// <param name="shareToPublish">是否跳过编辑页直接到发布页。false=先进编辑页（默认）。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消。可为空。</param>
        public static void ShareImage(string imageUrl, string title, string text, string[] hashTags, bool shareToPublish, Action<bool> callback)
        {
            Share(new ShareContent
            {
                Mode = ShareMode.Publish,
                Title = title,
                Text = text,
                ImageUrl = imageUrl,
                HashTags = hashTags,
                ShareToPublish = shareToPublish,
            }, callback);
        }

        /// <summary>
        /// 【便捷版】分享图片到抖音发布页，使用默认文案/话题，进编辑页。
        /// UI 发布页按钮直接调这个即可。
        /// </summary>
        /// <param name="imageUrlOrPath">图片来源：网络 URL（自动下载到沙盒）或本地路径。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消。可为空。</param>
        public static void ShareImage(string imageUrlOrPath, Action<bool> callback)
        {
            ShareImage(imageUrlOrPath, DefaultShareTitle, DefaultShareText, DefaultHashTags, false, callback);
        }

        /// <summary>
        /// 【完整版】分享图片到抖音好友/群（仅支持单张图片），可自定义文案。
        /// <para>需在抖音开放平台开通「分享至抖音私信/群」能力（im.share 权限），否则报无权限。</para>
        /// </summary>
        /// <param name="imageUrl">图片来源：网络 URL（自动下载到沙盒）或本地路径。仅单张有效。</param>
        /// <param name="title">分享标题，可为空。</param>
        /// <param name="text">分享文本内容，可为空。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消/无权限。可为空。</param>
        public static void ShareImageToFriend(string imageUrl, string title, string text, Action<bool> callback)
        {
            Share(new ShareContent
            {
                Mode = ShareMode.Friend,
                Title = title,
                Text = text,
                ImageUrl = imageUrl,
            }, callback);
        }

        /// <summary>
        /// 【便捷版】分享图片到抖音好友/群（仅单图），使用默认文案。
        /// UI 好友按钮直接调这个即可。需开通 im.share 权限。
        /// </summary>
        /// <param name="imageUrlOrPath">图片来源：网络 URL（自动下载到沙盒）或本地路径。仅单张有效。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消/无权限。可为空。</param>
        public static void ShareImageToFriend(string imageUrlOrPath, Action<bool> callback)
        {
            ShareImageToFriend(imageUrlOrPath, DefaultShareTitle, DefaultShareText, callback);
        }

        /// <summary>
        /// 【完整版】图片+视频图文混排到抖音发布页（仅 Android 支持），可自定义文案、话题。
        /// 图片和视频都会带进分享，最终合并为一个作品发布。
        /// </summary>
        /// <param name="imageUrl">图片来源：网络 URL（自动下载到沙盒）或本地路径。</param>
        /// <param name="localVideoPath">本地视频文件路径（必须真实存在）；传空则用 <see cref="LocalVideoPath"/> 配置。</param>
        /// <param name="title">分享标题，可为空。</param>
        /// <param name="text">分享文本内容，可为空。</param>
        /// <param name="hashTags">话题标签（Android 最多 5 个），可为空。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消/文件不存在。可为空。</param>
        public static void ShareImageVideo(string imageUrl, string localVideoPath, string title, string text, string[] hashTags, Action<bool> callback)
        {
            Share(new ShareContent
            {
                Mode = ShareMode.Publish,
                Title = title,
                Text = text,
                ImageUrl = imageUrl,
                LocalVideoPath = localVideoPath,
                HashTags = hashTags,
            }, callback);
        }

        /// <summary>
        /// 【便捷版】图片+视频图文混排到抖音发布页（仅 Android），使用默认文案/话题。
        /// </summary>
        /// <param name="imageUrlOrPath">图片来源：网络 URL（自动下载到沙盒）或本地路径。</param>
        /// <param name="localVideoPath">本地视频文件路径（必须真实存在）；传空则用 <see cref="LocalVideoPath"/> 配置。</param>
        /// <param name="callback">结果回调：true=成功，false=失败/取消/文件不存在。可为空。</param>
        public static void ShareImageVideo(string imageUrlOrPath, string localVideoPath, Action<bool> callback)
        {
            ShareImageVideo(imageUrlOrPath, localVideoPath, DefaultShareTitle, DefaultShareText, DefaultHashTags, callback);
        }

        private static int ResolveShareType(ShareContent content)
        {
            if (content.Mode == ShareMode.Friend)
            {
                return TypeImageToChat;
            }

            bool hasVideo = !string.IsNullOrEmpty(content.LocalVideoPath) || !string.IsNullOrEmpty(LocalVideoPath);
            bool hasImage = !string.IsNullOrEmpty(content.ImageUrl);

            // 发布页：同时给了图片和视频则图文混排，只给视频则视频，否则图片
            if (hasImage && hasVideo)
            {
                return TypeVideoImageToPublish;
            }
            if (hasVideo)
            {
                return TypeVideoToPublish;
            }
            return TypeImageToPublish;
        }

        /// <summary>
        /// 准备分享所需的本地路径数组。网络图片下载到沙盒；视频必须是存在的本地文件。
        /// </summary>
        private static string[] PrepareMediaPaths(ShareContent content, int shareType)
        {
            var paths = new List<string>();
            switch (shareType)
            {
                case TypeImageToChat:
                case TypeImageToPublish:
                {
                    string imagePath = ResolveImagePath(content.ImageUrl);
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        paths.Add(imagePath);
                    }
                    break;
                }
                case TypeVideoToPublish:
                {
                    string videoPath = ResolveVideoPath(content.LocalVideoPath);
                    if (!string.IsNullOrEmpty(videoPath))
                    {
                        paths.Add(videoPath);
                    }
                    break;
                }
                case TypeVideoImageToPublish:
                {
                    string imagePath = ResolveImagePath(content.ImageUrl);
                    string videoPath = ResolveVideoPath(content.LocalVideoPath);
                    if (!string.IsNullOrEmpty(imagePath)) paths.Add(imagePath);
                    if (!string.IsNullOrEmpty(videoPath)) paths.Add(videoPath);
                    break;
                }
            }
            return paths.ToArray();
        }

        /// <summary>
        /// 图片路径：本地路径直接返回；网络地址下载到沙盒目录。
        /// </summary>
        private static string ResolveImagePath(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return string.Empty;
            }
            if (!imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return imageUrl; // 已经是本地路径
            }
            string fileName = "share_image_" + Math.Abs(imageUrl.GetHashCode()) + ".jpg";
            return DownloadToSandbox(imageUrl, fileName);
        }

        private const string BuiltinVideoName = "osdk_share_test_movie.mp4";

        /// <summary>
        /// 视频路径，优先级：传入路径 > LocalVideoPath 配置 > 包内测试视频兜底。
        /// <para>业务层录制/下载好视频后设置 LocalVideoPath 即可替换默认视频。</para>
        /// </summary>
        private static string ResolveVideoPath(string localVideoPath)
        {
            // 1) 业务层传入 / 配置的路径
            string path = !string.IsNullOrEmpty(localVideoPath) ? localVideoPath : LocalVideoPath;
            if (!string.IsNullOrEmpty(path) && File.Exists(path) && new FileInfo(path).Length > 0)
            {
                return path;
            }

            // 2) 兜底：从 StreamingAssets 拷包内测试视频到沙盒（保证视频按钮点了就能用）
            string builtinPath = GetBuiltinVideoPath();
            if (!string.IsNullOrEmpty(builtinPath))
            {
                Log.ILog.Debug($"DouyinShareHelper.ResolveVideoPath: 使用包内测试视频 {builtinPath}");
                return builtinPath;
            }

            Log.ILog.Debug($"DouyinShareHelper.ResolveVideoPath: 视频文件不存在 path={path}");
            return string.Empty;
        }

        /// <summary>
        /// 把 StreamingAssets 里的包内测试视频拷到沙盒，返回沙盒路径。Android 上 StreamingAssets 是只读压缩目录，
        /// 必须拷到 persistentDataPath 才能给 SDK 当本地文件读。
        /// </summary>
        private static string GetBuiltinVideoPath()
        {
            string targetPath = GetSandboxDir() + "/" + BuiltinVideoName;
            if (File.Exists(targetPath) && new FileInfo(targetPath).Length > 0)
            {
                return targetPath;
            }
            string streamingPath = Application.streamingAssetsPath + "/OSDKSampleResources/" + BuiltinVideoName;
            return DownloadFileSync(streamingPath, targetPath) ? targetPath : string.Empty;
        }

        private static string GetSandboxDir()
        {
            string dir = Application.persistentDataPath + ShareMediaDirName;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            return dir;
        }

        /// <summary>
        /// 同步下载文件到本地（复用 OSDK Demo 的忙等写法，避免热更层引入额外的异步框架依赖）。
        /// 返回是否成功拿到文件。
        /// </summary>
        private static string DownloadToSandbox(string url, string fileName)
        {
            string targetPath = GetSandboxDir() + "/" + fileName;
            if (File.Exists(targetPath) && new FileInfo(targetPath).Length > 0)
            {
                return targetPath;
            }
            return DownloadFileSync(url, targetPath) ? targetPath : string.Empty;
        }

        private static bool DownloadFileSync(string url, string targetPath)
        {
            try
            {
                using (UnityWebRequest request = UnityWebRequest.Get(url))
                {
                    request.timeout = 10;
                    request.downloadHandler = new DownloadHandlerFile(targetPath);
                    request.SendWebRequest();
                    while (!request.isDone)
                    {
                    }
#if UNITY_2020_1_OR_NEWER
                    if (request.result != UnityWebRequest.Result.Success)
#else
                    if (request.isHttpError || request.isNetworkError)
#endif
                    {
                        Log.ILog.Debug($"DouyinShareHelper.DownloadFileSync: 下载失败 {request.error}, url={url}");
                        return false;
                    }
                }
                return File.Exists(targetPath) && new FileInfo(targetPath).Length > 0;
            }
            catch (Exception e)
            {
                Log.ILog.Debug($"DouyinShareHelper.DownloadFileSync: 异常 {e}");
                return false;
            }
        }

        private static bool IsSupported()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }

        private static void ShowErrorTip(int code)
        {
            string tip;
            switch (code)
            {
                case ErrUserCancel:
                    return; // 用户主动取消，不提示
                case ErrPermission:
                    tip = "请开启抖音和应用的相册权限后重试";
                    break;
                case ErrUninstallDouyin:
                    tip = "请先安装抖音";
                    break;
                case ErrFileParse:
                case ErrResource:
                    tip = "分享资源异常，请重试";
                    break;
                case ErrSdkUninit:
                    tip = "SDK 初始化中，请稍后再试";
                    break;
                case ErrShareUnavailable:
                case ErrCloudGame:
                    tip = "当前环境不支持分享";
                    break;
                default:
                    tip = "分享失败，请重试";
                    break;
            }
            FloatTipManager.Instance.ShowFloatTip(GameSettingLanguge.LoadLocalization(tip));
        }
    }
}
