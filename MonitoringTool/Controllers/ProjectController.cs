using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MonitoringTool.Data;
using MonitoringTool.Models;
using System;
using System.Threading.Tasks;

namespace MonitoringTool.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProjectController : Controller
    {
        private readonly IProjectRepository _repo;
        private readonly IHttpContextAccessor _httpAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ProjectMemberRepository _memberRepo;

        public ProjectController(IProjectRepository repo, IHttpContextAccessor httpAccessor, UserManager<ApplicationUser> userManager, ProjectMemberRepository memberRepo)
        {
            _repo = repo;
            _httpAccessor = httpAccessor;
            _userManager = userManager;
            _memberRepo = memberRepo;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _repo.GetAllAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            var model = new Project { IsActive = true };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project model)
        {
            if (!ModelState.IsValid) return View(model);

            model.CreatedBy = model.CreatedBy ?? _httpAccessor.HttpContext?.User?.Identity?.Name;
            model.DtCrtdOn = model.DtCrtdOn ?? DateTime.UtcNow;

            await _repo.AddAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Project model)
        {
            var existing = await _repo.GetByIdAsync(model.ProjectId);
            if (existing == null) return NotFound();

            model.CreatedBy = existing.CreatedBy;
            model.DtCrtdOn = existing.DtCrtdOn;

            ModelState.Remove("CreatedBy");
            ModelState.Remove("DtCrtdOn");

            if (!ModelState.IsValid) return View(model);

            model.SUpdBy = User.Identity.Name;
            model.DtUpdOn = DateTime.UtcNow;

            await _repo.UpdateAsync(model);

            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _repo.ExistsAsync(id)) return NotFound();
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _repo.GetByIdAsync(id);
            if (model == null) return NotFound();

            var members = await _memberRepo.GetMembersByProjectAsync(id);
            model.Members = members;

            return View(model);
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userManager.Users
                .Select(u => new {
                    id = u.Id,
                    userName = (u.firstName != null || u.lastName != null) ? ((u.firstName ?? "") + " " + (u.lastName ?? "")).Trim() : u.UserName
                })
                .OrderBy(u => u.id)
                .ToList();

            return Json(users);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers(int projectId)
        {
            var members = await _memberRepo.GetMembersByProjectAsync(projectId);
            var result = members.Select(m => new {
                id = m.Id,
                userId = m.UserId,
                userName = m.User?.firstName != null || m.User?.lastName != null
                            ? ((m.User?.firstName ?? "") + " " + (m.User?.lastName ?? "")).Trim()
                            : m.User?.UserName,
                createdOn = m.DtCrtdOn.ToString("yyyy-MM-dd HH:mm")
            });

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveMembers(int projectId, [FromForm] string[] userIds)
        {
            var addedBy = User?.Identity?.Name ?? "System";
            await _memberRepo.SaveMembersAsync(projectId, userIds, addedBy);
            return Json(new { success = true, message = "Members updated" });
        }

    }
}
