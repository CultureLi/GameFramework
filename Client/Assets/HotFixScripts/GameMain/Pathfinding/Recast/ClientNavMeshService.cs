using System;
using System.Collections.Generic;
using DotRecast.Core.Numerics;
using Framework;
using GameEntry;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GameMain
{
    /// <summary>
    /// 客户端导航数据服务：从 Addressables 加载
    /// Assets/AssetBundles/MapData/&lt;地图名&gt;/navmesh.bytes，提供本地寻路查询。
    ///
    /// 只保留客户端寻路基础能力：二进制导航数据 + NavMeshLink；不处理关卡权限。
    /// 当前联机流程不依赖它，供后续本地预测/调试等场景按需使用。
    /// </summary>
    public sealed class ClientNavMeshService
    {
        private AsyncOperationHandle<TextAsset> _navMeshHandle;
        private bool _hasNavMeshHandle;

        public NavMeshWorld World { get; private set; }

        public bool IsReady => World != null;

        public Vector3 SpawnPoint
        {
            get
            {
                if (World == null)
                    return Vector3.zero;

                var spawn = World.SpawnPoint;
                return new Vector3(spawn.X, spawn.Y, spawn.Z);
            }
        }

        /// <summary>按地图名加载客户端导航数据；找不到或解析失败返回 null。</summary>
        public static ClientNavMeshService Create(string mapName)
        {
            if (string.IsNullOrEmpty(mapName))
                return null;

            string address = $"Assets/AssetBundles/MapData/{mapName}/navmesh.bytes";
            var handle = FW.ResMgr.LoadAsset<TextAsset>(address);
            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                Debug.LogError("[Recast] 找不到客户端导航数据: " + address);
                FW.ResMgr.Release(handle);
                return null;
            }

            try
            {
                var service = new ClientNavMeshService
                {
                    World = NavMeshWorld.Load(handle.Result.bytes),
                    _navMeshHandle = handle,
                    _hasNavMeshHandle = true,
                };
                return service;
            }
            catch (Exception ex)
            {
                FW.ResMgr.Release(handle);
                Debug.LogError("[Recast] 客户端导航数据加载失败: " + ex.Message);
                return null;
            }
        }

        /// <summary>本地寻路查询；失败时 error 为原因。</summary>
        public bool FindPath(Vector3 start, Vector3 end, out List<Vector3> corners, out string error)
        {
            corners = new List<Vector3>();
            error = string.Empty;

            if (World == null)
            {
                error = "客户端导航数据未加载";
                return false;
            }

            if (!World.FindPath(ToRc(start), ToRc(end), out var rcCorners, out error))
                return false;

            for (int i = 0; i < rcCorners.Count; i++)
                corners.Add(new Vector3(rcCorners[i].X, rcCorners[i].Y, rcCorners[i].Z));

            return true;
        }

        public void Dispose()
        {
            if (_hasNavMeshHandle && FW.ResMgr != null)
                FW.ResMgr.Release(_navMeshHandle);

            _hasNavMeshHandle = false;
            _navMeshHandle = default;
            World = null;
        }

        private static RcVec3f ToRc(Vector3 value) => new RcVec3f(value.x, value.y, value.z);
    }
}
