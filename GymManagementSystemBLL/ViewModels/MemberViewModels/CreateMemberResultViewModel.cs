using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemBLL.ViewModels.MemberViewModels
{
    public class CreateMemberResultViewModel
    {
        public bool Succeeded { get; set; }
        public string? GeneratedPassword { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
