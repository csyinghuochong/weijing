using UnityEngine.Scripting;

namespace Douyin.Game
{
    [Preserve]
    public static class SDKInternalShareServiceFactory
    {
        private static IShareService _shareService;

        [Preserve]
        public static IShareService CreateService()
        {
            if (_shareService != null)
            {
                return _shareService;
            }
#if UNITY_EDITOR
            _shareService = new EditorShareServiceImpl();
#elif UNITY_ANDROID
            _shareService = new AndroidShareServiceImpl();
#elif UNITY_IOS
            // iOS 不接入 OSDK Share，保持与 Core/DataLink/Douyin 工厂一致
            //_shareService = new iOSShareServiceImpl();
#endif
            return _shareService;
        }
    }
}