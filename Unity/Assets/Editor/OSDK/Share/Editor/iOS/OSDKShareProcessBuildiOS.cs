#if UNITY_EDITOR && UNITY_IOS
using System.Collections;
using System.IO;
using Douyin.Game;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace OSDK.Share.Editor.iOS
{
    public class OSDKShareProcessBuildiOS
    {
        [PostProcessBuild((int)PostProcessBuildCallBackOrder.Share)]
        private static void OnPostprocessBuild(BuildTarget buildTarget, string buildPath)
        {
            if (buildTarget != BuildTarget.iOS) return;
            if (buildTarget == BuildTarget.iOS) return; // iOS 不接入 OSDK Share，与 Core/DataLink/Douyin 的 iOS 钩子保持一致

            var projPath = PBXProject.GetPBXProjectPath(buildPath);
            var proj = new PBXProject();
            proj.ReadFromString(File.ReadAllText(projPath));
            var mainTargetGuid = OSDKXcodeProjectUtils.GetMainTargetGuid(proj);
            
            // 添加权限描述
            var permissionDescription = "用于选择相册内的资源进行分享";
            if (!string.IsNullOrEmpty(OSDKIntegrationEditor.Instance.iOSPhotoLibraryUsageDescription)) {
                 permissionDescription = OSDKIntegrationEditor.Instance.iOSPhotoLibraryUsageDescription;
            }
            var appendInfo = new Hashtable
            {
                {"NSPhotoLibraryUsageDescription", permissionDescription},
                {
                    "LSApplicationQueriesSchemes", new ArrayList(1) {
                        "douyinsharesdk"
                    }
                }
            };
            OSDKXcodeProjectUtils.AddInfoPlistProperties(buildPath,appendInfo);
            // 添加动态库
            var embedFrameworkDir = "Frameworks/OSDK/Share/Plugins/iOS";
            var embedFrameworks = new[]
            {
                "UnionOpenPlatformShare.framework"
            };
            OSDKXcodeProjectUtils.AddEmbedFrameworks(proj, embedFrameworkDir, embedFrameworks, mainTargetGuid);
            // 保存修改
            OSDKXcodeProjectUtils.SaveProject(proj, projPath);
        }
    }
}
#endif