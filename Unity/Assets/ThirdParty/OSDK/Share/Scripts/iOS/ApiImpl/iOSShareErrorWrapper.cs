#if false // iOS 不接入 OSDK Share
namespace Douyin.Game
{
    public class iOSShareErrorWrapper : BaseErrorWrapper<ShareErrorEnum, BaseErrorEntity<ShareErrorEnum>>
    {
        protected override ShareErrorEnum ConvertCode(int code)
        {
            switch (code)
            {
                case 0:
                    return ShareErrorEnum.SUCCESS;
                case -1:
                    return ShareErrorEnum.UNKNOW;
                case -2:
                    return ShareErrorEnum.USER_CANCEL;
                case -3:
                    return ShareErrorEnum.SEND_ERROR;
                case -4:
                    return ShareErrorEnum.PERMISSION;
                case -5:
                    return ShareErrorEnum.SHARE_CONTENT_TYPE_UNAVAILABLE;
                case -6:
                    return ShareErrorEnum.UNINSTALL_DOUYIN;
                case -100:
                    return ShareErrorEnum.SDK_UNINIT;
                case -101:
                    return ShareErrorEnum.SHARE_UNAVAILABLE;
                case -103:
                    return ShareErrorEnum.SHARE_RESOURCE_ERROR;
                default:
                    return ShareErrorEnum.UNKNOW;
            }
        }
    }
}
#endif