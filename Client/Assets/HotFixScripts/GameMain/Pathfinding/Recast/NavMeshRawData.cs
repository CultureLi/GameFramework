using System;
using System.Collections.Generic;

namespace GameMain
{
    /// <summary>
    /// Unity NavMeshExporter 导出的 .rnav 数据（与服务器 GameServer/Pathfinding/NavMeshRawData.cs 一致）。
    /// 客户端只关心静态导航网格和 NavMeshLink，不处理关卡门数据。
    /// </summary>
    public sealed class NavMeshRawData
    {
        public float AgentHeight;
        public float AgentRadius;
        public float AgentMaxClimb;
        public float CellSize;
        public float CellHeight;

        public float[] Vertices = Array.Empty<float>();
        public int[] Indices = Array.Empty<int>();
        public byte[] Areas = Array.Empty<byte>();
        public List<NavMeshLinkData> Links = new List<NavMeshLinkData>();

        public int VertexCount => Vertices.Length / 3;
        public int TriangleCount => Indices.Length / 3;
    }

    /// <summary>
    /// .rnav 里的 NavMeshLink（Unity NavMeshLink 导出）。
    /// </summary>
    public sealed class NavMeshLinkData
    {
        public float[] StartPos = new float[3];
        public float[] EndPos = new float[3];
        public float Radius;
        public bool Bidirectional;
        public byte Area;
    }
}
