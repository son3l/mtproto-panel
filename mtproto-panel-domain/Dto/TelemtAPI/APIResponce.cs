using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Dto.TelemtAPI
{
    public class ApiResponse<T>
    {
        [JsonPropertyName("ok")]
        public bool Ok { get; set; }
        [JsonPropertyName("data")]
        public T? Data { get; set; }
        [JsonPropertyName("revision")]
        public string Revision { get; set; } = null!;
    }
}
