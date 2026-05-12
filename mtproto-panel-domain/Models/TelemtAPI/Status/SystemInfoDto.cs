using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status
{
    public class SystemInfoDto
    {
        [JsonPropertyName("version")]
        public string Version { get; set; } = string.Empty;

        [JsonPropertyName("uptime_seconds")]
        public double UptimeSeconds { get; set; }

        [JsonPropertyName("config_hash")]
        public string ConfigHash { get; set; } = string.Empty;

        [JsonPropertyName("reload_count")]
        public int ReloadCount { get; set; }
    }
}
