using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Dto.TelemtAPI
{
    public class PatchUserRequest
    {
        [JsonPropertyName("secret")]
        [RegularExpression(@"^[a-fA-F0-9]{32}$")]
        public string? Secret { get; set; }
        [JsonPropertyName("user_ad_tag")]
        [RegularExpression(@"^[a-fA-F0-9]{32}$")]
        public string? UserAdTag { get; set; }
        [JsonPropertyName("max_tcp_conns")]
        public int? MaxTcpConns { get; set; }
        [JsonPropertyName("expiration_rfc3339")]
        public DateTime? Expiration { get; set; }
        [JsonPropertyName("data_quota_bytes")]
        public ulong? DataQuotaBytes { get; set; }
        [JsonPropertyName("max_unique_ips")]
        public int? MaxUniqueIps { get; set; }
    }
}
