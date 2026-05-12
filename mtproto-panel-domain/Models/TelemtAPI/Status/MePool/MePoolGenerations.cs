using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.MePool
{
    public class MePoolGenerations
    {
        [JsonPropertyName("active_generation")]
        public int ActiveGeneration { get; set; }

        [JsonPropertyName("warm_generation")]
        public int WarmGeneration { get; set; }

        [JsonPropertyName("pending_hardswap_generation")]
        public int PendingHardswapGeneration { get; set; }

        [JsonPropertyName("pending_hardswap_age_secs")]
        public double? PendingHardswapAgeSecs { get; set; }

        [JsonPropertyName("draining_generations")]
        public List<int> DrainingGenerations { get; set; } = [];
    }
}
