using Microsoft.Extensions.Configuration;
using mtproto_panel_domain.Dto.TelemtAPI;
using mtproto_panel_domain.Models.TelemtAPI.Status;
using mtproto_panel_domain.Models.TelemtAPI.Status.MePool;
using mtproto_panel_domain.Models.TelemtAPI.Status.Upsteams;
using mtproto_panel_domain.Models.TelemtAPI.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace mtproto_panel_domain.Services
{
    public class TelemtApiService(IConfiguration configuration)
    {
        private readonly string _TelemtAPIAddress = configuration["TelemtAPIAddress"] ?? "telemt:9091";
        public async Task<bool> CreateUser(CreateUserRequest userRequest)
        {
            using HttpClient client = new();
            using var res = await client.PostAsync($"http://{_TelemtAPIAddress}/v1/users", new StringContent(JsonSerializer.Serialize(userRequest), Encoding.UTF8, "application/json"));
            return res.IsSuccessStatusCode;
        }
        public async Task<bool> UpdateUser(PatchUserRequest userRequest, string username)
        {
            using HttpClient client = new();
            using var res = await client.PatchAsync($"http://{_TelemtAPIAddress}/v1/users/{username}", new StringContent(JsonSerializer.Serialize(userRequest), Encoding.UTF8, "application/json"));
            return res.IsSuccessStatusCode;
        }
        public async Task<bool> DeleteUser(string username)
        {
            using HttpClient client = new();
            using var res = await client.DeleteAsync($"http://{_TelemtAPIAddress}/v1/users/{username}");
            return res.IsSuccessStatusCode;
        }
        public async Task<List<UserInfo>> GetAllUsers()
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/users");
            if (!res.IsSuccessStatusCode)
                return [];
            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<List<UserInfo>>>(content);
            return result?.Data ?? [];
        }
        public async Task<UserInfo?> GetUser(string username)
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/users/{username}");
            if (!res.IsSuccessStatusCode)
                return null;
            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<UserInfo>>(content);
            return result?.Data;
        }
        public async Task<SummaryProxyData> GetSummaryProxyData()
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/stats/summary");
            if (!res.IsSuccessStatusCode)
                return new SummaryProxyData();
            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<SummaryProxyData>>(content);
            return result?.Data ?? new SummaryProxyData();
        }
        public async Task<UpstreamsData> GetUpstreamsData()
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/stats/upstreams");
            if (!res.IsSuccessStatusCode)
                return new UpstreamsData();
            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<UpstreamsData>>(content);
            return result?.Data ?? new UpstreamsData();
        }
        public async Task<SystemInfoDto> GetSystemInfo()
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/system/info");

            if (!res.IsSuccessStatusCode)
                return new SystemInfoDto();

            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<SystemInfoDto>>(content);

            return result?.Data ?? new SystemInfoDto();
        }
        public async Task<MePoolState> GetMePoolState()
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/runtime/me_pool_state");

            if (!res.IsSuccessStatusCode)
                return new MePoolState();

            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<MePoolResponce>>(content);

            return result?.Data?.State ?? new MePoolState();
        }

    }
}
