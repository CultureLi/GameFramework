using AOTBase;
using Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameEntry.Stage
{
    internal class EntranceEndStage : FsmState
    {
        protected override void OnEnter()
        {
            try
            {
                OverrideCatalogHash();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            if (GameEntryMgr.I.NeedRestart)
            {
                var uiData = new GameEntryMsgBoxData()
                {
                    content = $"Need Restart App",
                    callback = (result) =>
                    {
                        if (result)
                        {
                            AppHelper.RestartApp();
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
                FW.UIMgr.OpenPopup("GameEntry/UIGameEntryLogin");
            }
        }

        void OverrideCatalogHash()
        {
            // P0-2：bundle 没有全部下载成功就不能提交 catalog hash，否则下次启动
            // 会以为资源已经是最新，实际上缺东西。
            if (GameEntryMgr.I.IsCatalogHashChanged() && GameEntryMgr.I.BundleDownloadSucceeded)
                FileUtility.WriteAllTextAtomic(PathDefine.persistentCatalogHashPath, GameEntryMgr.I.RemoteCatalogHash);
        }
    }
}
