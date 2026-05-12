using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status
{
    public class SummaryProxyData
    {
        [JsonPropertyName("uptime_seconds")]
        public double UptimeSeconds { get; set; }

        [JsonPropertyName("connections_total")]
        public ulong ConnectionsTotal { get; set; }

        [JsonPropertyName("connections_bad_total")]
        public ulong ConnectionsBadTotal { get; set; }

        [JsonPropertyName("handshake_timeouts_total")]
        public ulong HandshakeTimeoutsTotal { get; set; }

        [JsonPropertyName("configured_users")]
        public ulong ConfiguredUsers { get; set; }
    }
}
