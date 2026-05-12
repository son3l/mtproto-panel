using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Dto.TelemtAPI;
using mtproto_panel_domain.Models.TelemtAPI.Users;
using mtproto_panel_domain.Models.TelemtDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace mtproto_panel_domain.Extensions
{
    public static class UserMapper
    {
        public static User ToEntity(this CreateUserDto dto)
            => new()
            {
                Name = dto.Name,
                Secret = dto.Secret,
                MaxIps = dto.MaxIps,
                ExpireAt = dto.ExpireAt,
                DataQuotaBytes = dto.DataQuotaBytes,
            };
        public static User ToEntity(this UserInfo dto)
            => new()
            {
                Name = dto.Username,
                MaxIps = dto.MaxUniqueIps ?? 0,
                ExpireAt = dto.Expiration,
                DataQuotaBytes = dto.DataQuotaBytes,
                TlsLink = dto.Links?.Tls.FirstOrDefault() ?? "none",
                ActiveUniqueIps = dto.ActiveUniqueIps,
                ActiveSessions = dto.CurrentConnections > int.MaxValue ? int.MaxValue : (int)dto.CurrentConnections,
            };

        public static CreateUserRequest ToApi(this CreateUserDto dto)
            => new()
            {
                Username = dto.Name,
                Secret = dto.Secret,
                MaxUniqueIps = dto.MaxIps,
                Expiration = dto.ExpireAt,
                DataQuotaBytes = dto.DataQuotaBytes,
            };

        public static PatchUserRequest ToApiPatch(this UpdateUserDto dto)
            => new()
            {
                MaxUniqueIps = dto.MaxIps,
                Expiration = dto.ExpireAt,
                DataQuotaBytes = dto.DataQuotaBytes,
            };
    }
}
