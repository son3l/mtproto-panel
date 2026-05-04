using mtproto_panel_backend.Services;
using mtproto_panel_domain.Services;

namespace mtproto_panel_backend.Extensions
{
    public static class WebAppBuilderExtensions
    {
        public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<UserService>();
            builder.Services.AddSingleton<ConfigService>();
            return builder;
        }
    }
}
