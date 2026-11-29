using System.Security.Cryptography;
using System.Text;

namespace RealProject.Utility
{
    public class Security
    {
        public static string QuickHash(string input)
        {
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var inputHash = SHA256.HashData(inputBytes);
            return Convert.ToHexString(inputHash);
        }

        public static string RandomString(int length = 10)
        {
            var random = new Random();
            var inputBytes = Encoding.UTF8.GetBytes(random.Next().ToString());
            var inputHash = SHA256.HashData(inputBytes);
            return Convert.ToHexString(inputHash).Substring(0, length);
        }
    }
}
