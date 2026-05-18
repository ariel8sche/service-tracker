using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Domain.Constants;
using System.Security.Claims;

namespace ServiceTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Roles.Admin)]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;

            var actualUser = claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            return View(await _userService.GetAllAsync(actualUser));
        }

        [HttpGet]
        public async Task<IActionResult> Activate(string id)
        {
            if (id == null)
                return NotFound();

            await _userService.ActivateAsync(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Deactivate(string id)
        {
            if (id == null)
                return NotFound();

            await _userService.DeactivateAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
