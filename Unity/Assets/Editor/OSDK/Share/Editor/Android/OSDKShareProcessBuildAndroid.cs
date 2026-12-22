using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Douyin.Game
{
    public class OSDKShareProcessBuildAndroid : IPreprocessBuildWithReport
    {
        private static readonly string ShareGradleDir =
            $"{OSDKProjectPathUtils.SdkDir}/Share/Plugins/Android/Gradle";

        private static readonly string ShareDependienceConfigTemplatePath =
            Path.Combine(ShareGradleDir, "OSDK_Share_Dependencies_Config.gradle");

        public int callbackOrder => (int)PreProcessBuildCallBackOrder.Share;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android) return;
            // 自动配置模块Gradle
            AutoConfigGradle();
        }

        private static void AutoConfigGradle()
        {
            //Update Or Insert core dependencies
            OSDKMainTemplateGradle.Instance.UpdateOrInsertDependencies(ShareDependienceConfigTemplatePath);
        }
    }
}