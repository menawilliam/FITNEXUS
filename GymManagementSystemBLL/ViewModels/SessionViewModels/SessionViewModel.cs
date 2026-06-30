using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemBLL.ViewModels.SessionViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }

        public List<SessionMemberViewModel> Members { get; set; } = new();

        // Computed Props
        public string DateDisplay => $"{StartDate: MMM dd , yyyy}";
        public string TimeRangeDisplay => $"{StartDate: hh:mm tt} - {EndDate: hh:mm tt}";
        public TimeSpan Duration => EndDate - StartDate;
        public string Status
        {
            get
            {
                var now = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                    DateTime.UtcNow,
                    "Egypt Standard Time"
                );

                if (StartDate > now)
                    return "Upcoming";
                else if (StartDate <= now && EndDate >= now)
                    return "Ongoing";
                else
                    return "Completed";
            }
        }
    }

}
