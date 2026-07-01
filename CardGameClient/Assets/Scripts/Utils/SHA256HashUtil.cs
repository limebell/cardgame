using System.Security.Cryptography;
using System.Text;

namespace CardGame.Client.Utils
{
    public static class SHA256HashUtil
    {
        public static string ComputeHash(byte[] data)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(data);
            
            return ToHexString(hash);
        }

        public static string ToHexString(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);

            foreach (var b in bytes)
            {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }
    }
}