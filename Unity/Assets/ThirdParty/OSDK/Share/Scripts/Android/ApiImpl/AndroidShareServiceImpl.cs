using System;
using UnityEngine;

#if UNITY_ANDROID
namespace Douyin.Game
{
    public class AndroidShareServiceImpl : IShareService
    {
        public void Share(ShareModel shareModel, Action<BaseErrorEntity<ShareErrorEnum>> shareCallback)
        {
            AndroidSDKInternalHelper.RunOnAndroidUIThread(() =>
            {
                var activity = AndroidSDKInternalHelper.GetActivity();
                var shareEventCallback = new ShareEventCallback(shareCallback);
                var javaShareMode =
                    AndroidShareServiceBridgeFactory.CSharpShareModeToJavaObject(shareModel, shareEventCallback);
                AndroidUnityBridge.CallServiceMethod(AndroidShareServiceBridgeFactory.ShareClassName, "share", activity,
                    javaShareMode);
            });
        }

        private sealed class ShareEventCallback : AndroidJavaProxy
        {
            private Action<BaseErrorEntity<ShareErrorEnum>> _shareCallback;

            public ShareEventCallback(Action<BaseErrorEntity<ShareErrorEnum>> shareCallback) : base(
                AndroidShareServiceBridgeFactory.Callback_Share)
            {
                _shareCallback = shareCallback;
            }

            public void onShareResultEvent(AndroidJavaObject shareResult)
            {
                if (shareResult != null)
                {
                    SDKInternalUnityDispatcher.PostTask(() =>
                    {
                        var errorCode = shareResult.Get<int>("errorCode");
                        var subErrorCode = shareResult.Get<int>("subErrorCode");
                        var errorMsg = shareResult.Get<string>("errorMsg");
                        var androidShareErrorWrapper = new AndroidShareErrorWrapper();
                        var baseErrorEntity = new BaseErrorEntity<ShareErrorEnum>();
                        _shareCallback?.Invoke(androidShareErrorWrapper.Wrapper(baseErrorEntity, errorCode, "subCode="+subErrorCode+", msg="+errorMsg));
                    });
                }
            }
        }
    }
}
#endif