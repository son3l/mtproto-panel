using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using mtproto_panel_domain.Context;
using System.Text;

namespace mtproto_panel_backend.Services
{
    public class ConfigService
    {
        private readonly IServiceScopeFactory _factory;
        private readonly string _configPath;
        private readonly string _tlsDomain;
        private static readonly SemaphoreSlim _lock = new(1, 1);

        public ConfigService(IServiceScopeFactory factory, IConfiguration configuration)
        {
            _factory = factory;
            _tlsDomain = configuration["TlsDomain"] ?? "ya.ru";
            _configPath = configuration["ConfigPath"] ?? "./telemt.toml";
        }

        public async Task GenerateConfigAsync()
        {
            using var db = _factory.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();
            var users = await db.Users
                .Where(x => x.IsActive && (x.ExpireAt == null || x.ExpireAt > DateTime.UtcNow))
                .ToListAsync();

            var sb = new StringBuilder();
            // todo show links
            AppendServerConfig(sb, _tlsDomain);
            sb.AppendLine("[access.users]");
            foreach (var user in users)
            {
                sb.AppendLine($"{user.Name} = \"{user.Secret}\"");
            }
            sb.AppendLine();
            sb.AppendLine("[access.user_max_unique_ips]");
            foreach (var user in users)
            {
                sb.AppendLine($"{user.Name} = {user.MaxIps}");
            }
            await _lock.WaitAsync();
            try
            {
                await File.WriteAllTextAsync(_configPath, sb.ToString());
            }
            finally 
            {                 
                _lock.Release();
            }
        }
        private static void AppendServerConfig(StringBuilder sb, string tlsDomain)
        {
            sb.AppendLine("# telemt.toml");
            //
            sb.AppendLine("[general]");
            sb.AppendLine("prefer_ipv6 = false");
            sb.AppendLine("fast_mode = true");
            sb.AppendLine("use_middle_proxy = false");
            //
            sb.AppendLine("[general.modes]");
            sb.AppendLine("classic = false");
            sb.AppendLine("secure = false");
            sb.AppendLine("tls = true");
            // 
            sb.AppendLine("[server]");
            sb.AppendLine("port = 443");
            sb.AppendLine("listen_addr_ipv4 = \"0.0.0.0\"");
            sb.AppendLine("listen_addr_ipv6 = \"::\"");
            //
            sb.AppendLine("[censorship]");
            sb.AppendLine($"tls_domain = \"{tlsDomain}\"");
            sb.AppendLine("mask = true");
            sb.AppendLine("fake_cert_len = 2048");
            //
            sb.AppendLine("[[upstreams]]");
            sb.AppendLine("type = \"direct\"");
            sb.AppendLine("enabled = true");
            sb.AppendLine("weight = 10");
        }
    }
}
