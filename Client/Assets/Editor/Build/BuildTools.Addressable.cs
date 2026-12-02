using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor;
using UnityEngine.AddressableAssets;
using UnityEngine;
using System.IO;

namespace Assets.Editor.Build
{
    public static partial class BuildTools
    {
		[MenuItem("BuildTools/Addressable/Clear Cache")]
		public static void ClearAddressablesCache()
		{
			bool success = Caching.ClearCache(); // 清空 Unity 的缓存系统（默认存储下载的 AssetBundles）
			var inter = Path.Combine(Application.persistentDataPath, "com.unity.addressables/intermediate");
			if (Directory.Exists(inter))
				Directory.Delete(inter, true);

			if (success)
				Debug.Log("Addressables 缓存清理成功！");
			else
				Debug.LogWarning("缓存清理失败，可能没有可清理的缓存。");
		}

        [MenuItem("BuildTools/Addressable/BuildAll")]
        public static void BuildAddressables()
		{
			Debug.Log("Addressables Build Start ...");
            var st = System.Diagnostics.Stopwatch.StartNew();
            AddressableAssetSettings.CleanPlayerContent();
			try
			{
				AddressableAssetSettings.BuildPlayerContent();
			}
			catch (Exception e)
			{
				Debug.LogError($"BuildPlayerContent {e}");
			}

			Debug.Log("Addressables Build Finished !!! ");

			AssetDatabase.Refresh();
            BuildTools.LogTime("BuildAddressables", st.ElapsedMilliseconds);
            CopyBundlesToServer();
			
		}

		[MenuItem("BuildTools/Addressable/CopyBundlesToServer")]
		public static void CopyBundlesToServer()
		{
			Debug.Log("Addressables CopyBundles Start ...");
			try
			{
                // 用 PlatformMappingService 而不是 buildParams.platformDir：
                // 单独点菜单时 buildParams 可能还是默认的 Android，跟当前激活平台对不上。
                var serverDir = GetServerPlatformDir();
                if (!Directory.Exists(serverDir))
                {
                    Directory.CreateDirectory(serverDir);
                }

                var bundleDir = Path.Combine(serverDir, "Bundles");
                if (Directory.Exists(bundleDir))
                {
                    Directory.Delete(bundleDir, true);
                }
                Directory.CreateDirectory(bundleDir);

				var files = Directory.GetFiles(Addressables.BuildPath, "*.bundle", SearchOption.AllDirectories);
				foreach (var file in files)
				{
					var name = Path.GetFileName(file);
					File.Copy(file, Path.Combine(bundleDir, name), true);
				}

                files = Directory.GetFiles(Addressables.BuildPath, "catalog.*");
                foreach (var file in files)
                {
                    var name = Path.GetFileName(file);
                    File.Copy(file, Path.Combine(serverDir, name), true);
                }

                //FileUtil.CopyFileOrDirectory(Addressables.BuildPath, remoteBuildPath);
                Debug.Log($"Addressables CopyBundles Completed：{files.Length} 个 catalog 文件，{Directory.GetFiles(bundleDir).Length} 个 bundle → {serverDir}");
			}
			catch (Exception e)
			{
				Debug.LogError($"CopyBundlesToServerData {e}");
			}
		}

	}
}
