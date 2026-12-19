using System.Collections.Generic;
using Douyin.Game;
using UnityEngine.Scripting;

namespace Demo.Douyin.Game
{
    [Preserve]
    public class ShareDemoData : Singeton<ShareDemoData>
    {
        [Preserve]
        public void InsertDemoUIData(List<SecondLevelFunctionsEntity> list)
        {
            list.Add(new SecondLevelFunctionsEntity
            {
                CnContent = "分享",
                ThirdLevelFunctionsEntities = new List<ThirdLevelFunctionsEntity>()
                {
                    new ThirdLevelFunctionsEntity
                    {
                        NameId = DemoShareFunctionScript.ITEM_ID_DOUYIN_SHARE_VIDEO_TO_PUBLISH,
                        CnContent = "分享视频至抖音发布页"
                    },
                    new ThirdLevelFunctionsEntity
                    {
                        NameId = DemoShareFunctionScript.ITEM_ID_DOUYIN_SHARE_IMAGE_TO_PUBLISH,
                        CnContent = "分享图片至抖音发布页"
                    },
                    new ThirdLevelFunctionsEntity
                    {
                        NameId = DemoShareFunctionScript.ITEM_ID_DOUYIN_SHARE_IMAGE_TO_FRIEND,
                        CnContent = "分享图片至抖音好友"
                    },
#if UNITY_ANDROID
                    new ThirdLevelFunctionsEntity
                    {
                        NameId = DemoShareFunctionScript.ITEM_ID_DOUYIN_SHARE_IMAGE_VIDEO_TO_PUBLISH,
                        CnContent = "分享图文混排至抖音发布页"
                    }
#endif
                }
            });
        }
    }
}