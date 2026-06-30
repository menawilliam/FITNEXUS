using GymManagementSystemBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemPL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsServices _analyticsService;

        public HomeController(IAnalyticsServices analyticsService)
        {
            _analyticsService = analyticsService;
        }

        public ActionResult Index()
        {
            if (User.IsInRole("SuperAdmin") || User.IsInRole("Admin"))
            {
                var data = _analyticsService.GetAnalyticsData();
                return View(data);
            }

            if (User.IsInRole("Trainer"))
            {
                return RedirectToAction("Index", "TrainerDashboard");
            }

            if (User.IsInRole("Member"))
            {
                return RedirectToAction("Index", "MemberDashboard");
            }

            return RedirectToAction("AccessDenied", "Account");
        }
    }
}