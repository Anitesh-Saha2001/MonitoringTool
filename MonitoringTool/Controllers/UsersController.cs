using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoringTool.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string username, string email, string firstName, string lastName, string password, string role)
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();

            ViewData["firstName"] = firstName;
            ViewData["lastName"] = lastName;
            ViewData["username"] = username;
            ViewData["email"] = email;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                TempData["Error"] = "All fields are required.";
                return View();
            }

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address != email)
                {
                    TempData["Error"] = "Invalid email format.";
                    return View();
                }
            }
            catch
            {
                TempData["Error"] = "Invalid email format.";
                return View();
            }

            var existingEmail = await _userManager.FindByEmailAsync(email);
            if (existingEmail != null)
            {
                TempData["Error"] = "Email already exists.";
                return View();
            }

            var existingUser = await _userManager.FindByNameAsync(username);
            if (existingUser != null)
            {
                TempData["Error"] = "Username already exists.";
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                firstName = firstName,
                lastName = lastName
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }

            await _userManager.AddToRoleAsync(user, role);

            TempData["Success"] = "User created successfully!";

            ViewData["firstName"] = "";
            ViewData["lastName"] = "";
            ViewData["username"] = "";
            ViewData["email"] = "";

            ModelState.Clear();

            return View();
        }



        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            var userRoles = await _userManager.GetRolesAsync(user);
            ViewBag.UserRoles = userRoles;
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string username, string email, string firstName, string lastName, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.UserName = username;   
            user.Email = email;
            user.firstName = firstName;
            user.lastName = lastName;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", string.Join(", ", result.Errors.Select(e => e.Description)));
                ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                ViewBag.UserRoles = await _userManager.GetRolesAsync(user);
                return View(user);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (!string.IsNullOrWhiteSpace(role))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, role);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetRoles() => Json(_roleManager.Roles.Select(r => r.Name).ToList());
    }
}
