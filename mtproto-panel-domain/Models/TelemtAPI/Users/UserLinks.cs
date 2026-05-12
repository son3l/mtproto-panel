using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Users
{
    public class UserLinks
    {
        [JsonPropertyName("classic")]
        public List<string> Classic { get; set; } = [];
        [JsonPropertyName("secure")]
        public List<string> Secure { get; set; } = [];
        [JsonPropertyName("tls")]
        public List<string> Tls { get; set; } = [];
    }
}
