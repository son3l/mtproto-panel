using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Users
{
    public class UserInfo
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = null!;

        [JsonPropertyName("user_ad_tag")]
        public string? UserAdTag { get; set; }

        [JsonPropertyName("max_tcp_conns")]
        public int? MaxTcpConns { get; set; }

        [JsonPropertyName("expiration_rfc3339")]
        public DateTime? Expiration { get; set; }

        [JsonPropertyName("data_quota_bytes")]
        public ulong? DataQuotaBytes { get; set; }

        [JsonPropertyName("max_unique_ips")]
        public int? MaxUniqueIps { get; set; }

        [JsonPropertyName("current_connections")]
        public ulong CurrentConnections { get; set; }

        [JsonPropertyName("active_unique_ips")]
        public int ActiveUniqueIps { get; set; }

        [JsonPropertyName("active_unique_ips_list")]
        public List<string> ActiveUniqueIpsList { get; set; } = [];

        [JsonPropertyName("recent_unique_ips")]
        public int RecentUniqueIps { get; set; }

        [JsonPropertyName("recent_unique_ips_list")]
        public List<string> RecentUniqueIpsList { get; set; } = [];

        [JsonPropertyName("total_octets")]
        public ulong TotalOctets { get; set; }

        [JsonPropertyName("links")]
        public UserLinks Links { get; set; } = new UserLinks();
    }
}
