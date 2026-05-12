using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.Upsteams
{
    public class UpstreamStatus
    {
        [JsonPropertyName("upstream_id")]
        public ulong UpstreamId { get; set; }

        [JsonPropertyName("route_kind")]
        public string RouteKind { get; set; } = null!;

        [JsonPropertyName("address")]
        public string Address { get; set; } = null!;

        [JsonPropertyName("weight")]
        public ushort Weight { get; set; }

        [JsonPropertyName("scopes")]
        public string Scopes { get; set; } = null!;

        [JsonPropertyName("healthy")]
        public bool Healthy { get; set; }

        [JsonPropertyName("fails")]
        public uint Fails { get; set; }

        [JsonPropertyName("last_check_age_secs")]
        public ulong LastCheckAgeSecs { get; set; }

        [JsonPropertyName("effective_latency_ms")]
        public double? EffectiveLatencyMs { get; set; }

        [JsonPropertyName("dc")]
        public List<UpstreamDcStatus> Dc { get; set; } = new();
    }
}
