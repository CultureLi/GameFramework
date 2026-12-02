using AOTBase;
using Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace GameEntry.Stage
{
    // 在Hybridclr setting面板中HotUpdateAssemblyDefinitions中添加热更程序集
    // 在打包时，Hybridclr会自动将这些程序集生成的dll从主程序中剔除
    // 所以打初始包时，需要将这些dll放在StreamingAssets中作为初始dll
    // 通过远端manifest和本地manifest对比，下载最新dll
    // 根据manifest中依赖关系，按顺序依次加载dll, 查找dll顺序为先PersistentPath,后StreamingAssets

    internal class DownloadHotfixDllStage : FsmState
    {
        MonoBehaviour _runner;
        HotFixDllManifest _localManifest;
        HotFixDllManifest _remoteManifest;
        string _remoteManifestJsonText;

        public DownloadHotfixDllStage(MonoBehaviour runner)
        {
            _runner = runner;
        }
        protected override void OnEnter()
        {
            if (!GameConfig.I.checkHotUpdate)
            {
                ChangeState<DownloadCatalogStage>();
                return;
            }
            _runner.StartCoroutine(DoHotFixTasks());
        }

        IEnumerator DoHotFixTasks()
        {
            try
            {
                LoadLocalManifest();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            yield return DownloadRemoteManifest();

            if (_remoteManifest == null)
            {
                // 远端 manifest 下载失败（重试用完），没法知道要不要更新代码，
                // 不能静默往下走——必须让用户知道并决定重试还是跳过。
                StageErrorHelper.ShowRetrySkip("获取热更清单失败，请检查网络",
                    onRetry: () => ChangeState<DownloadHotfixDllStage>(),
                    onSkip: () => ChangeState<DownloadCatalogStage>());
                yield break;
            }

            bool allSucceeded = true;
            yield return DownloadHotFixDlls(result => allSucceeded = result);

            if (allSucceeded)
            {
                ChangeState<DownloadCatalogStage>();
            }
            else
            {
                StageErrorHelper.ShowRetrySkip("热更DLL下载失败，请检查网络",
                    onRetry: () => ChangeState<DownloadHotfixDllStage>(),
                    onSkip: () => ChangeState<DownloadCatalogStage>());
            }
        }

        /// <summary>
        /// 加载本地manifest
        /// </summary>
        /// <returns></returns>
        void LoadLocalManifest()
        {
            Debug.Log("load local manifest");
            var text = FileUtility.ReadAllTextWithRelativePath("hotFixDllManifest.json");
            if (text == null)
            {
                Debug.LogError("local manifest text is null");
                return;
            }
            _localManifest = JsonUtility.FromJson<HotFixDllManifest>(text);
            DumpManifestInfo(_localManifest);
        }

        /// <summary>
        /// 下载远端manifest
        /// </summary>
        /// <returns></returns>
        IEnumerator DownloadRemoteManifest()
        {
            Debug.Log("download manifest start....");
            var url = PathDefine.remoteHotFixDllManifest;
            yield return FW.ResMgr.DownloadRemoteFile(url, (handler) =>
            {
                if (handler != null)
                {
                    Debug.Log("download manifest success!!!");
                    _remoteManifestJsonText = handler.text;
                    _remoteManifest = JsonUtility.FromJson<HotFixDllManifest>(_remoteManifestJsonText);
                    DumpManifestInfo(_remoteManifest);
                }
            });
        }

        void DumpManifestInfo(HotFixDllManifest manifest)
        {
            var str = string.Empty;
            foreach (var item in manifest.item)
            {
                str += $"{item.name} {item.hash}\n";
            }
            Debug.Log($"ManifestInfo {str}");
        }

        /// <summary>
        /// 对比hash，收集要下载的dll
        /// </summary>
        List<DllInfo> CollectNeedDownloadDlls()
        {
            Debug.Log("CollectNeedDownloadDlls");
            var needDownloadDlls = new List<DllInfo>();

            if (_remoteManifest == null || _localManifest == null)
                return needDownloadDlls;

            foreach (var remoteDll in _remoteManifest.item)
            {
                var localDll = _localManifest.item.Find(e => e.name == remoteDll.name);
                if (localDll != null)
                {
                    if (remoteDll.hash != localDll.hash)
                    {
                        needDownloadDlls.Add(remoteDll);
                    }
                }
                else
                {
                    needDownloadDlls.Add(remoteDll);
                }
            }
            Debug.Log($"need download dlls count: {needDownloadDlls.Count}");

            foreach (var info in needDownloadDlls)
            {
                Debug.Log($"----need download dll: {info.name}");
            }
            return needDownloadDlls;
        }

        /// <summary>
        /// 下载dll：每个 DLL 用 FW.ResMgr.DownloadAndVerifyToFile 下载到临时文件 +
        /// 校验大小/哈希 + 原子改名，全部成功才算成功。任意一个失败都不会提交
        /// manifest/NeedRestart（P0-2），避免下次启动把失败/半截的更新当成已完成。
        /// </summary>
        IEnumerator DownloadHotFixDlls(Action<bool> completedCb)
        {
            var needDownloadDlls = CollectNeedDownloadDlls();
            if (needDownloadDlls.Count == 0)
            {
                completedCb?.Invoke(true);
                yield break;
            }

            Debug.Log("download dlls start....");
            var dir = PathDefine.persistentHotFixPath;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var results = new bool?[needDownloadDlls.Count];
            for (int i = 0; i < needDownloadDlls.Count; i++)
            {
                var index = i;
                var assembly = needDownloadDlls[i];
                var url = Path.Combine(PathDefine.remoteHotFixDllPath, $"{assembly.name}.dll.bytes");
                var savePath = Path.Combine(dir, $"{assembly.name}.dll.bytes");

                Debug.Log($"download dll {assembly.name}");
                _runner.StartCoroutine(FW.ResMgr.DownloadAndVerifyToFile(
                    url, savePath, assembly.size, assembly.hash, -1,
                    result => results[index] = result));
            }

            while (true)
            {
                var doneCount = 0;
                var successCount = 0;
                for (int i = 0; i < results.Length; i++)
                {
                    if (results[i].HasValue)
                    {
                        doneCount++;
                        if (results[i].Value)
                        {
                            successCount++;
                        }
                    }
                }

                var progress = (float)doneCount / results.Length;
                var progressEvent = LoadingProgressEvent.Create(progress, $"{(progress * 100f):F1}%");
                FW.EventMgr.BroadcastAsync(progressEvent);

                if (doneCount == results.Length)
                {
                    bool allSucceeded = successCount == results.Length;
                    if (allSucceeded)
                    {
                        // NeedRestart 只在全部确认下载成功后才置位——避免用户选"跳过"
                        // 之后还弹一次没意义的重启提示。
                        CheckNeedRestart(needDownloadDlls);
                        OverrideLocalManifest();
                    }
                    completedCb?.Invoke(allSucceeded);
                    yield break;
                }

                yield return null;
            }
        }

        /// <summary>
        /// 任何一个热更 DLL 变化都需要重启——它们都是 Launcher 一次性
        /// Assembly.Load 的，进程内没法热替换，不止 GameEntry 的依赖需要检查。
        /// </summary>
        public void CheckNeedRestart(List<DllInfo> needDownloadList)
        {
            if (needDownloadList.Count > 0)
            {
                GameEntryMgr.I.NeedRestart = true;
            }
        }

        /// <summary>
        /// 覆盖本地manifest文件。buildGUID 戳由 Launcher.ClearPersistentCache 在
        /// 每次启动时统一维护，这里不再写——否则只有发生过 DLL 热更的机器才会有该文件。
        /// </summary>
        public void OverrideLocalManifest()
        {
            Debug.Log("覆盖本地manifest文件");
            FileUtility.WriteAllTextAtomic(PathDefine.persistentHotFixManifestPath, _remoteManifestJsonText);
        }

    }
}