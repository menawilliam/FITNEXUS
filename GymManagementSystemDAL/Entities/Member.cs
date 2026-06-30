using GymManagementSystemDAL.Entities.Inherited;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemDAL.Entities
{
    public class Member : Person
    {
        public string Photo { get; set; } = null!;

        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        public HealthRecord HealthRecord { get; set; }

        public ICollection<Membership> Members { get; set; }

        public ICollection<MemberSession> MemberSessions { get; set; }
    }
}
