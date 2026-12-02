using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameEntry
{
    /// <summary>
    /// Resources/appConfig.json 的结构：服务器地址、登录服务器列表等整包配置。
    /// </summary>
    [Serializable]
    public class AppConfig
    {
        public Dictionary<string, string> url;
        public List<Dictionary<string, string>> loginServer;
    }

    /// <summary>
    /// 版本信息，随整包发布在 Resources/version.txt（JSON）。
    /// appVersion：整包版本号，即 Application.version（构建时取自 PlayerSettings.bundleVersion），
    ///             如 "10.23" —— 10 是主版本号，23 是次版本号；
    /// resVersion：资源版本号 = appVersion + "." + MMddHHmmss，如 "10.23.1201103359"。
    /// </summary>
    [Serializable]
    public class VersionInfo
    {
        [JsonConverter(typeof(VersionStringConverter))]
        public Version appVersion;

        [JsonConverter(typeof(VersionStringConverter))]
        public Version resVersion;

        /// <summary>
        /// 用整包版本号 + 指定时间生成一份版本信息。
        /// 构建脚本和 Editor 直接 Play 的兜底逻辑共用这一份，避免两边算法漂移。
        /// </summary>
        public static VersionInfo Create(string appVersionText, DateTime time)
        {
            var appVersion = new Version(appVersionText);
            var resVersion = new Version(appVersion.Major, appVersion.Minor,
                int.Parse(time.ToString("MMddHHmmss")));

            return new VersionInfo
            {
                appVersion = appVersion,
                resVersion = resVersion,
            };
        }
    }

    /// <summary>
    /// System.Version 的 JSON 转换器：按 "Major.Minor[.Build[.Revision]]" 字符串读写，
    /// 这样 version.txt 是可直接阅读/手改的 JSON，同时代码里用 System.Version 做比较。
    /// 必须 public + public 无参构造：Newtonsoft 通过反射实例化转换器。
    /// </summary>
    public sealed class VersionStringConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Version);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            var text = reader.Value as string;
            return string.IsNullOrEmpty(text) ? null : new Version(text);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(value?.ToString());
        }
    }

    /// <summary>
    /// 整包信息入口：AppConfig（服务器地址等）+ VersionInfo（appVersion / resVersion）。
    /// 游戏启动时调用一次 Initialize()。
    /// </summary>
    public static class AppInfo
    {
        static AppConfig _config;

        private static readonly string kResUpdateUrlKey = "resUpdateUrl";

        /// <summary>整包配置（Resources/appConfig.json）。</summary>
        public static AppConfig Config => _config;

        /// <summary>整包版本信息（Resources/version.txt）。</summary>
        public static VersionInfo LocalVersion { get; private set; }

        public static void Initialize()
        {
            var configAsset = Resources.Load<TextAsset>("appConfig");
            if (configAsset != null)
            {
                _config = JsonConvert.DeserializeObject<AppConfig>(configAsset.text);
            }
            else
            {
                Debug.LogError("[AppInfo] Resources/appConfig.json 不存在");
            }

            var versionAsset = Resources.Load<TextAsset>("version");
            if (versionAsset != null)
            {
                LocalVersion = JsonConvert.DeserializeObject<VersionInfo>(versionAsset.text);
            }
            else
            {
                // Editor 直接 Play 时构建流程还没跑过、version.txt 可能不存在，
                // 用 Application.version 兜底，保证 LocalVersion 永远可用。
                try
                {
                    LocalVersion = VersionInfo.Create(Application.version, DateTime.Now);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            DumpAppInfo();
        }

        public static string GetUrl(string key)
        {
            if (_config == null)
                return string.Empty;

            return _config.url.TryGetValue(key, out var url) ? url : string.Empty;
        }

        /// <summary>
        /// 获取登录服务器地址，默认 127.0.0.1:19000。
        /// </summary>
        public static void GetLoginServer(out string host, out int port)
        {
            host = "127.0.0.1";
            port = 19000;

            if (_config?.loginServer == null || _config.loginServer.Count == 0)
                return;

            var server = _config.loginServer[0];
            if (server.TryGetValue("host", out var hostValue) && !string.IsNullOrEmpty(hostValue))
                host = hostValue;

            if (server.TryGetValue("port", out var portValue) && int.TryParse(portValue, out var portNumber))
                port = portNumber;
        }

        public static string GetResUpdateUrl()
        {
            return GetUrl(kResUpdateUrlKey);
        }

        static void DumpAppInfo()
        {
            if (_config != null)
            {
                foreach ((var key, var value) in _config.url)
                {
                    Debug.Log($"{key} {value}");
                }

                foreach (var item in _config.loginServer)
                {
                    foreach ((var key, var value) in item)
                    {
                        Debug.Log($"{key} {value}");
                    }
                }
            }

            if (LocalVersion != null)
            {
                Debug.Log($"[AppInfo] appVersion: {LocalVersion.appVersion}, resVersion: {LocalVersion.resVersion}");
            }
        }
    }
}
