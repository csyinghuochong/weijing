namespace Douyin.Game
{
    /// <summary>
    /// 抖音分享类型
    /// </summary>
    public enum ShareTypeEnum
    {
        SHARE_VIDEO_TO_PUBLISH = 1,     // 分享视频到发布页
        SHARE_IMAGE_TO_PUBLISH,         // 分享图片到发布页
        SHARE_IMAGE_TO_CHAT,            // 分享图片到聊天页
        SHARE_VIDEO_IMAGE_TO_PUBLISH,   // 分享图文混排到发布页，仅安卓支持
    }
    
    /// <summary>
    /// 资源链接源
    /// </summary>
    public enum MediaSourceEnum
    {
        SANDBOX = 1,    // 沙盒目录路径
        ALBUM = 2,      // 相册目录路径
        
    }
}