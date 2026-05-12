using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.Upsteams
{
    public class UpstreamSummaryData
    {
        [JsonPropertyName("configured_total")]
        public ulong ConfiguredTotal { get; set; }

        [JsonPropertyName("healthy_total")]
        public ulong HealthyTotal { get; set; }

        [JsonPropertyName("unhealthy_total")]
        public ulong UnhealthyTotal { get; set; }

        [JsonPropertyName("direct_total")]
        public ulong DirectTotal { get; set; }

        [JsonPropertyName("socks4_total")]
        public ulong Socks4Total { get; set; }

        [JsonPropertyName("socks5_total")]
        public ulong Socks5Total { get; set; }

        [JsonPropertyName("shadowsocks_total")]
        public ulong ShadowsocksTotal { get; set; }
    }
}
