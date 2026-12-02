using UnityEngine;
using Framework;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Collections.Generic;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using Cysharp.Threading.Tasks;
using System;
using System.Linq;

namespace GameEntry
{
    public partial class GameEntryMgr : Singleton<GameEntryMgr>
    {
        public static async UniTaskVoid Entry()
        {
            I.Reset();

            FW.I.Initialize();
            AppInfo.Initialize();

            //收集消息类型
            ProtoTypeHelper.CollectMsgType();

            FW.UIMgr.CloseAll();

            Debug.Log("加载Login场景");
            //在completed回调中调用handler.WaitForCompletion(),或者加载其他资源会报错, 所以在帧末在处理
            ///Reentering the Update method is not allowed.  This can happen when calling WaitForCompletion on an operation while inside of a callback
            await FW.ResMgr.LoadSceneAsync("Login").ToUniTask(FW.CoroutineRunner);

            await UniTask.WaitForEndOfFrame(FW.CoroutineRunner);
            new GameObject("GameEntryStages").AddComponent<GameEntryStages>();
        }

        void Reset()
        {
            NeedRestart = false;
            RemoteCatalogHash = string.Empty;
            LocalCatalogHash = string.Empty;
            AllLocations.Clear();
            // 默认 true："没有 bundle 需要下载" 和 "下载成功" 语义上都算成功，
            // 只有 DownloadBundleStage 确认下载失败时才会置 false。
            BundleDownloadSucceeded = true;
        }

        internal Transform UIRoot
        {
            get; set;
        }

        internal string RemoteCatalogHash { get; set; }
        internal string LocalCatalogHash
        {
            get; set;
        }

        internal bool NeedRestart { get; set; }
        // DownloadBundleStage 写，EntranceEndStage 读：bundle 没全部下载成功就不能
        // 提交 catalog hash（否则下次启动会以为资源已经是最新，但其实缺东西）。
        internal bool BundleDownloadSucceeded { get; set; } = true;
        internal HashSet<IResourceLocation> AllLocations = new HashSet<IResourceLocation>();

        // catalogHash是否发生了变化，决定是否需要进行资源热更
        internal bool IsCatalogHashChanged()
        {
            if (string.IsNullOrEmpty(LocalCatalogHash) || string.IsNullOrEmpty(RemoteCatalogHash))
                return false;

            return LocalCatalogHash.CompareTo(RemoteCatalogHash) != 0;
        }

        internal void EnterGameMain()
        {
            var assembly = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "GameMain");

            if (assembly == null)
            {
                Debug.LogError("没有找到GameMain");
            }
            Type entry = assembly?.GetType("GameMain.GameMainEntryMgr");
            if (entry == null)
            {
                Debug.LogError("没有找到GameMain.GameMainEntry 入口");
            }
            entry?.GetMethod("Entry").Invoke(null, null);
        }
    }
}
