using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;
using System.Threading.Tasks;

namespace MonitoringTool.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DashboardRepository _repo;
        private readonly TaskLogsRepository _taskLogsRepo;

        public DashboardController(DashboardRepository repo, TaskLogsRepository taskLogsRepo)
        {
            _repo = repo;
            _taskLogsRepo = taskLogsRepo;
        }

        public IActionResult Index(int? taskId = null, int? projectId = null, int? status = null,
                                   int pageNumber = 1, int pageSize = 5,
                                   int? sortCol = 1, string sortDir = "asc")
        {
            var vm = _repo.GetPendingTasks(
                taskId, projectId, status,
                dateFilter: null,
                pageNumber, pageSize,
                sortCol, sortDir
            );

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetFilters()
        {
            var data = await _taskLogsRepo.GetFilterDataAsync();

            return Json(new
            {
                tasks = data.tasks.Select(t => new { id = t.Id, name = t.Name }).ToList(),
                projects = data.projects.Select(p => new { id = p.Id, name = p.Name }).ToList()
            });
        }

        [HttpGet]
        public IActionResult GetPage(
            int? taskId, int? projectId, int? status, string? dateFilter,
            int page = 1, int pageSize = 5,
            int? sortCol = 1, string sortDir = "asc")
        {
            var vm = _repo.GetPendingTasks(
                taskId, projectId, status,
                dateFilter,
                page, pageSize,
                sortCol, sortDir
            );

            return Json(new
            {
                items = vm.TaskList.Select(t => new
                {
                    alignmentId = t.AlignmentId,
                    taskName = t.TaskName,
                    taskDescription = t.TaskDescription,

                    status = t.StatusCode,
                    lastChecked = t.LastChecked?.ToString("yyyy-MM-dd HH:mm"),

                    preStatus = t.PreStatus,
                    postStatus = t.PostStatus,

                    frequency = t.Frequency,
                    instanceName = t.InstanceName
                }),

                total = vm.TotalRecords,
                totalPending = vm.TotalPendingTasks,
                todaysPending = vm.TodaysPendingTasks,
                missedPending = vm.MissedPendingTasks,

                page = vm.CurrentPage,
                pageSize = vm.PageSize
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkDoneAjax(int alignmentId, string preStatus = "", string postStatus = "")
        {
            if (alignmentId <= 0)
                return Json(new { success = false, message = "Invalid alignment" });

            var username = User?.Identity?.Name ?? "system";
            var log = await _taskLogsRepo.GetEarliestPendingOrMissedLogAsync(alignmentId);

            if (log == null)
            {
                return Json(new { success = false, message = "No pending/missed occurrence found" });
            }

            log.IStatus = TaskLogStatus.Completed;   
            log.DtCompletedAt = DateTime.Now;
            log.SUpdBy = username;

            if (!string.IsNullOrWhiteSpace(preStatus))
                log.SPreStatus = preStatus.Trim();

            if (!string.IsNullOrWhiteSpace(postStatus))
                log.SPostStatus = postStatus.Trim();

            await _taskLogsRepo.UpdateAsync(log);

            return Json(new { success = true, message = "Task marked completed" });
        }


    }
}
