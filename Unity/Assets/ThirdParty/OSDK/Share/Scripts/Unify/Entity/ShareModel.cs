namespace Douyin.Game
{
    /// <summary>
    /// 抖音分享配置模型
    /// </summary>
    public class ShareModel
    {
        /// <summary>
        /// 抖音分享场景，必须，默认为分享至发布页
        /// </summary>
        public ShareTypeEnum ShareType = ShareTypeEnum.SHARE_IMAGE_TO_PUBLISH;
        
        /// <summary>
        /// 分享媒体路径来源(仅iOS需要填，Android不感知)，即 MediaPathArray 数组中路径是沙盒路径还是系统相册路径
        /// </summary>
        public MediaSourceEnum MediaSource = MediaSourceEnum.SANDBOX;
        
        /// <summary>
        /// 抖音分享媒体资源路径数组，必须，支持本地沙盒路径、系统相册路径，资源路径类型与 ContentType 设置对齐
        /// </summary>
        public string[] MediaPathArray;
        
        /// <summary>
        /// 抖音分享发布页场景配置，可选，仅分享到发布页场景时生效
        /// </summary>
        public ShareSceneDouyinOption ShareToPublishOption;
    }
}