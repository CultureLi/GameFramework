using System;
using System.Collections.Generic;
using System.Linq;
using Framework;
using GameEntry;
using GameFramework.Level;
using Google.Protobuf.WellKnownTypes;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameMain
{
    /// <summary>
    /// 关卡门管理器：全局关卡门状态 + 地图建筑关卡通行权限。
    ///
    /// 只处理网络消息、维护关卡门对象和发送请求，不直接调用任何 UI。
    /// UI 需要数据时订阅下面的静态 Action，在 UI 自己的 OnShow 里注册、OnClose 里注销。
    /// </summary>
    public sealed class GateMgr : GameMgrBase<GateMgr>
    {
        private bool _initialized;
        private GameObject _gateRoot;
        private readonly Dictionary<int, LevelGate> _gates = new Dictionary<int, LevelGate>();

        // ---------------------------------------------------------------- UI 回调

        /// <summary>收到关卡信息查询结果。</summary>
        public static event Action<GateInfoAck> GateInfoReceived;
        /// <summary>收到申请通行结果。</summary>
        public static event Action<GateApplyAck> GateApplyReceived;
        /// <summary>收到审批结果。</summary>
        public static event Action<GateApproveAck> GateApproveReceived;
        /// <summary>收到移除通行权结果。</summary>
        public static event Action<GateRemoveAccessAck> GateRemoveAccessReceived;
        /// <summary>收到认领关卡结果。</summary>
        public static event Action<GateClaimAck> GateClaimReceived;
        /// <summary>收到关卡权限变化推送。</summary>
        public static event Action<GateAccessSync> GateAccessReceived;
        /// <summary>收到全局关卡门状态变化。</summary>
        public static event Action<GateStateSync> GateStateReceived;

        public override void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;

            FW.NetMgr.RegisterMsg<GateStateSync>(OnGateStateSync);
            FW.NetMgr.RegisterMsg<GateInfoAck>(OnGateInfoAck);
            FW.NetMgr.RegisterMsg<GateApplyAck>(OnGateApplyAck);
            FW.NetMgr.RegisterMsg<GateApproveAck>(OnGateApproveAck);
            FW.NetMgr.RegisterMsg<GateRemoveAccessAck>(OnGateRemoveAccessAck);
            FW.NetMgr.RegisterMsg<GateClaimAck>(OnGateClaimAck);
            FW.NetMgr.RegisterMsg<GateAccessSync>(OnGateAccessSync);

            LevelGate.GateStateRequested += OnGateStateRequested;

            // Main 场景加载完成后主动问服务端要一次所有关卡门状态
            FW.NetMgr.SendMsg(new GateStateQueryReq());

            Debug.Log("[Gate] 初始化完成");
        }

        public override void Dispose()
        {
            if (!_initialized)
                return;

            _initialized = false;

            FW.NetMgr.UnregisterMsg<GateStateSync>(OnGateStateSync);
            FW.NetMgr.UnregisterMsg<GateInfoAck>(OnGateInfoAck);
            FW.NetMgr.UnregisterMsg<GateApplyAck>(OnGateApplyAck);
            FW.NetMgr.UnregisterMsg<GateApproveAck>(OnGateApproveAck);
            FW.NetMgr.UnregisterMsg<GateRemoveAccessAck>(OnGateRemoveAccessAck);
            FW.NetMgr.UnregisterMsg<GateClaimAck>(OnGateClaimAck);
            FW.NetMgr.UnregisterMsg<GateAccessSync>(OnGateAccessSync);

            LevelGate.GateStateRequested -= OnGateStateRequested;

            if (_gateRoot != null)
                Object.Destroy(_gateRoot);
            _gateRoot = null;

            _gates.Clear();

            GateInfoReceived = null;
            GateApplyReceived = null;
            GateApproveReceived = null;
            GateRemoveAccessReceived = null;
            GateClaimReceived = null;
            GateAccessReceived = null;
            GateStateReceived = null;
        }

        // ---------------------------------------------------------------- 请求

        /// <summary>供 UI / 调试手动请求某个关卡开关（服务端确认后会广播回来）。</summary>
        public void RequestGateState(int gateId, bool open)
        {
            if (!FW.NetMgr.IsConnected())
            {
                Debug.LogWarning("[Gate] 网络未连接，无法请求关卡状态");
                return;
            }

            FW.NetMgr.SendMsg(new GateStateReq { GateId = gateId, Open = open });
        }

        /// <summary>请求切换某个关卡门（按服务端同步下来的当前状态取反）。</summary>
        public void RequestGateToggle(int gateId)
        {
            LevelGate gate = null;
            if (!_gates.TryGetValue(gateId, out gate) || gate == null)
            {
                gate = Object.FindObjectsOfType<LevelGate>(true)
                    .FirstOrDefault(g => g.gateID == gateId);
                if (gate == null)
                {
                    Debug.LogWarning($"[Gate] 找不到关卡 {gateId}，无法切换");
                    return;
                }
                _gates[gateId] = gate;
            }

            RequestGateState(gateId, !gate.IsOpen);
        }

        public void RequestGateInfo(string instanceId)
        {
            if (string.IsNullOrEmpty(instanceId))
                return;

            if (!FW.NetMgr.IsConnected())
            {
                Debug.LogWarning("[Gate] 网络未连接，无法请求关卡信息");
                return;
            }

            FW.NetMgr.SendMsg(new GateInfoReq { InstanceId = instanceId });
        }

        public void ApplyGate(string instanceId)
        {
            if (!FW.NetMgr.IsConnected())
                return;

            FW.NetMgr.SendMsg(new GateApplyReq { InstanceId = instanceId });
        }

        public void ApproveGate(string instanceId, ulong playerId)
        {
            if (!FW.NetMgr.IsConnected())
                return;

            FW.NetMgr.SendMsg(new GateApproveReq { InstanceId = instanceId, PlayerId = playerId });
        }

        public void RemoveGateAccess(string instanceId, ulong playerId)
        {
            if (!FW.NetMgr.IsConnected())
                return;

            FW.NetMgr.SendMsg(new GateRemoveAccessReq { InstanceId = instanceId, PlayerId = playerId });
        }

        public void ClaimGate(string instanceId)
        {
            if (!FW.NetMgr.IsConnected())
                return;

            FW.NetMgr.SendMsg(new GateClaimReq { InstanceId = instanceId });
        }

        // ---------------------------------------------------------------- 消息

        private void OnGateStateRequested(int gateId, bool open)
        {
            RequestGateState(gateId, open);
        }

        private void OnGateStateSync(GateStateSync sync)
        {
            if (sync.Code != GateResultCode.Success)
            {
                Debug.LogWarning($"[Gate] 关卡状态同步失败 gateId={sync.GateId} code={sync.Code}");
                GateStateReceived?.Invoke(sync);
                return;
            }

            var gate = GetOrCreateGate(sync);
            if (gate != null)
                gate.SetOpen(sync.Open);

            GateStateReceived?.Invoke(sync);
        }

        private void OnGateInfoAck(GateInfoAck ack)
        {
            if (ack.Code != GateResultCode.Success)
                Debug.LogWarning($"[Gate] 获取关卡信息失败 code={ack.Code} message={ack.Message}");

            GateInfoReceived?.Invoke(ack);
        }

        private void OnGateApplyAck(GateApplyAck ack)
        {
            if (ack.Code != GateResultCode.Success)
                Debug.LogWarning($"[Gate] 申请通行失败 code={ack.Code} message={ack.Message}");

            GateApplyReceived?.Invoke(ack);
        }

        private void OnGateApproveAck(GateApproveAck ack)
        {
            if (ack.Code != GateResultCode.Success)
                Debug.LogWarning($"[Gate] 审批失败 code={ack.Code} message={ack.Message}");

            GateApproveReceived?.Invoke(ack);
        }

        private void OnGateRemoveAccessAck(GateRemoveAccessAck ack)
        {
            if (ack.Code != GateResultCode.Success)
                Debug.LogWarning($"[Gate] 移除通行权失败 code={ack.Code} message={ack.Message}");

            GateRemoveAccessReceived?.Invoke(ack);
        }

        private void OnGateClaimAck(GateClaimAck ack)
        {
            if (ack.Code != GateResultCode.Success)
                Debug.LogWarning($"[Gate] 认领关卡失败 code={ack.Code} message={ack.Message}");

            GateClaimReceived?.Invoke(ack);
        }

        private void OnGateAccessSync(GateAccessSync sync)
        {
            GateAccessReceived?.Invoke(sync);
        }

        // ---------------------------------------------------------------- 动态关卡门

        private LevelGate GetOrCreateGate(GateStateSync sync)
        {
            if (_gates.TryGetValue(sync.GateId, out var existing))
                return existing;

            // Main 场景里可能已经手动摆了 LevelGate，优先复用
            var sceneGate = Object.FindObjectsOfType<LevelGate>(true)
                .FirstOrDefault(g => g.gateID == sync.GateId);
            if (sceneGate != null)
            {
                _gates[sync.GateId] = sceneGate;
                return sceneGate;
            }

            if (sync.Center == null || sync.Size == null)
            {
                Debug.LogWarning($"[Gate] 关卡 {sync.GateId} 缺少位置/尺寸，无法创建");
                return null;
            }

            if (_gateRoot == null)
            {
                _gateRoot = new GameObject("Gates_Dynamic");
                _gateRoot.AddComponent<MazeGateDebugToggle>();
            }

            var gateObject = new GameObject($"Gate_{sync.GateId}");
            gateObject.transform.SetParent(_gateRoot.transform, false);
            gateObject.transform.position = new Vector3(sync.Center.X, sync.Center.Y, sync.Center.Z);
            gateObject.transform.rotation = Quaternion.Euler(0f, sync.RotationY, 0f);

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Visual";
            visual.transform.SetParent(gateObject.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = new Vector3(sync.Size.X, sync.Size.Y, sync.Size.Z);
            Object.Destroy(visual.GetComponent<Collider>());
            var renderer = visual.GetComponent<MeshRenderer>();

            var gate = gateObject.AddComponent<LevelGate>();
            gate.gateID = sync.GateId;
            gate.gateRenderer = renderer;
            gate.SetOpen(sync.Open);

            _gates[sync.GateId] = gate;
            Debug.Log($"[Gate] 创建动态关卡门 {sync.GateId}");
            return gate;
        }
    }
}
