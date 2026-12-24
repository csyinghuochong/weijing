using System;
using System.Runtime.InteropServices;
using UnityEngine;

#if false // iOS 不接入 OSDK Share
namespace Douyin.Game
{
    public class iOSShareServiceImpl : IShareService
    {
        private delegate void OSDKShareCallback(int errorCode, string errorMsg, int subErrorCode);

        private static Action<BaseErrorEntity<ShareErrorEnum>> _shareCallback;
        
        public void Share(ShareModel shareModel, Action<BaseErrorEntity<ShareErrorEnum>> shareCallback)
        {
            _shareCallback = shareCallback;
            var option = shareModel.ShareToPublishOption;
            var extraJsonString = "";
            if (option?.extra != null)
            {
                extraJsonString = JsonUtility.ToJson(option.extra);
            }
            OSDKShare(
                (int)shareModel.ShareType,
                (int)shareModel.MediaSource,
                shareModel.MediaPathArray,
                shareModel.MediaPathArray?.Length ?? 0,
                option?.HashTags,
                option?.HashTags.Length ?? 0,
                option?.State,
                option?.ShareToPublish ?? false,
                option?.Title,
                option?.Text,
                extraJsonString,
                OSDKShareCallbackMethod);
        }

        [DllImport("__Internal")]
        private static extern void OSDKShare(
            int shareType, 
            int mediaSource, 
            string[] mediaPathArray, 
            int mediaPathArrayCount,
            string[] hashTags, 
            int hashTagsCount,
            string state, 
            bool shareToPublish, 
            string title, 
            string text, 
            string extraJsonString, 
            OSDKShareCallback callback);

        [AOT.MonoPInvokeCallback(typeof(OSDKShareCallback))]
        private static void OSDKShareCallbackMethod(int errorCode, string errorMsg, int subErrorCode)
        {
            SDKInternalUnityDispatcher.PostTask(() =>
            {
                if (_shareCallback == null) return;
                var errorWrapper = new iOSShareErrorWrapper();
                var errorEntity = new BaseErrorEntity<ShareErrorEnum>();
                // 二级错误码 - 错误信息，例如：20002 - 参数错误
                errorMsg = $"{subErrorCode} - {errorMsg}";
                var wrapperEntity = errorWrapper.Wrapper(errorEntity, errorCode, errorMsg);
                _shareCallback(wrapperEntity);
            });
        }
    }
}
#endif