using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Dto.TelemtAPI;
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
                IsActive = dto.IsActive
            };

        public static CreateUserRequest ToApi(this CreateUserDto dto)
            => new()
            {
                Username = dto.Name,
                Secret = dto.Secret,
                MaxUniqueIps = dto.MaxIps,
                Expiration = dto.ExpireAt
            };

        public static PatchUserRequest ToApiPatch(this UpdateUserDto dto)
            => new()
            {
                MaxUniqueIps = dto.MaxIps,
                Expiration = dto.ExpireAt,
            };
    }
}
