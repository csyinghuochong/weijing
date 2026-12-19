using UnityEngine;

namespace Douyin.Game
{
    public class OSDKStandardShare : MonoBehaviour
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
            // TODO 处理分享成功回调逻辑，例如发放奖励
        }
        
        /// <summary>
        /// 分享失败回调
        /// </summary>
        private void OnShareFailed(BaseErrorEntity<ShareErrorEnum> entity)
        {
            // TODO 处理分享失败回调逻辑，例如提示用户重新分享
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
    }
}