using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.MePool
{
    public class MePoolHardswap
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        [JsonPropertyName("pending")]
        public bool Pending { get; set; }
    }
}
