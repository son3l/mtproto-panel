using mtproto_panel_domain.Models;

namespace mtproto_panel_domain.Dto
{
    public class CreateUserDto
    {
        public string Name { get; set; } = null!;
        public string Secret { get; set; } = null!;
        public int MaxIps { get; set; } = 5;
        public DateTime? ExpireAt { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Name) && MaxIps > 0 && !string.IsNullOrEmpty(Secret);
        }
        public User ToUser()
        {
            return new User
            {
                Secret = this.Secret,
                Name = this.Name,
                MaxIps = this.MaxIps,
                ExpireAt = this.ExpireAt,
                IsActive = this.IsActive
            };
        }
    }
}
