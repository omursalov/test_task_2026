using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace TR.Connectors.Api.Auth
{
    public static class SymmetricSecurity
    {
        public static SymmetricSecurityKey GetKey(IConfiguration configuration) =>
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Authentication:Key"]));
    }
}