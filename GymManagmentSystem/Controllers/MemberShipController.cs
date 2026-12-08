using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.MemberShip;


namespace MVC04.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var membership=await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(membership);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Today });
        }

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);
            }
            var result = _memberShipService.CreateMembershipAsync(model, ct);

            if(await result)
            {
                TempData["SucessMessage"] = "membership created sucessfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create this membership");
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId,CancellationToken ct)
        {

            var result = await _memberShipService.CancelMembershipAsync(memberId, ct);
            if (result)
                TempData["SucessMessage"] = "MemberShip cancelled ";
            else
                TempData["ErrorMessage"] = "can not Cancel this MemberShip ";

            return RedirectToAction(nameof(Index));
        }
    }
}
