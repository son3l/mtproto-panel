using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.Upsteams
{
    public class UpstreamDcStatus
    {
        [JsonPropertyName("dc")]
        public short Dc { get; set; }

        [JsonPropertyName("latency_ema_ms")]
        public double? LatencyEmaMs { get; set; }

        [JsonPropertyName("ip_preference")]
        public string IpPreference { get; set; } = null!;
    }
}
