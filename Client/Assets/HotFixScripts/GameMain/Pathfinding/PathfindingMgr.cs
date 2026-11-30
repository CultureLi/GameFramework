using Framework;
using GameEntry;
using Google.Protobuf.WellKnownTypes;
using UnityEngine;

namespace GameMain
{
    /// <summary>
    /// 正式寻路管理器（Main 场景，联网模式）。
    ///
    /// 负责：创建本地玩家、接收 PathFindAck / MoveSync 并交给 LocalPlayerController、
    /// 移动速度请求与同步。关卡门相关逻辑已拆分到 <see cref="GateMgr"/>。
    /// </summary>
    public sealed class PathfindingMgr : GameMgrBase<PathfindingMgr>
    {
        private bool _initialized;
        private LocalPlayerController _player;

        /// <summary>客户端导航数据（二进制 + NavMeshLink）。联机寻路用不到，按需加载。</summary>
        public ClientNavMeshService ClientNavMesh { get; private set; }

        public override void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            FW.NetMgr.RegisterMsg<PathFindAck>(OnPathFindAck);
            FW.NetMgr.RegisterMsg<MoveSync>(OnMoveSync);
            FW.NetMgr.RegisterMsg<SetMoveSpeedSync>(OnMoveSpeedSync);

            CreateLocalPlayer();

            Debug.Log("[Pathfinding] 初始化完成");
        }

        public override void Dispose()
        {
            if (!_initialized)
                return;

            _initialized = false;

            FW.NetMgr.UnregisterMsg<PathFindAck>(OnPathFindAck);
            FW.NetMgr.UnregisterMsg<MoveSync>(OnMoveSync);
            FW.NetMgr.UnregisterMsg<SetMoveSpeedSync>(OnMoveSpeedSync);

            if (_player != null)
                Object.Destroy(_player.gameObject);
            _player = null;

            ClientNavMesh?.Dispose();
            ClientNavMesh = null;
        }

        /// <summary>
        /// 按需加载客户端导航基础数据（Assets/AssetBundles/MapData/&lt;地图名&gt;/navmesh.bytes）。
        /// 只提供本地寻路查询，不带关卡权限；联机流程不会自动调用。
        /// </summary>
        public ClientNavMeshService LoadClientNavMesh(string mapName)
        {
            ClientNavMesh?.Dispose();
            ClientNavMesh = ClientNavMeshService.Create(mapName);
            return ClientNavMesh;
        }

        /// <summary>请求设置本地玩家移动速度（服务端确认后广播回来）。</summary>
        public void RequestMoveSpeed(float speed)
        {
            speed = Mathf.Clamp(speed, 1f, 20f);

            if (!FW.NetMgr.IsConnected())
            {
                Debug.LogWarning("[Speed] 网络未连接，无法请求移动速度");
                return;
            }

            FW.NetMgr.SendMsg(new SetMoveSpeedReq { Speed = speed });
        }

        private void CreateLocalPlayer()
        {
            Vector3 spawn = LoginSession.SpawnPosition;
            ulong playerId = LoginSession.PlayerId;

            var playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "LocalPlayer";

            _player = playerObject.AddComponent<LocalPlayerController>();
            _player.Initialize(playerId, spawn);

            Debug.Log($"[Pathfinding] 创建本地玩家 playerId={playerId} spawn={spawn}");
        }

        private void OnPathFindAck(PathFindAck ack)
        {
            _player?.OnPathFindAck(ack);
        }

        private void OnMoveSync(MoveSync sync)
        {
            if (sync.PlayerId == LoginSession.PlayerId)
                _player?.OnMoveSync(sync);
        }

        private void OnMoveSpeedSync(SetMoveSpeedSync sync)
        {
            if (sync.Code != 0)
            {
                Debug.LogWarning($"[Speed] 移动速度同步失败 code={sync.Code}");
                return;
            }

            if (sync.PlayerId != LoginSession.PlayerId)
                return;

            _player?.SetMoveSpeed(sync.Speed);
            Debug.Log($"[Speed] 服务端确认移动速度 = {sync.Speed:0.##}");
        }
    }
}
