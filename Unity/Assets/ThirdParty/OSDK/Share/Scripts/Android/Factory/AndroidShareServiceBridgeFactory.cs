using System.Collections.Generic;
using UnityEngine;

#if UNITY_ANDROID
namespace Douyin.Game
{
    public static class AndroidShareServiceBridgeFactory
    {
        public const string ShareClassName = "com.bytedance.ttgame.tob.optional.share.api.IShareService";
        public const string Callback_Share =
            "com.bytedance.ttgame.tob.optional.share.api.callback.TTShareEventCallback";

        private static AndroidJavaClass ClassShareService =
            new AndroidJavaClass(ShareClassName);

        private const string JavaObject_ShareModeBuilder =
            "com.bytedance.ttgame.tob.optional.share.api.TTShareModel$Builder";

        private static AndroidJavaClass TTShareItemTypeEnum =
            new AndroidJavaClass("com.bytedance.ttgame.tob.optional.share.api.TTShareItemType");

        private static AndroidJavaClass TTShareContentTypeEnum =
            new AndroidJavaClass("com.bytedance.ttgame.tob.optional.share.api.TTShareContentType");

        // public static AndroidJavaObject GetShareService()
        // {
        //     return AndroidCommonServiceBridgeFactory.GetService(ClassShareService);
        // }

        public static AndroidJavaObject CSharpShareModeToJavaObject(ShareModel shareModel, AndroidJavaProxy callback)
        {
            var androidJavaObject = new AndroidJavaObject(JavaObject_ShareModeBuilder);
            androidJavaObject.Call<AndroidJavaObject>("setShareType", GetShareType(shareModel.ShareType));
            androidJavaObject.Call<AndroidJavaObject>("setShareContentType",
                GetShareContentType(shareModel.ShareType));
            SetMediaPathList(shareModel, androidJavaObject);
            SetShareToPublishOption(shareModel, androidJavaObject);

            androidJavaObject.Call<AndroidJavaObject>("setEventCallBack", callback);
            return androidJavaObject.Call<AndroidJavaObject>("build");
        }

        private static void SetMediaPathList(ShareModel shareModel, AndroidJavaObject androidJavaObject)
        {
            var shareModelMediaPathArray = shareModel.MediaPathArray;
            if (shareModelMediaPathArray != null && shareModelMediaPathArray.Length > 0)
            {
                switch (shareModel.ShareType)
                {
                    case ShareTypeEnum.SHARE_IMAGE_TO_CHAT:
                    case ShareTypeEnum.SHARE_IMAGE_TO_PUBLISH:
                        androidJavaObject.Call<AndroidJavaObject>("setImageList",
                            InsertArrayToJavaArrayList(shareModelMediaPathArray));
                        break;
                    case ShareTypeEnum.SHARE_VIDEO_TO_PUBLISH:
                        androidJavaObject.Call<AndroidJavaObject>("setVideoList",
                            InsertArrayToJavaArrayList(shareModelMediaPathArray));
                        break;
                    case ShareTypeEnum.SHARE_VIDEO_IMAGE_TO_PUBLISH:
                        androidJavaObject.Call<AndroidJavaObject>("setImageVideoList",
                            InsertArrayToJavaArrayList(shareModelMediaPathArray));
                        break;
                }
            }
            else
            {
                SDKInternalLog.E("MediaPathArray is null...");
            }
        }

        private static void SetShareToPublishOption(ShareModel shareModel, AndroidJavaObject androidJavaObject)
        {
            var shareToPublishOption = shareModel.ShareToPublishOption;
            if (shareToPublishOption != null)
            {
                if (shareToPublishOption.HashTags != null &&
                    shareToPublishOption.HashTags.Length > 0)
                {
                    androidJavaObject.Call<AndroidJavaObject>("setHashTagList",
                        InsertArrayToJavaArrayList(shareToPublishOption.HashTags));
                }
                
                if (!string.IsNullOrEmpty(shareToPublishOption.Title))
                {
                    androidJavaObject.Call<AndroidJavaObject>("setTitle", shareModel.ShareToPublishOption.Title);
                }
                if (!string.IsNullOrEmpty(shareToPublishOption.Text))
                {
                    androidJavaObject.Call<AndroidJavaObject>("setText", shareModel.ShareToPublishOption.Text);
                }

                if (!string.IsNullOrEmpty(shareToPublishOption.State))
                {
                    androidJavaObject.Call<AndroidJavaObject>("setState", shareToPublishOption.State);
                }

                var shareToPublish =
                    new AndroidJavaObject("java.lang.Boolean", shareToPublishOption.ShareToPublish);
                androidJavaObject.Call<AndroidJavaObject>("setShareToPublish", shareToPublish);
                if (shareToPublishOption.extra != null && shareToPublishOption.extra.Count > 0)
                {
                    androidJavaObject.Call<AndroidJavaObject>("setGameExtra",
                        AndroidSDKInternalHelper.CCharpDictionaryToJavaJsonObject(shareToPublishOption.extra));
                }
            }
        }

        private static AndroidJavaObject InsertArrayToJavaArrayList(IEnumerable<string> shareModelMediaPathArray)
        {
            var javaArrayList = new AndroidJavaObject("java.util.ArrayList");
            foreach (var s in shareModelMediaPathArray)
            {
                javaArrayList.Call<bool>("add", s);
            }

            return javaArrayList;
        }

        private static AndroidJavaObject GetShareType(ShareTypeEnum shareType)
        {
            return TTShareItemTypeEnum.GetStatic<AndroidJavaObject>(shareType == ShareTypeEnum.SHARE_IMAGE_TO_CHAT
                ? "DY_IM"
                : "DY");
        }

        private static AndroidJavaObject GetShareContentType(ShareTypeEnum shareTyle)
        {
            string enumFieldName;
            if (shareTyle == ShareTypeEnum.SHARE_IMAGE_TO_PUBLISH ||
                shareTyle == ShareTypeEnum.SHARE_IMAGE_TO_CHAT)
            {
                enumFieldName = "IMAGE";
            }
            else if (shareTyle == ShareTypeEnum.SHARE_VIDEO_TO_PUBLISH)
            {
                enumFieldName = "VIDEO";
            }
            else
            {
                enumFieldName = "IMAGE_VIDEO";
            }

            return TTShareContentTypeEnum.GetStatic<AndroidJavaObject>(enumFieldName);
        }
    }
}
#endif