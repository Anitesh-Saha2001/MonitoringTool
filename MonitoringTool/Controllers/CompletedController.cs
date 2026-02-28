using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;

namespace MonitoringTool.Controllers
{
    public class CompletedController : Controller
    {
        private readonly CompletedRepository _repo;
        private readonly TaskLogsRepository _logsRepo;

        public CompletedController(CompletedRepository repo, TaskLogsRepository logsRepo)
        {
            _repo = repo;
            _logsRepo = logsRepo;
        }

        [HttpGet]
        public IActionResult Index(int? taskId = null, int? projectId = null, int pageNumber = 1, int pageSize = 5)
        {
            var vm = _repo.GetCompletedTasks(taskId, projectId, pageNumber, pageSize);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetFilters()
        {
            var data = await _logsRepo.GetFilterDataAsync();

            return Json(new
            {
                tasks = data.tasks.Select(t => new { id = t.Id, name = t.Name }).ToList(),
                projects = data.projects.Select(p => new { id = p.Id, name = p.Name }).ToList()
            });
        }
    }
}
