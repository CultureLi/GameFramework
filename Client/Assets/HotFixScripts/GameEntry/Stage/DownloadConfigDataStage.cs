using AOTBase;
using Framework;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GameEntry.Stage
{
    /// <summary>
    /// 下载配置表，因为配置表很独立，没有相互依赖，且没有依赖任何unity资源
    /// 单独拿出来更新，不用构建bundle，更新便捷
    /// </summary>
    internal class DownloadConfigDataStage : FsmState
    {
        MonoBehaviour _runner;
        public DownloadConfigDataStage(MonoBehaviour runner)
        {
            _runner = runner;
        }

        protected override void OnEnter()
        {
            if (!GameConfig.I.checkHotUpdate)
            {
                ChangeState<EntranceEndStage>();
                return;
            }
            _runner.StartCoroutine(DoTask());
        }

        IEnumerator DoTask()
        {
            Dictionary<string, string> localHashMap = null;
            try
            {
                var localHash = FileUtility.ReadAllText(Path.Combine(PathDefine.persistentConfigDataPath, "configHash.hash"));
                if (string.IsNullOrEmpty(localHash))
                {
                    localHash = FileUtility.ReadAllText(Path.Combine(PathDefine.originConfigDataPath, "configHash.hash"));
                }

                Debug.Log($"localConfigHash: {localHash}");

                if (!string.IsNullOrEmpty(localHash))
                {
                    localHashMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(localHash);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            // 本地 hash 文件缺失/损坏时不能是 null——后面 TryGetValue 会空引用，
            // 当成"本地什么都没有"处理，自然就会判定所有远端条目都需要下载。
            localHashMap ??= new Dictionary<string, string>();

            var remoteHash = string.Empty;
            yield return FW.ResMgr.DownloadRemoteFile(Path.Combine(PathDefine.remoteConfigDataPath, "configHash.hash"), handler =>
            {
                if (handler != null)
                {
                    remoteHash = handler.text;
                }
            });

            Debug.Log($"remoteConfigHash: {remoteHash}");

            Dictionary<string, string> remoteHashMap = null;
            if (!string.IsNullOrEmpty(remoteHash))
            {
                try
                {
                    remoteHashMap = JsonConvert.DeserializeObject<Dictionary<string, string>>(remoteHash);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            if (remoteHashMap == null)
            {
                // 远端 hash 下载/解析失败，不能当成"没有更新"静默放过——必须明确
                // 提示，让用户决定重试还是跳过这次配置更新。
                StageErrorHelper.ShowRetrySkip("获取配置更新信息失败，请检查网络",
                    onRetry: () => ChangeState<DownloadConfigDataStage>(),
                    onSkip: () => ChangeState<EntranceEndStage>());
                yield break;
            }

            var needDownloadZip = new List<string>();

            foreach ((var key, var hash) in remoteHashMap)
            {
                if (localHashMap.TryGetValue(key, out var hash2))
                {
                    if (!string.Equals(hash, hash2))
                    {
                        needDownloadZip.Add(key);
                        Debug.Log($"need download zip {key}");
                    }
                }
                else
                {
                    needDownloadZip.Add(key);
                }
            }

            if (needDownloadZip.Count > 0)
            {
                if (!Directory.Exists(PathDefine.persistentConfigDataPath))
                {
                    Directory.CreateDirectory(PathDefine.persistentConfigDataPath);
                }

                var hashFileTarDir = Path.Combine(PathDefine.persistentConfigDataPath, "configHash.hash");

                bool allZipsOk = true;
                foreach (var name in needDownloadZip)
                {
                    var remoteFile = Path.Combine(PathDefine.remoteConfigDataPath, name);
                    // tarFile 就是 zip 文件本身最终该在的位置——ConfigMgr.Initialize()
                    // 打开的正是这个路径。以前这里下载完只解压成散落文件扔在
                    // persistentConfigDataPath 里，tarFile 这个变量算出来却从未使用，
                    // zip 本身从没真正落盘，导致 ConfigMgr 永远读不到更新内容。
                    var tarFile = Path.Combine(PathDefine.persistentConfigDataPath, name);

                    // expectedHash 直接用 remoteHashMap 里现成的值：Luban 生成
                    // configHash.hash 时就是 SHA-256 截断前 4 字节（见
                    // ToolsSrc/luban/.../DefaultPipeline.cs），运行时按同样方式
                    // 截断对比，不用改 Luban。
                    var expectedHash = remoteHashMap[name];

                    bool zipOk = false;
                    yield return FW.ResMgr.DownloadAndVerifyToFile(remoteFile, tarFile, -1, expectedHash, 4, result => zipOk = result);

                    if (!zipOk)
                    {
                        allZipsOk = false;
                        break;
                    }
                }

                if (!allZipsOk)
                {
                    StageErrorHelper.ShowRetrySkip("配置文件下载失败，请检查网络",
                        onRetry: () => ChangeState<DownloadConfigDataStage>(),
                        onSkip: () => ChangeState<EntranceEndStage>());
                    yield break;
                }

                // 全部 zip 都确认下载成功才提交 hash——否则下次启动会以为配置
                // 已经是最新，实际上缺东西或还是旧的。
                FileUtility.WriteAllTextAtomic(hashFileTarDir, remoteHash);
                FW.CfgMgr.Initialize();
            }

            ChangeState<EntranceEndStage>();
        }
    }
}
