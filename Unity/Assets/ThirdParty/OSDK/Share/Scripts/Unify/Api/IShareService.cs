using System;

namespace Douyin.Game
{
    public interface IShareService
    {
        /// <summary>
        /// 抖音分享
        /// </summary>
        /// <param name="shareModel">分享配置模型</param>
        /// <param name="shareCallback">分享结果回调</param>
        void Share(ShareModel shareModel, Action<BaseErrorEntity<ShareErrorEnum>> shareCallback);
    }
}