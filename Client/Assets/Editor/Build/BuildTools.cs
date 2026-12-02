using System;
using System.Linq;
using UnityEditor.Build.Reporting;
using UnityEditor;
using UnityEngine;
using System.IO;

namespace Assets.Editor.Build
{
    public class BuildParams
    {
        public string targetPlatform = "Android";
        public string platformDir = Path.Combine(BuildTools.GetHotUpdateServerRoot(), "Android");
        public bool buildAddressable = true;
        public bool buildHybridclr = true;
        public string outputPath = "../../Output/";
        public void DebugInfo()
        {
            Debug.Log($"DebugInfo ------------- targetPlatform: {targetPlatform}\n " +
                $"buildAddressable: {buildAddressable}\n" +
                $"buildHybridclr: {buildHybridclr}\n" +
                $"outputPath: {outputPath}\n"
                );
        }
    }

    public static partial class BuildTools
    {
        private static BuildParams buildParams = new BuildParams();

        [MenuItem("BuildTools/Build Full Game")]
        public static void BuildByCommandLine()
        {
            Debug.Log("BuildByCommandLine Start ...");
            CollectBuildParams();

            buildParams.platformDir = Path.Combine(GetHotUpdateServerRoot(), buildParams.targetPlatform);

            Init();

            SwitchToTargetPlatform();

            // HybridCLR 的 GenerateStripedAOTDlls 和最终 BuildPlayer 都依赖
            // EditorBuildSettings 里已启用的场景；列表为空会报 "Cannot build untitled scene"。
            EnsureBuildScenes();

            if (buildParams.buildHybridclr)
            {
                BuildHybridclrAll();
            }
            else
            {
                Debug.Log("Jump Build Hybridclr");
            }

            if (buildParams.buildAddressable)
            {
                // 生成图集
                GenerateSpriteAtlas.PackAllAtlases();
                // 生成sprite映射表
                GenerateSpriteMapper.GenSpriteMapper();
                // 构建Bundle
                BuildAddressables();
            }
            else
            {
                Debug.Log("Jump Build Addressables");
            }

            // 版本号取 PlayerSettings.bundleVersion（在 Project Settings 里维护），
            // 构建时生成 Resources/version.txt 并同步一份到 HttpServer。
            GenerateVersionFile();

            BuildPlayer();

            CopyConfigDataToServer();
        }

        /// <summary>
        /// 保证 EditorBuildSettings 至少启用了一个场景。
        /// HybridCLR 的 GenerateStripedAOTDlls 会先做一次 BuildPlayer，
        /// 场景列表为空时会失败并报 "Cannot build untitled scene"。
        /// </summary>
        private static void EnsureBuildScenes()
        {
            var scenes = EditorBuildSettings.scenes;
            if (scenes != null && scenes.Any(s => s.enabled))
                return;

            var launcher = scenes?.FirstOrDefault(s =>
                s.path.EndsWith("/Launcher.unity", StringComparison.OrdinalIgnoreCase));

            if (launcher == null)
            {
                Debug.LogError("[BuildTools] EditorBuildSettings 没有启用任何场景，且找不到 Launcher.unity，构建会失败");
                return;
            }

            launcher.enabled = true;
            EditorBuildSettings.scenes = scenes;
            Debug.Log("[BuildTools] EditorBuildSettings 没有启用场景，已自动启用 Launcher.unity");
        }

        private static void Init()
        {
            if (!Directory.Exists(buildParams.outputPath))
                Directory.CreateDirectory(buildParams.outputPath);

            if (Directory.Exists(buildParams.platformDir))
            {
                Directory.Delete(buildParams.platformDir, true);
            }
            Directory.CreateDirectory(buildParams.platformDir);
        }

        private static void CollectBuildParams()
        {
            string[] args = Environment.GetCommandLineArgs();
            foreach (string arg in args)
            {
                Debug.Log("Build Arg: " + arg);
            }
            buildParams.buildAddressable = GetArgument<bool>(args, "-buildAddressable", true);
            buildParams.targetPlatform = GetArgument<string>(args, "-targetPlatform", "Android");
            buildParams.outputPath = GetArgument<string>(args, "-outputPath", "../../Output/");
            buildParams.DebugInfo();
        }

        static T GetArgument<T>(string[] args, string name, T defaultValue)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].StartsWith(name))
                {
                    var split = args[i].Split('=');
                    var value = split[1];
                    return (T)Convert.ChangeType(value, typeof(T));
                }
            }
            return defaultValue;
        }

        static void SwitchToTargetPlatform()
        {
            var st = System.Diagnostics.Stopwatch.StartNew();
            var platform = buildParams.targetPlatform.ToLower() switch
            {
                "android" => BuildTarget.Android,
                "windows" => BuildTarget.StandaloneWindows64,
                "ios" => BuildTarget.iOS,
                _ => throw new Exception($"SwitchToTarget Error:{buildParams.targetPlatform} Don't Supported!!")
            };

            if (EditorUserBuildSettings.activeBuildTarget != platform)
            {
                BuildTargetGroup group = BuildPipeline.GetBuildTargetGroup(platform);
                EditorUserBuildSettings.SwitchActiveBuildTarget(group, platform);
                Debug.Log($"Switch To {platform} Finished !!");
            }
            // 版本号不再由构建脚本写死：统一在 Project Settings > Player > Version 维护，
            // 构建时 GenerateVersionFile() 从 PlayerSettings.bundleVersion 读取并生成 version.txt。
            LogTime("SwitchPlatform", st.ElapsedMilliseconds);
        }

        private static void BuildPlayer()
        {
            Debug.Log("Player Build Start ...");
            var st = System.Diagnostics.Stopwatch.StartNew();
            // 获取当前激活场景列表
            string[] scenes = GetEnabledScenes();

            string productName = PlayerSettings.productName;


            string buildTargetName = "";

            // 设置目标平台与输出文件名
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;

            string suffix = GetFileSuffix(target);
            var productFileName = $"{productName}{suffix}";

            var outputFilePath = Path.Combine(buildParams.outputPath, productFileName);

            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputFilePath,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            BuildSummary summary = report.summary;

            LogTime("BuildPlayer", st.ElapsedMilliseconds);
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($" {buildTargetName} Build Success，Output Path：{outputFilePath}");
            }
            else
            {
                Debug.LogError($"Build Failue：{summary.result}");
            }
        }

        private static string GetFileSuffix(BuildTarget target)
        {
            switch (target)
            {
                case BuildTarget.Android:
                    return ".apk";
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                    return ".exe";
                case BuildTarget.StandaloneOSX:
                    return ".app";
                case BuildTarget.iOS:
                    return ""; // iOS 构建是导出 Xcode 工程，无单一文件
                case BuildTarget.WebGL:
                    return ""; // WebGL 是一个目录
                default:
                    return "";
            }
        }

        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();
        }

        public static void LogTime(string key, long time)
        {
            var totalSeconds = time / 1000;
            var minutes = totalSeconds / 60;
            var seconds = totalSeconds %= 60;

            Debug.Log($"TimeCost {key} --> {minutes}m : {seconds}s");
        }
    }

}