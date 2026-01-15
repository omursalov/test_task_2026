using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace TR.Connectors.Api.Auth
{
    public static class ServiceCollectionExtension
    {
        public static void AddBearerAuthentication(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var x = configuration["Authentication:Issuer"];
            serviceCollection.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Authentication:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = configuration["Authentication:Audience"],
                        ValidateLifetime = true,
                        IssuerSigningKey = SymmetricSecurity.GetKey(configuration),
                        ValidateIssuerSigningKey = true,
                    };
                });
        }
    }
}