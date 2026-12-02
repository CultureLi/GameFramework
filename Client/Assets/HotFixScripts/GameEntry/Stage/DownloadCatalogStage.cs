using Framework;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace GameEntry.Stage
{
    internal class DownloadCatalogStage : FsmState
    {
        MonoBehaviour _runner;
        public DownloadCatalogStage(MonoBehaviour runner)
        {
            _runner = runner;
        }

        protected override void OnEnter()
        {
            if (!GameConfig.I.checkHotUpdate)
            {
                ChangeState<DownloadConfigDataStage>();
                return;
            }

            var oldLocators = Addressables.ResourceLocators.ToList();
            IResourceLocator localLocator = oldLocators.Find(e => e is ResourceLocationMap);
            if (localLocator == null)
            {
                ChangeState<DownloadConfigDataStage>();
            }
            else
            {
                _runner.StartCoroutine(DoTasks());
            }
        }

        IEnumerator DoTasks()
        {
            try
            {
                LoadLocalHash();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            bool hashOk = false;
            yield return DownloadRemoteHash(result => hashOk = result);

            if (!hashOk)
            {
                // 远端 hash 下载失败，不能当成"没有更新"静默放过——否则永远不会
                // 真正检查更新，也不会给用户任何提示。
                StageErrorHelper.ShowRetrySkip("获取资源更新信息失败，请检查网络",
                    onRetry: () => ChangeState<DownloadCatalogStage>(),
                    onSkip: () => ChangeState<DownloadConfigDataStage>());
                yield break;
            }

            yield return ReloadCatalog();
        }

        void LoadLocalHash()
        {
            var localHash = FileUtility.ReadAllText(new string[] { PathDefine.persistentCatalogHashPath, PathDefine.originCatalogHashPath });

            GameEntryMgr.I.LocalCatalogHash = localHash;
        }

        IEnumerator DownloadRemoteHash(Action<bool> completedCb)
        {
            //请求远端hash
            yield return FW.ResMgr.DownloadRemoteFile(PathDefine.remoteCatalogHashUrl,
                (handler) =>
                {
                    if (handler != null)
                    {
                        Debug.Log($"Download CatalogHash Success");
                        GameEntryMgr.I.RemoteCatalogHash = handler.text;
                        completedCb?.Invoke(true);
                    }
                    else
                    {
                        Debug.Log("Download CatalogHash Failed");
                        completedCb?.Invoke(false);
                    }
                });
        }

        IEnumerator ReloadCatalog()
        {
            Debug.Log($"local:{GameEntryMgr.I.LocalCatalogHash} remote:{GameEntryMgr.I.RemoteCatalogHash}");

            if (GameEntryMgr.I.IsCatalogHashChanged())
            {
                Debug.Log("ReloadRemoteCatalog");

                // 先把 catalog 的原始字节下载下来——不要再走“先 LoadContentCatalogAsync
                // 拿到 locator 再 locator.ToString() 落盘”的老路子，ResourceLocationMap
                // 没有重写 ToString()，写出来的是类型全名字符串，不是合法 JSON（P0-1）。
                byte[] catalogBytes = null;
                yield return FW.ResMgr.DownloadRemoteFile(PathDefine.remoteCatalogUrl, handler =>
                {
                    if (handler != null)
                    {
                        catalogBytes = handler.data;
                    }
                });

                if (catalogBytes == null)
                {
                    StageErrorHelper.ShowRetrySkip("下载资源目录失败，请检查网络",
                        onRetry: () => ChangeState<DownloadCatalogStage>(),
                        onSkip: () => ChangeState<DownloadConfigDataStage>());
                    yield break;
                }

                FileUtility.WriteAllBytesAtomic(PathDefine.persistentCatalogPath, catalogBytes);

                bool loaded = false;
                // 从刚写盘的本地文件加载，不对 URL 再发一次请求，避免 catalog 被下两遍。
                yield return TryLoadLocalCatalog(PathDefine.persistentCatalogPath, result => loaded = result);

                if (loaded)
                {
                    ChangeState<DownloadBundleStage>();
                }
                else
                {
                    StageErrorHelper.ShowRetrySkip("解析资源目录失败，请检查网络",
                        onRetry: () => ChangeState<DownloadCatalogStage>(),
                        onSkip: () => ChangeState<DownloadConfigDataStage>());
                }
            }
            else
            {
                Debug.Log("ReloadLocalCatalog");
                if (File.Exists(PathDefine.persistentCatalogPath))
                {
                    //加载本地catalog, 这里是沙盒目录中的
                    bool loaded = false;
                    yield return TryLoadLocalCatalog(PathDefine.persistentCatalogPath, result => loaded = result);

                    if (loaded)
                    {
                        ChangeState<DownloadConfigDataStage>();
                    }
                    else
                    {
                        // 本地持久化 catalog 已经坏了（可能是这次修复上线前的旧版本
                        // 写坏的），重试加载同一个坏文件没有意义——删掉自愈，
                        // 直接回退到随包内容继续流程。
                        Debug.LogWarning("[DownloadCatalogStage] 本地 catalog 校验失败，删除并回退随包内容");
                        try { File.Delete(PathDefine.persistentCatalogPath); } catch (Exception e) { Debug.LogException(e); }
                        ChangeState<DownloadConfigDataStage>();
                    }
                }
                else
                {
                    ChangeState<DownloadConfigDataStage>();
                }
            }
        }

        /// <summary>
        /// 从本地文件加载 catalog 并校验是否成功；只有校验通过才会真正切换
        /// Addressables 的 resource locator（移除旧的、装上新的）——校验失败
        /// 绝不碰现有 locator，保证旧资源始终可用（P0-1 的另一半）。
        /// </summary>
        IEnumerator TryLoadLocalCatalog(string localPath, Action<bool> completedCb)
        {
            var oldLocators = Addressables.ResourceLocators.ToList();
            IResourceLocator localLocator = oldLocators.Find(e => e is ResourceLocationMap);

            var handle = Addressables.LoadContentCatalogAsync(localPath);
            yield return handle;

            bool valid = handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null;
            IResourceLocator newLocator = valid ? handle.Result : null;
            handle.Release();

            if (!valid)
            {
                completedCb?.Invoke(false);
                yield break;
            }

            foreach (var locator in oldLocators)
            {
                Addressables.RemoveResourceLocator(locator);
            }

            CollectRemoteResInfo(localLocator, newLocator);
            FW.ResMgr.SetInternalIdTransform();

            completedCb?.Invoke(true);
        }

        void ModifyLocation(IResourceLocation location)
        {
            FW.ResMgr.ModifyBundleLocation(location.InternalId, Path.Combine(PathDefine.remoteBundleUrl, Path.GetFileName(location.InternalId)));
        }

        void CollectRemoteResInfo(IResourceLocator localCatalog, IResourceLocator remoteCatalog)
        {
            GameEntryMgr.I.AllLocations.Clear();
            foreach (var key in remoteCatalog.Keys)
            {
                if (!remoteCatalog.Locate(key, typeof(object), out var remoteLocations))
                    continue;
                foreach (var remoteLoc in remoteLocations)
                {
                    // 筛选出 AssetBundle 类型
                    if (remoteLoc.ResourceType != typeof(IAssetBundleResource))
                    {
                        GameEntryMgr.I.AllLocations.Add(remoteLoc);
                        continue;
                    }
                    // 查看 local 是否也有
                    bool foundInLocal = localCatalog.Locate(key, typeof(object), out var localLocations);

                    if (!foundInLocal)
                    {
                        ModifyLocation(remoteLoc);
                    }
                    else
                    {
                        var localLoc = localLocations[0]; // 默认只有一个
                        var localOptions = localLoc.Data as AssetBundleRequestOptions;
                        var remoteOptions = remoteLoc.Data as AssetBundleRequestOptions;

                        // 检查 hash 是否不同
                        string localHash = localOptions?.Hash ?? null;
                        string remoteHash = remoteOptions?.Hash ?? null;

                        if (localHash != remoteHash)
                        {
                            ModifyLocation(remoteLoc);
                        }
                    }
                }
            }
        }
    }
}
