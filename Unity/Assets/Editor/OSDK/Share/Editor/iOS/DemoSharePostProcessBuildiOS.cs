#if UNITY_EDITOR && UNITY_IOS
using System.Collections;
using System.IO;
using Douyin.Game;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace Demo.Douyin.Game
{
    public class DemoSharePostProcessBuildiOS
    {
        [PostProcessBuild((int)PostProcessBuildCallBackOrder.Share)]
        private static void OnPostprocessBuild(BuildTarget buildTarget, string buildPath)
        {
            if (buildTarget != BuildTarget.iOS) return;
            if (buildTarget == BuildTarget.iOS) return; // iOS 不接入 OSDK Share
            if (!OSDKEditorHelper.IsBuildDemoScene()) return;
            
            var projPath = PBXProject.GetPBXProjectPath(buildPath);
            var proj = new PBXProject();
            proj.ReadFromString(File.ReadAllText(projPath));
            var mainTargetGuid = OSDKXcodeProjectUtils.GetMainTargetGuid(proj);
            
            // Copy Demo文件
            const string mp4FileName = "osdk_share_test_movie.mp4";
            const string pngFileName = "osdk_share_test_pic.png";
            var originMp4FilePath = OSDKProjectPathUtils.ShareModuleDir + $"/Sample/Editor/{mp4FileName}";
            var originPngFilePath = OSDKProjectPathUtils.ShareModuleDir + $"/Sample/Editor/{pngFileName}";
            const string streamingAssetsPath = "Data/Raw/OSDKSampleResources";
            var streamingAssetsDir = $"{buildPath}/{streamingAssetsPath}";
            if (!Directory.Exists(streamingAssetsDir))
            {
                Directory.CreateDirectory(streamingAssetsDir);
            }
            if (File.Exists(originMp4FilePath))
            {
                var filePath = $"{streamingAssetsPath}/{mp4FileName}";
                var targetPath = $"{buildPath}/{filePath}";
                File.Copy(originMp4FilePath, targetPath, true);
                var fileGuid = proj.AddFile(filePath, filePath);
                proj.AddFileToBuild(mainTargetGuid, fileGuid);
            }
            if (File.Exists(originPngFilePath))
            {
                var filePath = $"{streamingAssetsPath}/{pngFileName}";
                var targetPath = $"{buildPath}/{filePath}";
                File.Copy(originPngFilePath, targetPath, true);
                var fileGuid = proj.AddFile(filePath, filePath);
                proj.AddFileToBuild(mainTargetGuid, fileGuid);
            }
            
            // 保存修改
            OSDKXcodeProjectUtils.SaveProject(proj, projPath);
        }
    }
}
#endif