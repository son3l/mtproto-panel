using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.MePool
{
    public class MePoolWriters
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("alive_non_draining")]
        public int AliveNonDraining { get; set; }

        [JsonPropertyName("draining")]
        public int Draining { get; set; }

        [JsonPropertyName("degraded")]
        public int Degraded { get; set; }

        [JsonPropertyName("contour")]
        public MePoolContour Contour { get; set; } = null!;

        [JsonPropertyName("health")]
        public MePoolHealth Health { get; set; } = null!;
    }
}
