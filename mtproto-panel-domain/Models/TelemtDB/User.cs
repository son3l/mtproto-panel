namespace mtproto_panel_domain.Models.TelemtDB
{
    public class User 
    {
        public required string Name { get; set; } = null!;
        public string Secret { get; set; } = null!;
        public int? MaxIps { get; set; }
        public DateTime? ExpireAt { get; set; }
        public int ActiveUniqueIps { get; set; }
        public int ActiveSessions { get; set; }
        public ulong? DataQuotaBytes { get; set; }
        public string TlsLink { get; set; } = null!;
    }
}
