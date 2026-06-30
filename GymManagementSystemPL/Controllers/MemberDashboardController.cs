using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemDAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemPL.Controllers
{
    [Authorize(Roles = "Member")]
    public class MemberDashboardController : Controller
    {
        private readonly IMemberServices _memberServices;
        private readonly UserManager<ApplicationUser> _userManager;

        public MemberDashboardController(
            IMemberServices memberServices,
            UserManager<ApplicationUser> userManager)
        {
            _memberServices = memberServices;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var member = GetCurrentMember();

            if (member is null)
                return NotFound();

            return View(member);
        }

        public IActionResult Profile()
        {
            var member = GetCurrentMember();

            if (member is null)
                return NotFound();

            return View(member);
        }

        public IActionResult MyMembership()
        {
            var member = GetCurrentMember();

            if (member is null)
                return NotFound();

            return View(member);
        }

        public IActionResult MyBookings()
        {
            var member = GetCurrentMember();

            if (member is null)
                return NotFound();

            var bookings = _memberServices.GetMemberBookings(member.Id);

            return View(bookings);
        }

        public IActionResult MyBodyStats()
        {
            var member = GetCurrentMember();

            if (member is null)
                return NotFound();

            return View(member);
        }

        private GymManagementSystemBLL.ViewModels.MemberViewModels.MemberViewModel? GetCurrentMember()
        {
            var applicationUserId = _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(applicationUserId))
                return null;

            return _memberServices.GetMemberDetailsByApplicationUserId(applicationUserId);
        }
    }
}