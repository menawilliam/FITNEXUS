
using GymManagementSystemBLL.ViewModels.SessionViewModels;

using GymManagementSystemDAL.Entities;
using GymManagementSystemDAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace GymManagementSystemPL.Controllers
{
    [Authorize(Roles = "Trainer")]
    public class TrainerDashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerDashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var trainer = _unitOfWork.GetRepository<Trainer>()
                .GetAll(t => t.ApplicationUserId == userId)
                .FirstOrDefault();

            if (trainer == null)
                return RedirectToAction("AccessDenied", "Account");

            var sessions = _unitOfWork.GetRepository<Session>()
                .GetAll(s => s.TrainerId == trainer.Id)
                .ToList();

            return View(sessions);
        }
        public IActionResult SessionMembers(int sessionId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var trainer = _unitOfWork.GetRepository<Trainer>()
                .GetAll(t => t.ApplicationUserId == userId)
                .FirstOrDefault();

            if (trainer == null)
                return RedirectToAction("AccessDenied", "Account");

            var session = _unitOfWork.GetRepository<Session>()
                .GetAll(s => s.Id == sessionId && s.TrainerId == trainer.Id)
                .FirstOrDefault();

            if (session == null)
                return RedirectToAction("AccessDenied", "Account");

            var memberSessions = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(ms => ms.SessionId == sessionId)
                .ToList();

            var members = _unitOfWork.GetRepository<Member>()
                .GetAll()
                .ToList();

            var viewModel = memberSessions.Select(ms =>
            {
                var member = members.FirstOrDefault(m => m.Id == ms.MemberId);

                return new SessionMemberViewModel
                {
                    MemberId = ms.MemberId,
                    SessionId = ms.SessionId,
                    MemberName = member?.Name ?? "N/A",
                    IsAttended = ms.IsAttended,
                    CheckInTime = ms.CheckInTime,
                    CheckOutTime = ms.CheckOutTime
                };
            }).ToList();


            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAttendance(int memberId, int sessionId)
        {
            var memberSession = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(ms => ms.MemberId == memberId && ms.SessionId == sessionId)
                .FirstOrDefault();

            if (memberSession is null)
                return NotFound();

            memberSession.IsAttended = true;

            if (memberSession.CheckInTime == null)
                memberSession.CheckInTime = DateTime.Now;

            _unitOfWork.GetRepository<MemberSession>().Update(memberSession);
            _unitOfWork.SaveChanges();

            return RedirectToAction("SessionMembers", new { sessionId = sessionId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckIn(int memberId, int sessionId)
        {
            var memberSession = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(ms => ms.MemberId == memberId && ms.SessionId == sessionId)
                .FirstOrDefault();

            if (memberSession is null)
                return NotFound();

            memberSession.CheckInTime = DateTime.Now;
            memberSession.IsAttended = true;

            _unitOfWork.GetRepository<MemberSession>().Update(memberSession);
            _unitOfWork.SaveChanges();

            return RedirectToAction("SessionMembers", new { sessionId = sessionId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOut(int memberId, int sessionId)
        {
            var memberSession = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(ms => ms.MemberId == memberId && ms.SessionId == sessionId)
                .FirstOrDefault();

            if (memberSession is null)
                return NotFound();

            memberSession.CheckOutTime = DateTime.Now;

            _unitOfWork.GetRepository<MemberSession>().Update(memberSession);
            _unitOfWork.SaveChanges();

            return RedirectToAction("SessionMembers", new { sessionId = sessionId });
        }
    }
}