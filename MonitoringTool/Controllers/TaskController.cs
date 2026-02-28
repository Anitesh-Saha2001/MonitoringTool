using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;
using Microsoft.AspNetCore.Identity;

namespace MonitoringTool.Controllers
{
    public class TaskController : Controller
    {
        private readonly TaskRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;

        public TaskController(TaskRepository repo, UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Workflow(int taskTypeId)
        {
            ViewBag.TaskTypeId = taskTypeId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int taskTypeId)
        {
            var list = await _repo.GetAllAsync(taskTypeId);

            return Json(list.Select(t => new {
                iTaskId = t.ITaskId,
                sTaskName = t.STaskName,
                sTaskDescription = t.STaskDescription,
                activityType = t.ActivityType,
                dtCrtdOn = t.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm"),
                createdBy = t.SCrtdBy,
                updatedBy = t.SUpdBy
            }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAjax(string sTaskName, string sTaskDescription,
                                                    string activityType, int taskTypeId)
        {
            var username = User.Identity?.Name;

            var task = new TErpTask
            {
                STaskName = sTaskName,
                STaskDescription = sTaskDescription,
                ActivityType = activityType,
                ITaskTypeId = taskTypeId,
                SCrtdBy = username
            };

            await _repo.CreateAsync(task);

            return Json(new { success = true, message = "Task added successfully!" });
        }

        [HttpGet]
        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var t = await _repo.GetByIdAsync(id);
            if (t == null) return Json(null);

            return Json(new
            {
                iTaskId = t.ITaskId,
                sTaskName = t.STaskName,
                sTaskDescription = t.STaskDescription,
                activityType = t.ActivityType
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAjax(int iTaskId, string sTaskName,
                                                    string sTaskDescription, string activityType)
        {
            var task = await _repo.GetByIdAsync(iTaskId);
            if (task == null)
                return Json(new { success = false, message = "Not found" });

            task.STaskName = sTaskName;
            task.STaskDescription = sTaskDescription;
            task.ActivityType = activityType;
            task.SUpdBy = User.Identity?.Name;

            await _repo.UpdateAsync(task);

            return Json(new { success = true, message = "Task updated" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var result = await _repo.DeleteAsync(id);

            return Json(new { success = result, message = result ? "Deleted" : "Not found" });
        }
    }
}
