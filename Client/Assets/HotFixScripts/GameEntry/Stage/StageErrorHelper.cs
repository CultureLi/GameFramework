using System;

namespace GameEntry.Stage
{
    /// <summary>
    /// 热更各 Stage 共用的"重试/跳过"错误弹窗。
    ///
    /// 注意：FsmState.ChangeState&lt;TState&gt;() 是 protected，这个静态类（哪怕同
    /// namespace）拿不到 FsmState 实例去调它——protected 只对派生类开放。
    /// 所以这里不传 FsmState 引用，而是让调用方（也就是各个 Stage 自己，在派生类
    /// 内部可以合法调用 protected 方法）把 "() =&gt; ChangeState&lt;XXX&gt;()" 包成委托传进来。
    /// </summary>
    internal static class StageErrorHelper
    {
        public static void ShowRetrySkip(string message, Action onRetry, Action onSkip)
        {
            var uiData = new GameEntryMsgBoxData
            {
                title = "提示",
                content = message,
                btnOkText = "重试",
                btnCancelText = "跳过",
                callback = (ok) =>
                {
                    if (ok)
                        onRetry?.Invoke();
                    else
                        onSkip?.Invoke();
                }
            };

            FW.UIMgr.OpenPopup("GameEntry/UIGameEntryMsgBox", uiData);
        }
    }
}
