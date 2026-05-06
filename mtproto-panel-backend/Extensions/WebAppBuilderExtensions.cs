using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using mtproto_panel_backend.Services;
using mtproto_panel_domain.Context;
using mtproto_panel_domain.Services;
using System.Text;

namespace mtproto_panel_backend.Extensions
{
    public static class WebAppBuilderExtensions
    {
        public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<JwtService>();
            builder.Services.AddSingleton<ConfigService>();
            builder.Services.AddSingleton<TelemtApiService>();
            //
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<AuthService>();
            //
            builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));
            return builder;
        }
        public static WebApplicationBuilder AddAuth(this WebApplicationBuilder builder)
        {
            string key = builder.Configuration["JwtSettings:Key"] ?? "secretsecret";
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                    };
                });
            builder.Services.AddAuthorization();
            return builder;
        }
    }
}
