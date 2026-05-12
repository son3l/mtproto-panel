namespace mtproto_panel_domain.Dto
{
    public class UpdateUserDto
    {
        public int MaxIps { get; set; } = 5;
        public DateTime? ExpireAt { get; set; }
        public ulong? DataQuotaBytes { get; set; }
    }
}
