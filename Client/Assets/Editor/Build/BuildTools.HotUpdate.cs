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
        /// 服务端相关目录（Server / HttpServer / Jenkins）已从工程仓库统一移到
        /// E:\Work\MixedServer，构建产物也输出到这里。
        /// </summary>
        public const string kMixedServerRoot = @"E:\Work\MixedServer";

        /// <summary>热更资源根目录：E:\Work\MixedServer\HttpServer</summary>
        public static string GetHttpServerRoot()
        {
            return Path.Combine(kMixedServerRoot, "HttpServer");
        }

        /// <summary>
        /// 热更相关文件根目录：E:\Work\MixedServer\HttpServer\Hotupdate。
        /// 客户端 PathDefine.remoteHotUpdateUrl 与之对应。
        /// </summary>
        public static string GetHotUpdateServerRoot()
        {
            return Path.Combine(GetHttpServerRoot(), "Hotupdate");
        }

        /// <summary>
        /// 热更资源在 Hotupdate 下的平台目录：Hotupdate/&lt;Platform&gt;。
        /// 客户端 PathDefine.platformSubFolder 用的也是 PlatformMappingService，
        /// 两边必须一致（Android / Windows / iOS ...）。
        /// </summary>
        public static string GetServerPlatformDir()
        {
            return Path.Combine(GetHotUpdateServerRoot(), PlatformMappingService.GetPlatformPathSubFolder());
        }

        /// <summary>
        /// 把打包产出的所有热更相关文件一次性拷贝到 HttpServer/Hotupdate/&lt;Platform&gt;：
        ///   HotFixDll/*.dll.bytes      热更 DLL
        ///   hotFixDllManifest.json     DLL 清单
        ///   Bundles/*.bundle           Addressables bundle
        ///   catalog.json / catalog.hash
        ///   version.txt                整包版本信息
        /// Config 放在 HttpServer/Hotupdate/Config（客户端 remoteConfigDataPath 就是
        /// remoteHotUpdateUrl/Config，不按平台分），这里一起拷过去。
        /// </summary>
        [MenuItem("BuildTools/拷贝热更资源到HttpServer")]
        public static void CopyAllHotUpdateToServer()
        {
            var serverDir = GetServerPlatformDir();
            if (!Directory.Exists(serverDir))
            {
                Directory.CreateDirectory(serverDir);
            }

            Debug.Log($"[BuildTools] 开始拷贝热更资源到 {serverDir} ...");

            // 每个子步骤单独 try/catch：某一个失败不影响其余文件继续拷贝。
            try { CopyHotFixDllToServer(); } catch (Exception e) { Debug.LogError($"拷贝热更DLL失败：{e}"); }
            try { CopyBundlesToServer(); } catch (Exception e) { Debug.LogError($"拷贝Bundle失败：{e}"); }
            try { CopyVersionFileToServer(); } catch (Exception e) { Debug.LogError($"拷贝version失败：{e}"); }
            try { CopyConfigDataToServer(); } catch (Exception e) { Debug.LogError($"拷贝Config失败：{e}"); }

            Debug.Log($"[BuildTools] 热更资源拷贝完成：{serverDir}");
        }
    }
}
