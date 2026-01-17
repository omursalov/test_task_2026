using System.Security.Cryptography;
using System.Text;

namespace TR.Connectors.Api.Helpers
{
    public static class PassHelper
    {
        public static string GetHash(string pass)
        {
            using (var mySHA256 = SHA256.Create())
            {
                var bytes = mySHA256.ComputeHash(Encoding.UTF8.GetBytes(pass));
                var hashPassword = Encoding.UTF8.GetString(bytes);
                return hashPassword;
            }
        }
    }
}
