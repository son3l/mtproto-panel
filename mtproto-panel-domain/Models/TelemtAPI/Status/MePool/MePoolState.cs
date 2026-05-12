using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.MePool
{
    public class MePoolState
    {
        [JsonPropertyName("generations")]
        public MePoolGenerations Generations { get; set; } = null!;

        [JsonPropertyName("writers")]
        public MePoolWriters Writers { get; set; } = null!;

        [JsonPropertyName("hardswap")]
        public MePoolHardswap Hardswap { get; set; } = null!;

        [JsonPropertyName("refill")]
        public MePoolRefill Refill { get; set; } = null!;
    }
}
