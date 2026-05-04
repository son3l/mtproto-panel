using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mtproto_panel_domain.Models
{
    public class User: BaseEntity
    {
        public string Secret { get; set; } = null!;
        public int MaxIps { get; set; } = 5;
        public DateTime? ExpireAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
