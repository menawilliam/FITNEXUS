using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberServices;

        public MemberController(IMemberServices memberServices)
        {
            _memberServices = memberServices;
        }
        public IActionResult Details(int id)
        {
            // 🆕 استخدم الـ Method الجديد
            var member = _memberServices.GetMemberDetailsWithAttendance(id);

            if (member is null) return NotFound();

            // 🆕 تنبيه لو نسبة الحضور قليلة
            if (member.AttendanceSummary?.IsLowAttendance == true)
            {
                TempData["WarningMessage"] =
                    $"⚠️ Attention: {member.Name} has low attendance ({member.AttendanceSummary.AttendanceRate}%)!";
            }

            return View(member);
        }

        #region GetAllMembers
        public ActionResult Index()
        {
            var members = _memberServices.GetAllMembers();
            return View(members);
        }
        #endregion

        #region Attendance Dashboard
        public IActionResult AttendanceDashboard()
        {
            var data = _memberServices.GetAttendanceDashboard();
            return View(data);
        }
        #endregion

        #region Get Member Details

        public ActionResult MemberDetails(int id) {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID.";
                return RedirectToAction("Index");
            }

            var memberDetails = _memberServices.GetMemberDetails(id);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }

            return View(memberDetails);
        }

        #endregion

        #region Get Health Record
        public ActionResult HealthRecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID.";
                return RedirectToAction("Index");
            }

            var healthRecord = _memberServices.GetMemberHealthDetails(id);
            if (healthRecord == null)
            {
                TempData["ErrorMessage"] = "Health record not found.";
                return RedirectToAction("Index");
            }

            return View(healthRecord);
        }
        #endregion

        #region Create Member
        public ActionResult Create()
        {
            var generatedPassword = GenerateRandomPassword();

            var model = new CreateMemberViewModel
            {
                Password = generatedPassword,
                ConfirmPassword = generatedPassword
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel CreatedMember)
        {
            if (string.IsNullOrWhiteSpace(CreatedMember.Password))
            {
                var password = GenerateRandomPassword();
                CreatedMember.Password = password;
                CreatedMember.ConfirmPassword = password;

                ModelState.Remove(nameof(CreatedMember.Password));
                ModelState.Remove(nameof(CreatedMember.ConfirmPassword));
            }

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return View(nameof(Create), CreatedMember);
            }

            var result = await _memberServices.CreateMemberAsync(CreatedMember);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Check email, phone, photo upload, and required fields.");
                return View(nameof(Create), CreatedMember);
            }

            TempData["SuccessMessage"] =
                $"Member Created Successfully. Generated Password: {result.GeneratedPassword}";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edite Member
        public ActionResult MemberEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID.";
                return RedirectToAction("Index");
            }

            var member = _memberServices.UpdateMemberById(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Health record not found.";
                return RedirectToAction("Index");
            }

            return View(member);
        }

        [HttpPost]
        public ActionResult MemberEdit([FromRoute] int id, UpdateMemberViewModel updatedMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return View(updatedMember);
            }
            var Result = _memberServices.UpdateMemberDetails(id, updatedMember);
            if (Result)
                TempData["SuccessMessage"] = "Member Updated Successfully.";
            else
                TempData["ErrorMessage"] = "Faild To Update Member!";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member
        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID.";
                return RedirectToAction(nameof(Index));
            }
            var Member = _memberServices.GetMemberDetails(id);
            if (Member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MemberId = id;
            ViewBag.MemberName = Member.Name;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmedDelete([FromForm] int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID.";
                return RedirectToAction(nameof(Index));
            }

            var result = _memberServices.DeleteMember(id);

            TempData[result ? "SuccessMessage" : "ErrorMessage"] =
                result ? "Member Deleted Successfully." : "Failed To Delete Member!";

            return RedirectToAction(nameof(Index));
        }
        #endregion


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteBodyStat(int bodyStatId, int memberId)
        {
            var result = _memberServices.DeleteBodyStat(bodyStatId);

            if (result)
                TempData["SuccessMessage"] = "Body stat deleted successfully.";
            else
                TempData["ErrorMessage"] = "Failed to delete body stat.";

            return RedirectToAction(nameof(MemberDetails), new { id = memberId });
        }
    

    private string GenerateRandomPassword()
        {
            return $"Member@{Guid.NewGuid().ToString("N")[..8]}1";
        }
    }
}