using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.Upsteams
{
    public class UpstreamsData
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }

        [JsonPropertyName("generated_at_epoch_secs")]
        public ulong GeneratedAtEpochSecs { get; set; }

        [JsonPropertyName("zero")]
        public ZeroUpstreamData Zero { get; set; } = null!;

        [JsonPropertyName("summary")]
        public UpstreamSummaryData? Summary { get; set; }

        [JsonPropertyName("upstreams")]
        public List<UpstreamStatus>? Upstreams { get; set; }
    }
}
