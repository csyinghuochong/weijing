namespace Douyin.Game
{
    public enum ShareErrorEnum
    {
        // 成功
        SUCCESS = 0,
        // 未知错误
        UNKNOW = -1,
        // 用户手动取消
        USER_CANCEL = -2,
        // 发送失败
        SEND_ERROR = -3,
        // 分享权限问题，可能原因：1.抖音开放平台未授权；2.相册未授权，分享视频和图片需提供相册权限，要求抖音APP相册权限+游戏APP相册权限都授权。
        PERMISSION = -4,
        // 分享内容不支持，可能原因：1.iOS不支持分享视频至抖音好友
        SHARE_CONTENT_TYPE_UNAVAILABLE = -5,
        // 抖音未安装
        UNINSTALL_DOUYIN = -6,
        // 文件资源解析失败
        FILE_PARSE_ERROR = -7,
        // SDK未初始化
        SDK_UNINIT = -100,
        // 云控能力关闭
        SHARE_UNAVAILABLE =  -101,
        // 云游环境不支持分享
        SHAER_UNSUPPORT_CLOUDGAME = -102,
        // 文件资源文件错误
        SHARE_RESOURCE_ERROR = -103
    }
}