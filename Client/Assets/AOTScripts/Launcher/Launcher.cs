using AOTBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace Launcher
{
    public partial class Launcher : MonoBehaviour
    {
        HotFixDllManifest _localManifest;
        private void Awake()
        {
            Addressables.InitializeAsync().WaitForCompletion();
        }

        private void Start()
        {
            StartCoroutine(DoLaunch());
        }

        private IEnumerator DoLaunch()
        {
            // 必须最先跑，且在读任何持久化热更数据之前完成：APP 覆盖安装后如果
            // buildGUID 跟上次启动时记录的不一致，先把本地热更缓存清空，
            // 回退到随包的 StreamingAssets 内容，避免新二进制加载跟旧构建配套的
            // 热更 DLL/AOT 元数据，出现诡异的类型/方法解析崩溃。
            ClearPersistentCache();

            yield return LoadMetaData();
            yield return LoadLocalManifest();
            yield return LoadHotFixDlls();

            EnterEntrance();
        }

        // 这几个路径字面量要跟 GameEntry/Base/PathDefine.cs 保持同步——Launcher 是 AOT
        // 程序集，不能反向引用热更程序集里的 PathDefine，只能在这里重复写一份。
        const string kHotFixDllFolderName = "HotFixDll";
        const string kHotFixManifestFileName = "hotFixDllManifest.json";
        const string kCatalogFileName = "catalog.json";
        const string kCatalogHashFileName = "catalog.hash";
        const string kConfigFolderName = "Config";
        const string kBuildGuidStampFileName = "buildGuid.txt";

        /// <summary>
        /// P0-6：APP 构建身份门禁。Application.buildGUID 在 Editor Play Mode 下永远是
        /// 空字符串（已查 Unity 官方文档确认），所以 Editor 下直接跳过——这条分支只能
        /// 用两次真机 Player 包覆盖安装来验证。
        /// 每次启动（buildGUID 非空时）都会把当前 buildGUID 写回 stamp 文件，
        /// 保证它记录的一定是"当前这套持久化缓存属于哪次构建"。
        /// </summary>
        void ClearPersistentCache()
        {
            var currentGuid = Application.buildGUID;
            if (string.IsNullOrEmpty(currentGuid))
            {
                // Editor Play Mode 没有构建身份，不参与门禁，也不写戳。
                return;
            }

            var persistentRoot = Application.persistentDataPath;
            var stampPath = Path.Combine(persistentRoot, kBuildGuidStampFileName);

            if (ReadStamp(stampPath) == currentGuid)
            {
                // 缓存就是本次构建写下的，直接放行。
                return;
            }

            bool persistedDataExists = AnyPersistentHotUpdateDataExists(persistentRoot);
            if (persistedDataExists)
            {
                Debug.LogWarning("[Launcher] buildGUID 跟上次记录的不一致，清空本地热更缓存，回退 StreamingAssets 重新走更新流程");

                TryDeleteDir(Path.Combine(persistentRoot, kHotFixDllFolderName));
                TryDeleteFile(Path.Combine(persistentRoot, kHotFixManifestFileName));
                TryDeleteFile(Path.Combine(persistentRoot, kCatalogFileName));
                TryDeleteFile(Path.Combine(persistentRoot, kCatalogHashFileName));
                TryDeleteDir(Path.Combine(persistentRoot, kConfigFolderName));
            }

            // 不管刚才有没有清缓存，都必须把戳更新成本次构建：
            // 1）全新安装时创建它；
            // 2）新包首次启动即使没有旧缓存可清，也不能留着旧戳——否则本次构建
            //    自己写入的资源/配置，下次启动又会被判定为"不一致"而清掉。
            TryWriteStamp(stampPath, currentGuid);
        }

        /// <summary>
        /// 持久化目录里是否已经存在任何热更产物（与 ClearPersistentCache 里删除的
        /// 目标保持一致）。只用于判断"有没有东西可清"。
        /// </summary>
        static bool AnyPersistentHotUpdateDataExists(string persistentRoot)
        {
            return Directory.Exists(Path.Combine(persistentRoot, kHotFixDllFolderName))
                || File.Exists(Path.Combine(persistentRoot, kHotFixManifestFileName))
                || File.Exists(Path.Combine(persistentRoot, kCatalogFileName))
                || File.Exists(Path.Combine(persistentRoot, kCatalogHashFileName))
                || Directory.Exists(Path.Combine(persistentRoot, kConfigFolderName));
        }

        static string ReadStamp(string stampPath)
        {
            try
            {
                return File.Exists(stampPath) ? File.ReadAllText(stampPath) : null;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return null;
            }
        }

        static void TryWriteStamp(string stampPath, string currentGuid)
        {
            try
            {
                File.WriteAllText(stampPath, currentGuid);
            }
            catch (Exception e)
            {
                // 写失败只会让下次启动再走一次门禁（多余的清理），不会漏清，安全。
                Debug.LogException(e);
            }
        }

        static void TryDeleteDir(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, true);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        IEnumerator LoadMetaData()
        {
            Debug.Log("load metaDataList");
            var localPath = Path.Combine(Application.streamingAssetsPath, "metaDataList.json");
            var req = UnityWebRequest.Get(localPath);
            yield return req.SendWebRequest();

            var text = req.downloadHandler.text;
            var metaDataInfo = JsonUtility.FromJson<MetaDataInfo>(text);

            Debug.Log("load meta data start....");
            foreach (var name in metaDataInfo.item)
            {
                localPath = Path.Combine(Application.streamingAssetsPath, "MetaData", name);

                var request = UnityWebRequest.Get(localPath);
                yield return request.SendWebRequest();

                int err = (int)HybridCLR.RuntimeApi.LoadMetadataForAOTAssembly(request.downloadHandler.data, HybridCLR.HomologousImageMode.SuperSet);
            }
            Debug.Log("load meta data end....");
        }

        IEnumerator LoadLocalManifest()
        {
            var pathList = new List<string>() { Application.persistentDataPath, Application.streamingAssetsPath };

            foreach (var path in pathList)
            {
                var pathUrl = Path.Combine(path, "hotFixDllManifest.json");
                var uwr = UnityWebRequest.Get(pathUrl);
                yield return uwr.SendWebRequest();

                if (uwr.result == UnityWebRequest.Result.Success)
                {
                    _localManifest = JsonUtility.FromJson<HotFixDllManifest>(uwr.downloadHandler.text);
                    break;
                }
            }

            if (_localManifest == null)
            {
                Debug.LogError("localManifect is Null");
            }
        }

        static bool IsAssemblyLoaded(string name)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name == name)
                    return true;
            }

            return false;
        }

        IEnumerator LoadHotFixDlls()
        {
            var sortedList = GetSortedDllList();
            Debug.Log($"HotFixDll count:{sortedList.Count}");
            foreach (var info in sortedList)
            {
                if (IsAssemblyLoaded(info.name))
                {
                    Debug.Log($"[Launcher] Load Assembly Success DLL: {info.name}");
                    continue;
                }

                var dllPath = Path.Combine(Application.persistentDataPath, "HotFixDll", $"{info.name}.dll.bytes");
                Debug.Log($"presistent dllPath: {dllPath}");

                if (File.Exists(dllPath))
                {
                    if (HashUtility.VerifyFile(dllPath, info.size, info.hash))
                    {
                        var bytes = File.ReadAllBytes(dllPath);
                        Assembly.Load(bytes);
                        Debug.Log($"presistent-----load dll: {info.name}");
                        continue;
                    }

                    // 校验失败：可能是下载中断/被改坏的半截文件。删掉它，
                    // 不要再用，往下走到 StreamingAssets 分支，用随包的可信版本。
                    Debug.LogError($"[Launcher] persistent dll 校验失败，删除并回退 StreamingAssets: {info.name}");
                    try { File.Delete(dllPath); } catch (Exception e) { Debug.LogException(e); }
                }

                dllPath = Path.Combine(Application.streamingAssetsPath, "HotFixDll", $"{info.name}.dll.bytes");
                Debug.Log($"streamingAsset dllPath: {dllPath}");
                var request = UnityWebRequest.Get(dllPath);
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Assembly.Load(request.downloadHandler.data);
                    Debug.Log($"streamingAsset-----load dll: {info.name}");
                }
            }
        }

        /// <summary>
        /// 把dll排个序，确保依赖的dll先加载
        /// </summary>
        /// <param name="remoteManifest"></param>
        /// <returns></returns>
        public List<DllInfo> GetSortedDllList()
        {
            List<DllInfo> sortedList = new List<DllInfo>();
            HashSet<string> visited = new HashSet<string>();

            void Visit(DllInfo info)
            {
                if (visited.Contains(info.name))
                    return;

                visited.Add(info.name);

                foreach (var dep in info.dependencies)
                {
                    Visit(info);
                }

                sortedList.Add(info);
            }

            foreach (var asm in _localManifest.item)
            {
                Visit(asm);
            }

            return sortedList;
        }


        void EnterEntrance()
        {
            Debug.Log("EnterEntrance");
            var entranceAssembly = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "GameEntry");

            if (entranceAssembly == null)
            {
                Debug.LogError("entranceAssembly is Null");
                return;
            }

            Type entry = entranceAssembly.GetType("GameEntry.GameEntryMgr");
            if (entry == null)
            {
                Debug.LogError("GameEntryMgr is Null");
                return;
            }
            var method = entry.GetMethod("Entry");
            if (method == null)
            {
                Debug.LogError("Entry Method is Null");
                return;
            }
            method.Invoke(null, null);
        }

        private void OnDestroy()
        {

        }
    }

}
