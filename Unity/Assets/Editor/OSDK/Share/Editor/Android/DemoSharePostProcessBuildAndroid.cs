using System.IO;
using Douyin.Game;
using UnityEditor.Android;

namespace Demo.Douyin.Game
{
    public class DemoSharePostProcessBuildAndroid : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => (int)PreProcessBuildCallBackOrder.Share;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            // 处理demo场景使用的测试文件
            var targetDir = path + OSDKProjectPathUtils.SdkWorkDirAssets + "/OSDKSampleResources";
            if (!OSDKEditorHelper.IsBuildDemoScene())
            {
                if (Directory.Exists(targetDir))
                {
                    Directory.Delete(targetDir, true);
                }
                return;
            }

            var originMp4FilePath = OSDKProjectPathUtils.ShareModuleDir + "/Sample/Editor/osdk_share_test_movie.mp4";
            CopyFileToAndoridStudioDir(originMp4FilePath, targetDir, "osdk_share_test_movie.mp4");

            var originPngFilePath = OSDKProjectPathUtils.ShareModuleDir + "/Sample/Editor/osdk_share_test_pic.png";
            CopyFileToAndoridStudioDir(originPngFilePath, targetDir, "osdk_share_test_pic.png");
        }

        private static void CopyFileToAndoridStudioDir(string originFilePath, string targetDir, string targetFileName,
            bool isOverwrite = true)
        {
            if (!File.Exists(originFilePath))
            {
                SDKInternalLog.D("originFilePath not exits ---" + originFilePath);
                return;
            }

            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            File.Copy(originFilePath, Path.Combine(targetDir, targetFileName), isOverwrite);
        }
    }
}