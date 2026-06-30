using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemBLL.ViewModels.TrainerViewModels
{
    public class SessionMemberViewModel
    {
        public int MemberId { get; set; }

        public int SessionId { get; set; }

        public string MemberName { get; set; } = "N/A";

        public bool IsAttended { get; set; }

        public DateTime? CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }
    }
}
