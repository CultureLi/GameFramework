using GameEntry;
using Newtonsoft.Json;
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Editor.Build
{
    public static partial class BuildTools
    {
        /// <summary>
        /// 生成整包版本文件：Resources/version.txt（JSON，VersionInfo），
        /// 并同步一份到 HttpServer/Hotupdate/&lt;Platform&gt;/version.txt 供客户端对比。
        /// 版本号直接取 Project Settings 里维护的 PlayerSettings.bundleVersion，
        /// 不需要在命令行再指定 -version。
        /// </summary>
        [MenuItem("BuildTools/生成Version文件")]
        public static void GenerateVersionFile()
        {
            var versionInfo = VersionInfo.Create(PlayerSettings.bundleVersion, DateTime.Now);
            var json = JsonConvert.SerializeObject(versionInfo, Formatting.Indented);

            // 1. 打进整包的 Resources/version.txt
            var resourcesDir = Path.Combine(Application.dataPath, "Resources");
            if (!Directory.Exists(resourcesDir))
            {
                Directory.CreateDirectory(resourcesDir);
            }

            var localPath = Path.Combine(resourcesDir, "version.txt");
            File.WriteAllText(localPath, json);
            // 新写入的文件要立刻导入 AssetDatabase，否则紧随其后的 BuildPlayer 可能打包不到。
            AssetDatabase.ImportAsset("Assets/Resources/version.txt", ImportAssetOptions.ForceSynchronousImport);

            // 2. 同内容放到远端目录（PathDefine.remoteVersionUrl 指向这里）
            var remoteDir = GetServerPlatformDir();
            if (!Directory.Exists(remoteDir))
            {
                Directory.CreateDirectory(remoteDir);
            }
            File.WriteAllText(Path.Combine(remoteDir, "version.txt"), json);

            Debug.Log($"[BuildTools] version.txt 已生成 appVersion={versionInfo.appVersion} resVersion={versionInfo.resVersion}");
        }

        /// <summary>
        /// 把整包里的 Resources/version.txt 原样拷贝到 HttpServer/Hotupdate/&lt;Platform&gt;/version.txt。
        /// 注意是"拷贝"而不是"重新生成"：必须跟 APK 里那份 resVersion 完全一致，
        /// 重新生成会带新的时间戳。文件不存在时兜底生成一份。
        /// </summary>
        public static void CopyVersionFileToServer()
        {
            var localPath = Path.Combine(Application.dataPath, "Resources", "version.txt");
            if (!File.Exists(localPath))
            {
                Debug.LogWarning("[BuildTools] Resources/version.txt 不存在，先生成一份");
                GenerateVersionFile();
                return;
            }

            var remoteDir = GetServerPlatformDir();
            if (!Directory.Exists(remoteDir))
            {
                Directory.CreateDirectory(remoteDir);
            }

            File.Copy(localPath, Path.Combine(remoteDir, "version.txt"), true);
            Debug.Log($"[BuildTools] version.txt 已拷贝到 {remoteDir}");
        }
    }
}
