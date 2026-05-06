using Microsoft.Extensions.Configuration;
using mtproto_panel_domain.Dto.TelemtAPI;
using mtproto_panel_domain.Models.TelemtAPI;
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
            var conten = JsonSerializer.Serialize(userRequest);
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
        public async Task<string?> GetUserUrl(string username)
        {
            using HttpClient client = new();
            using var res = await client.GetAsync($"http://{_TelemtAPIAddress}/v1/users/{username}");
            if (!res.IsSuccessStatusCode)
                return null;
            var content = await res.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<UserInfo>>(content);
            return result?.Data?.Links?.Tls.FirstOrDefault();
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
    }
}
