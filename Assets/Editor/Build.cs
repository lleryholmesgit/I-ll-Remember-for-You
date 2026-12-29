using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Porch.Editor
{
    public static class Build
    {
        const string Scene = "Assets/Scenes/Harlan Creek.unity";
        [MenuItem("Porch Light/Configure project")]
        public static void Prepare()
        {
            PlayerSettings.productName = "I'll Remember for You";
            PlayerSettings.companyName = "Yuanlin";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,"com.ellery.Porchlight");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,"com.ellery.Remember");
            PlayerSettings.bundleVersion = "0.3.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.iOS.simulatorSdkArchitecture=AppleMobileArchitectureSimulator.ARM64;
            PlayerSettings.iOS.hideHomeButton = true;
            PlayerSettings.iOS.deferSystemGesturesMode = UnityEngine.iOS.SystemGestureDeferMode.BottomEdge;
            PlayerSettings.defaultScreenWidth = 1440;
            PlayerSettings.defaultScreenHeight = 810;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            // Let a Mac launched behind another window submit its first frames.
            PlayerSettings.runInBackground = EditorUserBuildSettings.activeBuildTarget==BuildTarget.StandaloneOSX;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.SplashScreen.show = false;
            Texture2D icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/PorchIcon.png");
            if(icon)PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
            if(!File.Exists(Scene)||Application.isBatchMode){
                var level=File.Exists(Scene)?EditorSceneManager.OpenScene(Scene,OpenSceneMode.Single):
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                if(UnityEngine.Object.FindFirstObjectByType<PorchGame>()==null) {
                    new GameObject("Harlan Creek").AddComponent<PorchGame>();
                    EditorSceneManager.SaveScene(level,Scene);
                }
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene,true) };
            AssetDatabase.SaveAssets();
            Debug.Log("PORCH: prepared.");
        }
        static void Export(BuildTarget target,string relative,bool dev)
        {
            Prepare();
            var folder=Environment.GetEnvironmentVariable("PORCH_OUTPUT");
            string output=Path.GetFullPath(Path.Combine(string.IsNullOrEmpty(folder)?"Builds":folder,relative));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                target=target, scenes=new[]{Scene}, locationPathName=output,
                options=dev?BuildOptions.Development:BuildOptions.None});
            if(result.summary.result!=BuildResult.Succeeded)
                throw new Exception($"Build failed with {result.summary.totalErrors} errors");
            Debug.Log("PORCH: exported "+output);
        }
        [MenuItem("Porch Light/Open Harlan Creek")]
        static void OpenStory()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||
               !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(Scene,OpenSceneMode.Single);
            Selection.activeObject=UnityEngine.Object.FindFirstObjectByType<PorchGame>();
        }
        [MenuItem("Porch Light/Mac playtest")]
        public static void Mac() => Export(BuildTarget.StandaloneOSX,"Remember.app",false);
        public static void Development() => Export(BuildTarget.StandaloneOSX,"Lab.app",true);
        [MenuItem("Porch Light/iOS Xcode project")]
        public static void Phone(){
            PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
            Export(BuildTarget.iOS,"iOS",false);
        }
        [MenuItem("Porch Light/iOS simulator project")]
        public static void Simulator(){
            PlayerSettings.iOS.sdkVersion=iOSSdkVersion.SimulatorSDK;
            Export(BuildTarget.iOS,"Simulator",true);
        }
    }
}
