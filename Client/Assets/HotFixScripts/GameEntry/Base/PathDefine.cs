using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameEntry
{
    public partial class PathDefine
    {
        public static string platformSubFolder = PlatformMappingService.GetPlatformPathSubFolder();
        public static string remoteUrl => AppInfo.GetResUpdateUrl();

        /// <summary>
        /// URL 拼接必须用 '/'，不能用 Path.Combine（Windows 下会插入 '\'）。
        /// </summary>
        private static string UrlCombine(string baseUrl, params string[] parts)
        {
            var sb = new StringBuilder(baseUrl.TrimEnd('/'));
            foreach (var part in parts)
            {
                if (string.IsNullOrEmpty(part))
                    continue;
                sb.Append('/').Append(part.Trim('/'));
            }
            return sb.ToString();
        }

        // 所有热更资源统一放在 <remoteUrl>/Hotupdate 下（与 HttpServer/Hotupdate 对应）
        public const string hotUpdateSubFolder = "Hotupdate";

        // 远程 URL 用属性按需计算：避免在 AppInfo.Initialize 之前被访问时把空 base 缓存下来
        public static string remoteHotUpdateUrl => UrlCombine(remoteUrl, hotUpdateSubFolder);

        public static string remoteBundleUrl => UrlCombine(remoteHotUpdateUrl, platformSubFolder, "Bundles");

        public static string remoteCatalogUrl => UrlCombine(remoteHotUpdateUrl, platformSubFolder, "catalog.json");
        public static string remoteCatalogHashUrl => remoteCatalogUrl.Replace(".json", ".hash");

        public static string remoteVersionUrl => UrlCombine(remoteHotUpdateUrl, platformSubFolder, "version.txt");


        //随安装包一起的原始catalog路径
        public static readonly string originCatalogPath = Path.Combine(Addressables.RuntimePath, "catalog.json");
        public static readonly string originCatalogHashPath = originCatalogPath.Replace(".json", ".hash");

        public static readonly string persistentBundlePath = Path.Combine(Application.persistentDataPath, "Bundles");
        //经过热更后下载的最新Catalog
        public static readonly string persistentCatalogPath = Path.Combine(Application.persistentDataPath, "catalog.json");
        public static readonly string persistentCatalogHashPath = persistentCatalogPath.Replace(".json", ".hash");

        public static string remoteHotFixDllPath => UrlCombine(remoteHotUpdateUrl, platformSubFolder, "HotFixDll");

        public static string remoteHotFixDllManifest => UrlCombine(remoteHotUpdateUrl, platformSubFolder, "hotFixDllManifest.json");

        public static readonly string originHotFixDllManifest = Path.Combine(Application.streamingAssetsPath, "hotFixDllManifest.json");

        public static readonly string persistentHotFixManifestPath = Path.Combine(Application.persistentDataPath, "hotFixDllManifest.json");

        public static readonly string metaDataPath = Path.Combine(Application.streamingAssetsPath, "MetaData");
        public static readonly string metaDataListPath = Path.Combine(Application.streamingAssetsPath, "metaDataList.json");

        public static readonly string originHotFixPath = Path.Combine(Application.streamingAssetsPath, "HotFixDll");

        public static readonly string persistentHotFixPath = Path.Combine(Application.persistentDataPath, "HotFixDll");

        public static readonly string persistentConfigDataPath = Path.Combine(Application.persistentDataPath, "Config");

        public static string remoteConfigDataPath => UrlCombine(remoteHotUpdateUrl, "Config");

        public static readonly string originConfigDataPath = Path.Combine(Application.streamingAssetsPath, "Config");

        // P0-6：记录当前安装包的 Application.buildGUID（由 Launcher 启动时写入）。
        // 覆盖安装后 buildGUID 变化，Launcher 据此清理旧的热更缓存。
        // 注意：Launcher.cs（AOT 程序集）不能引用 GameEntry 里的这个类型，那边
        // 必须用同样的文件名字面量重复写一份——改这里记得同步改 Launcher.cs。
        public static readonly string persistentBuildGuidStampPath = Path.Combine(Application.persistentDataPath, "hotfixBuildGuid.txt");
    }
}
