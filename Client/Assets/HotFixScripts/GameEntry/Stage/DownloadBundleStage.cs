using Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace GameEntry.Stage
{
    internal class DownloadBundleStage : FsmState
    {
        MonoBehaviour _runner;

        ulong _totalSize;
        List<IResourceLocation> _downloadLocations = new List<IResourceLocation>();
        public DownloadBundleStage(MonoBehaviour runner)
        {
            _runner = runner;
        }
        protected override void OnEnter()
        {
            // 重入安全：OnEnter 每次都要重置可变状态，否则"重试"会把旧的
            // 下载清单和体积累加两次。
            _downloadLocations.Clear();
            _totalSize = 0;

            try
            {
                CollectBundleInfo();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            Debug.Log($"Need download bundle Size: {Utility.FormatByteSize(_totalSize)}");
            if (_totalSize > 0)
            {
                var uiData = new GameEntryMsgBoxData()
                {
                    content = $"{Utility.FormatByteSize(_totalSize)}",
                    callback = (result) =>
                    {
                        if (result)
                        {
                            _runner.StartCoroutine(DoTask());
                        }
                        else
                        {
                            AppHelper.QuitGame();
                        }
                    }
                };
                FW.UIMgr.OpenPopup("GameEntry/UIGameEntryMsgBox", uiData);
            }
            else
            {
                GameEntryMgr.I.BundleDownloadSucceeded = true;
                ChangeState<DownloadConfigDataStage>();
            }
        }

        IEnumerator DoTask()
        {
            bool succeeded = false;
            yield return DownloadBundles(result => succeeded = result);
            GameEntryMgr.I.BundleDownloadSucceeded = succeeded;

            if (succeeded)
            {
                ChangeState<DownloadConfigDataStage>();
            }
            else
            {
                StageErrorHelper.ShowRetrySkip("资源下载失败，请检查网络",
                    onRetry: () => ChangeState<DownloadBundleStage>(),
                    onSkip: () => ChangeState<DownloadConfigDataStage>());
            }
        }

        void CollectBundleInfo()
        {
            var bundleLocations = new HashSet<IResourceLocation>();
            foreach (var loc in GameEntryMgr.I.AllLocations)
            {
                if (loc.HasDependencies)
                {
                    foreach (var dep in loc.Dependencies)
                    {
                        bundleLocations.Add(dep);
                    }
                }
            }

            foreach (var location in bundleLocations)
            {
                if (location.Data is ILocationSizeData sizeData)
                {
                    var size = (ulong)sizeData.ComputeSize(location, Addressables.ResourceManager);
                    if (size > 0)
                    {
                        _downloadLocations.Add(location);
                        Debug.Log($"Need download location：{location.PrimaryKey}");
                        _totalSize += size;
                    }
                }
            }
        }

        IEnumerator DownloadBundles(Action<bool> completedCb)
        {
            AsyncOperationHandle downloadHandle;
            try
            {
                downloadHandle = Addressables.DownloadDependenciesAsync(_downloadLocations, false);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                completedCb?.Invoke(false);
                yield break;
            }

            yield return null;

            var remainingTime = 0f;
            while (!downloadHandle.IsDone)
            {
                remainingTime -= Time.deltaTime;

                if (remainingTime <= 0f)
                {
                    remainingTime = .3f;

                    var status = downloadHandle.GetDownloadStatus();
                    if (status.TotalBytes > 0) // 加一层判断
                    {
                        var progressEvent = LoadingProgressEvent.Create(status.Percent, $"{Utility.FormatByteSize((ulong)status.DownloadedBytes)} / {Utility.FormatByteSize((ulong)status.TotalBytes)}");
                        FW.EventMgr.BroadcastAsync(progressEvent);
                    }
                }

                yield return null;
            }

            // P0-5：下载完成后必须检查结果，失败不能当成成功继续往下走。
            bool succeeded = downloadHandle.Status == AsyncOperationStatus.Succeeded;
            if (!succeeded)
            {
                Debug.LogError($"bundle download failed: {downloadHandle.OperationException}");
            }

            Addressables.Release(downloadHandle);
            Debug.Log($"All bundle download finished, succeeded={succeeded}");
            completedCb?.Invoke(succeeded);
        }

        protected override void OnLeave()
        {
            FW.ResMgr.BundleDownloadCompleted -= OnDownloadCompleted;
        }

        void OnDownloadCompleted()
        {
            
        }
    }
}
