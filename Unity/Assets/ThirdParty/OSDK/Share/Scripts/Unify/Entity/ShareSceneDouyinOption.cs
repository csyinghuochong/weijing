using System.Collections.Generic;

namespace Douyin.Game
{
    /// <summary>
    /// 抖音分享发布页可选配置，仅在 Scene = ShareSceneEnum.Douyin 时生效
    /// </summary>
    public class ShareSceneDouyinOption
    {
        /// <summary>
        /// 分享话题，Android 话题上限为 5 个，iOS 话题上限为 1 个
        /// </summary>
        public string[] HashTags;
        
        /// <summary>
        /// 分享跟踪标记，可传入 shareId 或者自定义值
        /// </summary>
        public string State;
        
        /// <summary>
        /// 分享是否跳过编辑页，默认为 False
        /// </summary>
        public bool ShareToPublish = false;

        /// <summary>
        /// 分享短标题
        /// </summary>
        public string Title;

        /// <summary>
        /// 分享描述文本内容
        /// </summary>
        public string Text;
        
        /// <summary>
        /// 额外协商分享参数信息，无特殊情况不传
        /// </summary>
        public Dictionary<string, string> extra;
    }
}