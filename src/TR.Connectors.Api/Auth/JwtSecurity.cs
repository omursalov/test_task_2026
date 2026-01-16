using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TR.Connectors.Api.Auth
{
    public static class JwtSecurity
    {
        public static string CreateToken(IConfiguration configuration, string login)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, login)
            };

            var jwt = new JwtSecurityToken(
                issuer: configuration["Authentication:Issuer"],
                audience: configuration["Authentication:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(2)),
                signingCredentials: new SigningCredentials(SymmetricSecurity.GetKey(configuration), SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}