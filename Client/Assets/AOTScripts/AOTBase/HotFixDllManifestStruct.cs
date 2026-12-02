using System;
using System.Collections.Generic;

namespace AOTBase
{
    [System.Serializable]
    public class DllInfo
    {
        public string name;
        // SHA-256 全量 hex（小写，64 位）。构建期在 BuildTools.Hybridclr.cs 用
        // AOTBase.HashUtility.ComputeSha256Hex 生成，运行时同样用这个工具类校验。
        // 注意：这不再是 Unity 的 HashingMethods.Calculate() 的 Hash128 —— 换算法后
        // 新旧 manifest 不能混用，必须同一批重新构建发布。
        public string hash;
        // DLL 文件字节数，下载/加载前先比对大小，比哈希更便宜的第一层校验。
        public long size;
        public List<string> dependencies;
    }
    [System.Serializable]
    public class HotFixDllManifest
    {
        public List<DllInfo> item = new List<DllInfo>();
    }

    [System.Serializable]
    public class MetaDataInfo
    {
        public List<string> item = new List<string>();
    }

}
