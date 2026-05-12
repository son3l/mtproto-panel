using mtproto_panel_domain.Models.TelemtAPI.Status.MePool;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Dto.TelemtAPI
{
    public class MePoolResponce
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }
        [JsonPropertyName("generated_at_epoch_secs")]
        public double GeneratedAtEpochSecs { get; set; } = 0;
        [JsonPropertyName("data")]
        public MePoolState State { get; set; } = null!;
    }
}
