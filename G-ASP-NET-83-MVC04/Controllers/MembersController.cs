using G_ASP_NET_83_MVC04.Services.Interfaces;
using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace G_ASP_NET_83_MVC04.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id,CancellationToken ct=default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            else
            {

                return View(result);
            }
            
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);

            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone Already Exists");

                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction("Index");
        }
    }
}
