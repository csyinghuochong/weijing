using System;

#if UNITY_EDITOR
namespace Douyin.Game
{
    public class EditorShareServiceImpl : IShareService
    {
        public void Share(ShareModel shareModel, Action<BaseErrorEntity<ShareErrorEnum>> shareCallback)
        {
            if (OSDKIntegration.ShareMock == OSDKMockStatus.Success)
            {
                shareCallback?.Invoke(new BaseErrorEntity<ShareErrorEnum>()
                {
                    ErrorEnum = ShareErrorEnum.SUCCESS,
                    Message = "模拟验证 - 分享成功"
                });
            }
            else
            {
                shareCallback?.Invoke(new BaseErrorEntity<ShareErrorEnum>()
                {
                    ErrorEnum = ShareErrorEnum.SHARE_UNAVAILABLE,
                    Message = "模拟验证 - 分享失败"
                });
            }
        }
    }
}
#endif