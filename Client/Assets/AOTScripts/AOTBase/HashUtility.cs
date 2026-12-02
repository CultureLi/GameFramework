using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AOTBase
{
    /// <summary>
    /// 运行时可复现的 SHA-256 工具类。放在 AOTBase 是因为 Launcher（AOT）、
    /// Framework、GameEntry（均为热更程序集）三边都引用了 AOTBase，
    /// 构建期（Editor）和运行时需要用同一套哈希算法/格式才能互相校验。
    /// 统一输出小写 hex，避免大小写不一致导致校验永远失败。
    /// </summary>
    public static class HashUtility
    {
        /// <summary>
        /// 计算字节数组的 SHA-256，返回小写 hex 字符串。
        /// </summary>
        /// <param name="truncateToBytes">
        /// -1 表示返回完整 32 字节（64 位 hex，DLL 校验用）；
        /// 传正数（比如 4）表示只取哈希的前 N 字节（Luban 生成的 configHash.hash
        /// 就是 SHA-256 截断前 4 字节，8 位 hex，运行时按同样方式截断才能对上）。
        /// </param>
        public static string ComputeSha256Hex(byte[] data, int truncateToBytes = -1)
        {
            using (var sha = SHA256.Create())
            {
                var hashBytes = sha.ComputeHash(data);
                return ToHex(hashBytes, truncateToBytes);
            }
        }

        /// <summary>
        /// 计算流的 SHA-256，返回小写 hex 字符串。用于校验已经落盘的文件，
        /// 不需要先把整个文件读进第二份内存缓冲。
        /// </summary>
        public static string ComputeSha256Hex(Stream stream, int truncateToBytes = -1)
        {
            using (var sha = SHA256.Create())
            {
                var hashBytes = sha.ComputeHash(stream);
                return ToHex(hashBytes, truncateToBytes);
            }
        }

        private static string ToHex(byte[] hashBytes, int truncateToBytes)
        {
            var length = truncateToBytes >= 0 && truncateToBytes < hashBytes.Length
                ? truncateToBytes
                : hashBytes.Length;

            var sb = new StringBuilder(length * 2);
            for (int i = 0; i < length; i++)
            {
                sb.Append(hashBytes[i].ToString("x2"));
            }
            return sb.ToString();
        }

        /// <summary>
        /// 校验磁盘上的文件：大小（可选）+ 哈希（可选）都通过才算合法。
        /// expectedSize &lt; 0 时跳过大小校验；expectedHashHex 为 null/空 时跳过哈希校验。
        /// 文件不存在直接返回 false。
        /// </summary>
        public static bool VerifyFile(string path, long expectedSize, string expectedHashHex, int truncateToBytes = -1)
        {
            if (!File.Exists(path))
            {
                return false;
            }

            if (expectedSize >= 0)
            {
                var actualSize = new FileInfo(path).Length;
                if (actualSize != expectedSize)
                {
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(expectedHashHex))
            {
                string actualHashHex;
                using (var stream = File.OpenRead(path))
                {
                    actualHashHex = ComputeSha256Hex(stream, truncateToBytes);
                }

                if (!string.Equals(actualHashHex, expectedHashHex, System.StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
