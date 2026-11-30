using System;
using System.Collections.Generic;
using System.IO;
using DotRecast.Core.Numerics;
using DotRecast.Detour;
using UnityEngine;

namespace GameMain
{
    /// <summary>
    /// 客户端导航网格运行时封装：加载二进制 .rnav、构建 Detour 导航网格并执行寻路查询。
    /// 保留客户端寻路基础能力（含 NavMeshLink），不处理关卡通行逻辑。
    /// </summary>
    public sealed class NavMeshWorld
    {
        private static readonly RcVec3f QueryExtents = new RcVec3f(2f, 4f, 2f);
        private const int MaxPath = 256;
        private const int MaxStraightPath = 256;
        private const int WalkableFlag = 1;

        private readonly DtNavMesh _navMesh;
        private readonly DtNavMeshQuery _query;
        private readonly DtQueryDefaultFilter _filter;
        private readonly object _queryLock = new object();

        private NavMeshWorld(DtNavMesh navMesh, RcVec3f fallbackSpawnPoint, NavMeshBuildStats stats)
        {
            _navMesh = navMesh;
            _query = new DtNavMeshQuery(navMesh);
            _filter = new DtQueryDefaultFilter();
            _filter.SetIncludeFlags(WalkableFlag);
            SpawnPoint = fallbackSpawnPoint;
            Stats = stats;
        }

        public RcVec3f SpawnPoint { get; private set; }

        public NavMeshBuildStats Stats { get; }

        public static NavMeshWorld Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"导航数据文件不存在: {path}", path);

            return Load(NavMeshFileReader.Load(path), path);
        }

        public static NavMeshWorld Load(byte[] bytes)
        {
            return Load(NavMeshFileReader.Load(bytes), "memory");
        }

        private static NavMeshWorld Load(NavMeshRawData raw, string source)
        {
            var result = NavMeshBuilder.Build(raw);
            var world = new NavMeshWorld(result.NavMesh, result.SpawnPoint, result.Stats);
            world.ComputeSpawnPointNear(new RcVec3f(0f, 0f, 0f));

            Debug.Log($"[Recast] 加载完成 {source}");
            Debug.Log($"[Recast] 顶点={raw.VertexCount} 三角形={raw.TriangleCount} Link={raw.Links.Count} " +
                      $"poly={result.Stats.PolyCount} 边界边={result.Stats.BoundaryEdgeCount} " +
                      $"内部边={result.Stats.InternalEdgeCount} 非流形边={result.Stats.NonManifoldEdgeCount}");
            Debug.Log($"[Recast] 出生点 ({world.SpawnPoint.X:F3}, {world.SpawnPoint.Y:F3}, {world.SpawnPoint.Z:F3})");

            return world;
        }

        /// <summary>
        /// 求从 start 到 end 的路径。成功返回 true，corners 至少包含起点和终点。
        /// </summary>
        public bool FindPath(RcVec3f start, RcVec3f end, out List<RcVec3f> corners, out string error)
        {
            corners = new List<RcVec3f>();
            error = string.Empty;

            lock (_queryLock)
            {
                var startStatus = _query.FindNearestPoly(
                    start, QueryExtents, _filter, out var startRef, out var startNearest, out _);
                if (startStatus.Failed() || startRef == 0)
                {
                    error = "起点不在导航网格上";
                    return false;
                }

                var endStatus = _query.FindNearestPoly(
                    end, QueryExtents, _filter, out var endRef, out var endNearest, out _);
                if (endStatus.Failed() || endRef == 0)
                {
                    error = "目标点不在导航网格上";
                    return false;
                }

                var path = new long[MaxPath];
                var pathStatus = _query.FindPath(
                    startRef, endRef, startNearest, endNearest, _filter, path, out var pathCount, path.Length);
                if (pathStatus.Failed() || pathCount == 0)
                {
                    error = $"寻路失败: {pathStatus.Value}";
                    return false;
                }

                if (pathStatus.IsPartial())
                {
                    error = "目标不可达";
                    return false;
                }

                var straightPath = new DtStraightPath[MaxStraightPath];
                var straightStatus = _query.FindStraightPath(
                    startNearest, endNearest, path.AsSpan(0, pathCount), pathCount,
                    straightPath, out var straightCount, straightPath.Length, 0);
                if (straightStatus.Failed() || straightCount == 0)
                {
                    error = $"直线路径生成失败: {straightStatus.Value}";
                    return false;
                }

                for (var i = 0; i < straightCount; i++)
                    corners.Add(straightPath[i].pos);

                return true;
            }
        }

        private void ComputeSpawnPointNear(RcVec3f target)
        {
            lock (_queryLock)
            {
                float[] radii = { 10f, 50f, 200f, 1000f, 5000f };
                foreach (float radius in radii)
                {
                    var extents = new RcVec3f(radius, 1000f, radius);
                    var status = _query.FindNearestPoly(
                        target, extents, _filter, out var polyRef, out var nearest, out var isOverPoly);

                    if (status.Failed() || polyRef == 0)
                        continue;

                    SpawnPoint = nearest;
                    Debug.Log($"[Recast] 出生点从 ({target.X:F1}, {target.Y:F1}, {target.Z:F1}) 吸附到" +
                              $" ({nearest.X:F3}, {nearest.Y:F3}, {nearest.Z:F3})，搜索半径 {radius:F0}m，" +
                              $"overPoly={isOverPoly}");
                    return;
                }
            }

            Debug.LogWarning($"[Recast] 未能从 ({target.X:F1}, {target.Y:F1}, {target.Z:F1}) 找到可寻路点，" +
                             $"使用第一个三角形质心作为出生点");
        }
    }
}
