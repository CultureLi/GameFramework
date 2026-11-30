using Framework;
using Google.Protobuf.WellKnownTypes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameMain.UI
{
    internal class GatePopupData : ViewData
    {
        public GateInfoAck Info;
    }

    /// <summary>
    /// 关卡信息/申请/审批弹窗（正式 UGUI 界面）。
    ///
    /// 归属人：显示待审批申请和可通行玩家列表，逐条同意/移除。
    /// 普通玩家：显示自己的通行状态，按状态显示认领 / 申请通行。
    ///
    /// 弹窗只订阅 <see cref="GateMgr"/> 的静态 Action 获取服务端结果，
    /// 按钮操作通过 GateMgr 的请求接口发出；任何 Mgr 都不直接调用本界面。
    /// </summary>
    internal class UIGatePopupInfo : ViewBase
    {
        public static UIGatePopupInfo Current { get; private set; }
        public static bool IsOpen => Current != null;

        [Header("文本")]
        public TextMeshProUGUI textTitle;
        public TextMeshProUGUI textInfo;
        public TextMeshProUGUI textMessage;

        [Header("列表")]
        public GameObject pendingSection;
        public RectTransform pendingRoot;
        public GameObject allowedSection;
        public RectTransform allowedRoot;
        public GameObject rowTemplate;

        [Header("按钮")]
        public Button btnClaim;
        public Button btnApply;
        public Button btnClose;

        private GateInfoAck _info;
        private bool _subscribed;

        public override void OnShow(bool isInitShow, ViewData data)
        {
            base.OnShow(isInitShow, data);

            Current = this;

            if (textTitle != null)
                textTitle.text = "关卡信息";

            if (btnClaim != null)
                btnClaim.AddSafeListener(OnClaimClick);
            if (btnApply != null)
                btnApply.AddSafeListener(OnApplyClick);
            if (btnClose != null)
                btnClose.AddSafeListener(Close);

            Subscribe();

            var popupData = data as GatePopupData;
            if (popupData?.Info != null)
                Refresh(popupData.Info);
        }

        public override void OnHide()
        {
            Unsubscribe();
            base.OnHide();
        }

        public override void OnClose()
        {
            Unsubscribe();

            if (Current == this)
                Current = null;

            base.OnClose();
        }

        // ---------------------------------------------------------------- 订阅 GateMgr

        private void Subscribe()
        {
            if (_subscribed)
                return;

            GateMgr.GateApplyReceived += OnGateApplyReceived;
            GateMgr.GateApproveReceived += OnGateApproveReceived;
            GateMgr.GateRemoveAccessReceived += OnGateRemoveAccessReceived;
            GateMgr.GateClaimReceived += OnGateClaimReceived;
            GateMgr.GateAccessReceived += OnGateAccessReceived;
            _subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_subscribed)
                return;

            GateMgr.GateApplyReceived -= OnGateApplyReceived;
            GateMgr.GateApproveReceived -= OnGateApproveReceived;
            GateMgr.GateRemoveAccessReceived -= OnGateRemoveAccessReceived;
            GateMgr.GateClaimReceived -= OnGateClaimReceived;
            GateMgr.GateAccessReceived -= OnGateAccessReceived;
            _subscribed = false;
        }

        private void OnGateApplyReceived(GateApplyAck ack)
        {
            if (_info == null || ack.InstanceId != _info.InstanceId)
                return;

            if (ack.Code != GateResultCode.Success)
            {
                SetMessage(string.IsNullOrEmpty(ack.Message) ? "申请通行失败" : ack.Message);
                return;
            }

            ApplyStatus(ack.Status, ack.Message);
        }

        private void OnGateApproveReceived(GateApproveAck ack)
        {
            if (_info == null || ack.InstanceId != _info.InstanceId)
                return;

            SetMessage(ack.Code == GateResultCode.Success
                ? ack.Message
                : (string.IsNullOrEmpty(ack.Message) ? "审批失败" : ack.Message));
        }

        private void OnGateRemoveAccessReceived(GateRemoveAccessAck ack)
        {
            if (_info == null || ack.InstanceId != _info.InstanceId)
                return;

            SetMessage(ack.Code == GateResultCode.Success
                ? ack.Message
                : (string.IsNullOrEmpty(ack.Message) ? "移除通行权失败" : ack.Message));
        }

        private void OnGateClaimReceived(GateClaimAck ack)
        {
            if (_info == null || ack.InstanceId != _info.InstanceId)
                return;

            SetMessage(ack.Code == GateResultCode.Success
                ? ack.Message
                : (string.IsNullOrEmpty(ack.Message) ? "认领关卡失败" : ack.Message));
        }

        private void OnGateAccessReceived(GateAccessSync sync)
        {
            if (_info == null || sync.InstanceId != _info.InstanceId)
                return;

            ApplySync(sync);
        }

        // ---------------------------------------------------------------- 数据刷新

        public void Refresh(GateInfoAck info)
        {
            _info = info;
            RefreshView();
        }

        public void ApplyStatus(GateStatus status, string message)
        {
            if (_info == null)
                return;

            _info.MyStatus = status;
            if (!string.IsNullOrEmpty(message))
                _info.Message = message;

            RefreshView();
        }

        public void ApplySync(GateAccessSync sync)
        {
            if (_info == null || _info.InstanceId != sync.InstanceId)
                return;

            _info.OwnerPlayerId = sync.OwnerPlayerId;
            _info.IsOwner = sync.MyStatus == GateStatus.Owner;
            _info.MyStatus = sync.MyStatus;

            _info.AllowedPlayers.Clear();
            _info.PendingRequests.Clear();
            foreach (var player in sync.AllowedPlayers)
                _info.AllowedPlayers.Add(player);
            foreach (var player in sync.PendingRequests)
                _info.PendingRequests.Add(player);

            if (!string.IsNullOrEmpty(sync.Message))
                _info.Message = sync.Message;

            RefreshView();
        }

        public void SetMessage(string message)
        {
            if (_info != null)
                _info.Message = message;

            if (textMessage != null)
                textMessage.text = message ?? string.Empty;
        }

        private void RefreshView()
        {
            if (_info == null)
                return;

            if (textInfo != null)
            {
                string ownerName = _info.OwnerPlayerId == 0
                    ? "无"
                    : _info.OwnerPlayerId.ToString();
                textInfo.text = $"关卡: {_info.InstanceId}\n" +
                                $"归属人: {ownerName}\n" +
                                $"我的状态: {DescribeStatus(_info.MyStatus)}";
            }

            if (textMessage != null)
                textMessage.text = _info.Message ?? string.Empty;

            bool isOwner = _info.IsOwner || _info.MyStatus == GateStatus.Owner;
            if (pendingSection != null)
                pendingSection.SetActive(isOwner);
            if (allowedSection != null)
                allowedSection.SetActive(isOwner);

            if (isOwner)
            {
                BuildRows(pendingRoot, _info.PendingRequests, "同意", OnApproveClick);
                BuildRows(allowedRoot, _info.AllowedPlayers, "移除", OnRemoveClick);
            }

            if (btnClaim != null)
                btnClaim.gameObject.SetActive(_info.MyStatus == GateStatus.Unowned);

            if (btnApply != null)
                btnApply.gameObject.SetActive(_info.MyStatus == GateStatus.None ||
                                              _info.MyStatus == GateStatus.Rejected);
        }

        private void BuildRows(RectTransform root, System.Collections.Generic.IReadOnlyList<GatePlayerInfo> players,
            string actionText, System.Action<ulong> onAction)
        {
            if (root == null || rowTemplate == null)
                return;

            for (int i = root.childCount - 1; i >= 0; i--)
                Destroy(root.GetChild(i).gameObject);

            if (players == null)
                return;

            for (int i = 0; i < players.Count; i++)
            {
                ulong playerId = players[i].PlayerId;
                var row = Instantiate(rowTemplate, root);
                row.SetActive(true);

                var label = row.transform.Find("Text")?.GetComponent<TMP_Text>();
                if (label != null)
                    label.text = "玩家 " + playerId;

                var button = row.transform.Find("Action")?.GetComponent<Button>();
                if (button != null)
                {
                    var buttonText = button.GetComponentInChildren<TMP_Text>();
                    if (buttonText != null)
                        buttonText.text = actionText;

                    button.AddSafeListener(() => onAction(playerId));
                }
            }
        }

        private static string DescribeStatus(GateStatus status)
        {
            switch (status)
            {
                case GateStatus.Owner:
                    return "归属人";
                case GateStatus.Approved:
                    return "已获得通行权";
                case GateStatus.Pending:
                    return "已申请，等待归属人处理";
                case GateStatus.Rejected:
                    return "申请/通行权已被拒绝或移除";
                case GateStatus.Unowned:
                    return "关卡暂无归属，当前禁止所有人通行";
                default:
                    return "尚未获得通行权";
            }
        }

        // ---------------------------------------------------------------- 按钮

        private void OnClaimClick()
        {
            if (_info != null)
                GateMgr.I?.ClaimGate(_info.InstanceId);
        }

        private void OnApplyClick()
        {
            if (_info != null)
                GateMgr.I?.ApplyGate(_info.InstanceId);
        }

        private void OnApproveClick(ulong playerId)
        {
            if (_info != null)
                GateMgr.I?.ApproveGate(_info.InstanceId, playerId);
        }

        private void OnRemoveClick(ulong playerId)
        {
            if (_info != null)
                GateMgr.I?.RemoveGateAccess(_info.InstanceId, playerId);
        }
    }
}
