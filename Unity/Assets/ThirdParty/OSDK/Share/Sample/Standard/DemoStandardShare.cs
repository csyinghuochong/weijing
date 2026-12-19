using Demo.Douyin.Game;
using UnityEngine;

namespace Douyin.Game
{
    public class DemoStandardShare : MonoBehaviour
    {
        //【以下代码，外部方法】------------------------------------------------------------------

        /// <summary>
        /// 抖音分享
        /// </summary>
        /// <param name="shareModel">分享配置模型</param>
        public void Share(ShareModel shareModel)
        {
            OSDK.GetService<IShareService>().Share(shareModel, ShareCompletion);
        }

        //【以下代码，需要开发者完善】------------------------------------------------------------------

        /// <summary>
        /// 分享成功回调
        /// </summary>
        private void OnShareSuccess()
        {
            ShowToastAndPrint("分享成功");
        }

        /// <summary>
        /// 分享失败回调
        /// </summary>
        private void OnShareFailed(BaseErrorEntity<ShareErrorEnum> entity)
        {
            var msg = $"分享失败，code = {entity.ErrorEnum}, msg = {entity.Message}";
            ShowToastAndPrint(msg);
        }


        //【以下代码，开发者无需关注】------------------------------------------------------------------
        private void ShareCompletion(BaseErrorEntity<ShareErrorEnum> entity)
        {
            if (entity.ErrorEnum == ShareErrorEnum.SUCCESS)
            {
                OnShareSuccess();
            }
            else
            {
                OnShareFailed(entity);
            }
        }

        // 仅Demo使用函数
        public static DemoStandardShare Instance =>
            DemoGameObjectUtils.GetOrCreateGameObject<DemoStandardShare>();

        private static void ShowToastAndPrint(string message)
        {
            message = "Share " + message;
            DemoLog.D(message);
            ToastManager.Instance.ShowToast(message);
        }
    }
}