using GymManagementSystemBLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemBLL.Services.Interfaces
{
    public interface IMemberServices
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        Task<CreateMemberResultViewModel> CreateMemberAsync(CreateMemberViewModel createMember); MemberViewModel? GetMemberDetails(int MemberId);
        HealthViewModel? GetMemberHealthDetails(int MemberId);

        //Get MemberId to Update View
        UpdateMemberViewModel? UpdateMemberById(int MemberId);

        //Apply Update
        bool UpdateMemberDetails(int MemberId, UpdateMemberViewModel updatedMember);

        //Remove Member
        bool DeleteMember(int MemberId);


        // 🆕 الجديد
        MemberViewModel? GetMemberDetailsWithAttendance(int MemberId);
        IEnumerable<AttendanceDashboardItemViewModel> GetAttendanceDashboard();
        bool DeleteBodyStat(int id);
        MemberViewModel? GetMemberDetailsByApplicationUserId(string applicationUserId);
        IEnumerable<MemberBookingViewModel> GetMemberBookings(int memberId);
    }
}
