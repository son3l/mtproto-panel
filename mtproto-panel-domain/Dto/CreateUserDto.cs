using mtproto_panel_domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace mtproto_panel_domain.Dto
{
    public class CreateUserDto
    {
        public string Name { get; set; } = null!;
        public int MaxIps { get; set; } = 5;
        public DateTime? ExpireAt { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Name) && MaxIps > 0;
        }
        public User ToUser()
        {
            return new User
            {
                Name = this.Name,
                MaxIps = this.MaxIps,
                ExpireAt = this.ExpireAt,
                IsActive = this.IsActive
            };
        }
    }
}
