namespace mtproto_panel_domain.Models.TelemtDB
{
    public class User : BaseEntity
    {
        public string Secret { get; set; } = null!;
        public int MaxIps { get; set; } = 5;
        public DateTime? ExpireAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
