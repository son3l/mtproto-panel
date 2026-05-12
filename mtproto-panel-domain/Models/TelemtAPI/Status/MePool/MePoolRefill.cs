using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.MePool
{
    public class MePoolRefill
    {
        [JsonPropertyName("inflight_endpoints_total")]
        public int InflightEndpointsTotal { get; set; }

        [JsonPropertyName("inflight_dc_total")]
        public int InflightDcTotal { get; set; }
    }
}
