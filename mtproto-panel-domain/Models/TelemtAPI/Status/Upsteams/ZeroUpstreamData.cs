using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace mtproto_panel_domain.Models.TelemtAPI.Status.Upsteams
{
    public class ZeroUpstreamData
    {
        [JsonPropertyName("connect_attempt_total")]
        public ulong ConnectAttemptTotal { get; set; }

        [JsonPropertyName("connect_success_total")]
        public ulong ConnectSuccessTotal { get; set; }

        [JsonPropertyName("connect_fail_total")]
        public ulong ConnectFailTotal { get; set; }

        [JsonPropertyName("connect_failfast_hard_error_total")]
        public ulong ConnectFailfastHardErrorTotal { get; set; }

        [JsonPropertyName("connect_attempts_bucket_1")]
        public ulong ConnectAttemptsBucket1 { get; set; }

        [JsonPropertyName("connect_attempts_bucket_2")]
        public ulong ConnectAttemptsBucket2 { get; set; }

        [JsonPropertyName("connect_attempts_bucket_3_4")]
        public ulong ConnectAttemptsBucket3To4 { get; set; }

        [JsonPropertyName("connect_attempts_bucket_gt_4")]
        public ulong ConnectAttemptsBucketGt4 { get; set; }

        [JsonPropertyName("connect_duration_success_bucket_le_100ms")]
        public ulong ConnectDurationSuccessLe100ms { get; set; }

        [JsonPropertyName("connect_duration_success_bucket_101_500ms")]
        public ulong ConnectDurationSuccess101To500ms { get; set; }

        [JsonPropertyName("connect_duration_success_bucket_501_1000ms")]
        public ulong ConnectDurationSuccess501To1000ms { get; set; }

        [JsonPropertyName("connect_duration_success_bucket_gt_1000ms")]
        public ulong ConnectDurationSuccessGt1000ms { get; set; }

        [JsonPropertyName("connect_duration_fail_bucket_le_100ms")]
        public ulong ConnectDurationFailLe100ms { get; set; }

        [JsonPropertyName("connect_duration_fail_bucket_101_500ms")]
        public ulong ConnectDurationFail101To500ms { get; set; }

        [JsonPropertyName("connect_duration_fail_bucket_501_1000ms")]
        public ulong ConnectDurationFail501To1000ms { get; set; }

        [JsonPropertyName("connect_duration_fail_bucket_gt_1000ms")]
        public ulong ConnectDurationFailGt1000ms { get; set; }
    }
}
