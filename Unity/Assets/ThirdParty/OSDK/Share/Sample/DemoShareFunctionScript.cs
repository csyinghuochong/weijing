using System;
using System.Collections.Generic;
using System.IO;
using Douyin.Game;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace Demo.Douyin.Game
{
    [Preserve]
    public class DemoShareFunctionScript : Singeton<DemoShareFunctionScript>
    {
        public const string ITEM_ID_DOUYIN_SHARE_VIDEO_TO_PUBLISH = "douyin_share_video_to_publish";
        public const string ITEM_ID_DOUYIN_SHARE_IMAGE_TO_PUBLISH = "douyin_share_image_to_publish";
        public const string ITEM_ID_DOUYIN_SHARE_IMAGE_TO_FRIEND = "douyin_share_image_to_friend";
        public const string ITEM_ID_DOUYIN_SHARE_IMAGE_VIDEO_TO_PUBLISH = "douyin_share_image_video_to_publish";

        [Preserve]
        public void FunctionDispatcher(string ItemID)
        {
            switch (ItemID)
            {
                case ITEM_ID_DOUYIN_SHARE_VIDEO_TO_PUBLISH:
                    DemoLog.D("调用分享视频至抖音发布页方法");
                    Share(ShareTypeEnum.SHARE_VIDEO_TO_PUBLISH);
                    break;
                case ITEM_ID_DOUYIN_SHARE_IMAGE_TO_PUBLISH:
                    DemoLog.D("调用分享图片至抖音发布页方法");
                    Share(ShareTypeEnum.SHARE_IMAGE_TO_PUBLISH);
                    break;
                case ITEM_ID_DOUYIN_SHARE_IMAGE_TO_FRIEND:
                    DemoLog.D("调用分享图片至抖音好友方法");
                    Share(ShareTypeEnum.SHARE_IMAGE_TO_CHAT);
                    break;
                case ITEM_ID_DOUYIN_SHARE_IMAGE_VIDEO_TO_PUBLISH:
                    DemoLog.D("调用分享图文混排至抖音发布页方法");
                    Share(ShareTypeEnum.SHARE_VIDEO_IMAGE_TO_PUBLISH);
                    break;
            }
        }

        private void Share(ShareTypeEnum shareType)
        {
            var mediaPathList = new List<string>();
            switch (shareType)
            {
                case ShareTypeEnum.SHARE_VIDEO_TO_PUBLISH:
                    mediaPathList.Add(GetShareVideoPath());
                    break;
                case ShareTypeEnum.SHARE_IMAGE_TO_PUBLISH:
                    mediaPathList.Add(GetShareImagePath());
                    break;
                case ShareTypeEnum.SHARE_IMAGE_TO_CHAT:
                    mediaPathList.Add(GetShareImagePath());
                    break;
                case ShareTypeEnum.SHARE_VIDEO_IMAGE_TO_PUBLISH:
                    mediaPathList.Add(GetShareImagePath());
                    mediaPathList.Add(GetShareVideoPath());
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(shareType), shareType, null);
            }

            var config = new ShareModel
            {
                ShareType = shareType,
                MediaSource = MediaSourceEnum.SANDBOX,
                MediaPathArray = mediaPathList.ToArray(),
                ShareToPublishOption = GetShareSceneDouyinOption(),
            };
            DemoStandardShare.Instance.Share(config);
        }

        private static ShareSceneDouyinOption GetShareSceneDouyinOption()
        {
            return new ShareSceneDouyinOption
            {
                State = "OSDK Custom State Value",
                HashTags = new[] { "抖音游戏", "抖音游戏直播" },
                ShareToPublish = false,
                Title = "分享标题",
                Text = "分享文案"
            };
        }

        private static string GetShareVideoPath()
        {
            const string fileDir = "/OSDKSampleResources";
            const string fileName = "/osdk_share_test_movie.mp4";
            var originFilePath = Application.streamingAssetsPath + fileDir + fileName;


#if UNITY_ANDROID && !UNITY_EDITOR
            var targetDir = Application.persistentDataPath + fileDir;
            var targetFilePath = targetDir + fileName;
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }
            CopyFileForDemo(originFilePath, targetFilePath);
            return targetFilePath;
#else
            return originFilePath;
#endif
        }

        private static string GetShareImagePath()
        {
            const string fileDir = "/OSDKSampleResources";
            const string fileName = "/osdk_share_test_pic.png";
            var originFilePath = Application.streamingAssetsPath + fileDir + fileName;


#if UNITY_ANDROID && !UNITY_EDITOR
            var targetDir = Application.persistentDataPath + fileDir;
            var targetFilePath = targetDir + fileName;
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }
            CopyFileForDemo(originFilePath, targetFilePath);
            SDKInternalLog.D("targetFilePath = " + targetFilePath);
            return targetFilePath;
#else
            return originFilePath;
#endif
        }
        
        // 仅用于Demo演示分享使用，游戏可以直接填对应分享视频 | 图片路径
        [Preserve]
        private static void CopyFileForDemo(string originFilePath, string targetFilePath)
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                using (UnityWebRequest request = UnityWebRequest.Get(originFilePath))
                {
                    request.timeout = 3;
                    request.downloadHandler =
                        new DownloadHandlerFile(targetFilePath);
                    request.SendWebRequest();
                    while (!request.isDone)
                    {
                    }

                    request.Abort();
                    request.disposeDownloadHandlerOnDispose = true;
                    request.Dispose();
                }
            }
        }
    }
}