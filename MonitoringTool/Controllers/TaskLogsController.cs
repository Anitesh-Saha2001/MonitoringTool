using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitoringTool.Controllers
{
    [Authorize]
    public class TaskLogsController : Controller
    {
        private readonly TaskLogsRepository _logsRepo;
        private readonly TaskAlignmentRepository _alignmentRepo;
        private readonly DashboardRepository _dashboardRepo;

        public TaskLogsController(TaskLogsRepository logsRepo, TaskAlignmentRepository alignmentRepo, DashboardRepository dashboardRepo)
        {
            _logsRepo = logsRepo;
            _alignmentRepo = alignmentRepo;
            _dashboardRepo = dashboardRepo;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ExportCsv(int? taskId, int? projectId, int? instanceId)
        {
            var result = await _logsRepo.GetFilteredAsync(taskId, projectId, instanceId, null,  1, int.MaxValue);

            var sb = new StringBuilder();
            sb.AppendLine("LogDate,Project,Task,Instance,Status,PreStatus,PostStatus,CompletedAt,CompletedBy");

            foreach (var l in result.Items)
            {
                var line = string.Join(",",
                    $"\"{l.DtLogDate?.ToLocalTime().ToString("yyyy-MM-dd HH:mm")}\"",
                    $"\"{l.IAlignment?.Project?.ProjectName}\"",
                    $"\"{l.IAlignment?.ITask?.STaskName}\"",
                    $"\"{l.IAlignment?.IInstance?.SServerName}\"",
                    $"\"{l.IStatus}\"",
                    $"\"{(l.SPreStatus ?? "").Replace("\"", "'")}\"",
                    $"\"{(l.SPostStatus ?? "").Replace("\"", "'")}\"",
                    $"\"{l.DtCompletedAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm")}\"",
                    $"\"{l.SUpdBy ?? ""}\""
                );
                sb.AppendLine(line);
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", "TaskLogs.csv");
        }

        [HttpGet]
        public async Task<IActionResult> ExportExcel(int? taskId, int? projectId, int? instanceId)
        {
            var result = await _logsRepo.GetFilteredAsync(taskId, projectId, instanceId, null, 1, int.MaxValue);

            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("TaskLogs");

            // header
            ws.Cell(1, 1).Value = "LogDate";
            ws.Cell(1, 2).Value = "Project";
            ws.Cell(1, 3).Value = "Task";
            ws.Cell(1, 4).Value = "Instance";
            ws.Cell(1, 5).Value = "Status";
            ws.Cell(1, 6).Value = "PreStatus";
            ws.Cell(1, 7).Value = "PostStatus";
            ws.Cell(1, 8).Value = "CompletedAt";
            ws.Cell(1, 9).Value = "CompletedBy";

            int row = 2;

            foreach (var l in result.Items)
            {
                ws.Cell(row, 1).Value = l.DtLogDate?.ToString("yyyy-MM-dd HH:mm");
                ws.Cell(row, 2).Value = l.IAlignment?.Project?.ProjectName;
                ws.Cell(row, 3).Value = l.IAlignment?.ITask?.STaskName;
                ws.Cell(row, 4).Value = l.IAlignment?.IInstance?.SServerName;
                ws.Cell(row, 5).Value = l.IStatus;
                ws.Cell(row, 6).Value = l.SPreStatus;
                ws.Cell(row, 7).Value = l.SPostStatus;
                ws.Cell(row, 8).Value = l.DtCompletedAt;
                ws.Cell(row, 9).Value = l.SUpdBy;
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new System.IO.MemoryStream();
            wb.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "TaskLogs.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> GetLogs(
            int? taskId,
            int? projectId,
            int? instanceId,
            string? dateFilter,
            int page = 1,
            int pageSize = 10)
        {
            var result = await _logsRepo.GetFilteredAsync(
                taskId, projectId, instanceId, dateFilter, page, pageSize);

            var items = result.Items.Select(l => new {
                logId = l.ILogId,
                preStatus = l.SPreStatus,
                postStatus = l.SPostStatus,
                status = l.IStatus,
                logDate = l.DtLogDate?.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                completedAt = l.DtCompletedAt?.ToString("yyyy-MM-dd HH:mm"),
                completedBy = l.SUpdBy ?? "",
                projectName = l.IAlignment?.Project?.ProjectName ?? "",
                taskName = l.IAlignment?.ITask?.STaskName ?? "",
                instanceName = l.IAlignment?.IInstance?.SServerName ?? ""
            });

            return Json(new { items, total = result.TotalCount, page, pageSize });
        }


        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var log = await _logsRepo.GetByIdAsync(id);
            if (log == null) return Json(null);

            return Json(new
            {
                logId = log.ILogId,
                preStatus = log.SPreStatus,
                postStatus = log.SPostStatus,
                status = log.IStatus,
                logDate = log.DtLogDate?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                completedAt = log.DtCompletedAt?.ToString("yyyy-MM-dd HH:mm"),
                completedBy = log.SUpdBy ?? "",
                projectName = log.IAlignment?.Project?.ProjectName ?? "",
                taskName = log.IAlignment?.ITask?.STaskName ?? "",
                instanceName = log.IAlignment?.IInstance?.SServerName ?? ""
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetFilters()
        {
            var data = await _logsRepo.GetFilterDataAsync();

            // map to minimal DTOs
            var tasks = data.tasks.Select(t => new { id = t.Id, name = t.Name }).ToList();
            var projects = data.projects.Select(p => new { id = p.Id, name = p.Name }).ToList();
            var instances = data.instances.Select(i => new { id = i.Id, name = i.Name }).ToList();

            return Json(new { tasks, projects, instances });
        }

    }
}
