using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.MePool
{
    public class MePoolHealth
    {
        [JsonPropertyName("healthy")]
        public int Healthy { get; set; }

        [JsonPropertyName("degraded")]
        public int Degraded { get; set; }

        [JsonPropertyName("draining")]
        public int Draining { get; set; }
    }
}
