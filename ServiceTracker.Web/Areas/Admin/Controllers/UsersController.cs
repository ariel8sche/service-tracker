using Microsoft.AspNetCore.Mvc;
using ServiceTracker.Contracts.Interfaces;

namespace ServiceTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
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
            var users = await _userService.GetAllAsync();

            return View(users);
        }

        [HttpGet]
        public IActionResult Activate(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            else
            {
                _userService.ActivateAsync(id);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Deactivate(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            else
            {
                _userService.DeactivateAsync(id);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
