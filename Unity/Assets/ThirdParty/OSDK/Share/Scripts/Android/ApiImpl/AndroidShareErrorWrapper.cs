#if UNITY_ANDROID
namespace Douyin.Game
{
    public class AndroidShareErrorWrapper : BaseErrorWrapper<ShareErrorEnum, BaseErrorEntity<ShareErrorEnum>>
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
                case -6:
                    return ShareErrorEnum.UNINSTALL_DOUYIN;
                case -5:
                    return ShareErrorEnum.FILE_PARSE_ERROR;
                case -100:
                    return ShareErrorEnum.SDK_UNINIT;
                case -101:
                    return ShareErrorEnum.SHARE_UNAVAILABLE;
                case -102:
                    return ShareErrorEnum.SHAER_UNSUPPORT_CLOUDGAME;
                default:
                    return ShareErrorEnum.UNKNOW;
            }
        }
    }
}
#endif