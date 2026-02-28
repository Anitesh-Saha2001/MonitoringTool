using Cronos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoringTool.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TaskAlignmentController : Controller
    {
        private readonly TaskAlignmentRepository _repo;
        private readonly TaskRepository _taskRepo;
        private readonly InstanceRepository _instanceRepo;
        private readonly InstanceTypeRepository _instanceTypeRepo;
        private readonly ProjectRepository _projectRepo;
        private readonly TaskTypeRepository _taskTypeRepo;
        private readonly TaskLogsRepository _logRepo;

        public TaskAlignmentController(
            TaskAlignmentRepository repo,
            TaskRepository taskRepo,
            InstanceRepository instanceRepo,
            InstanceTypeRepository instanceTypeRepo,
            ProjectRepository projectRepo,
            TaskTypeRepository taskTypeRepo,
            TaskLogsRepository logRepo)
        {
            _repo = repo;
            _taskRepo = taskRepo;
            _instanceRepo = instanceRepo;
            _instanceTypeRepo = instanceTypeRepo;
            _projectRepo = projectRepo;
            _taskTypeRepo = taskTypeRepo;
            _logRepo = logRepo;
        }

        public IActionResult Workflow(int? taskId, int? instanceId, int? taskTypeId, int? instanceTypeId)
        {
            ViewBag.TaskId = taskId ?? 0;
            ViewBag.InstanceId = instanceId ?? 0;
            ViewBag.TaskTypeId = taskTypeId;
            ViewBag.InstanceTypeId = instanceTypeId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();

            var result = list.Select(a => new
            {
                iAlignmentId = a.IAlignmentId,
                iTaskId = a.ITaskId,
                taskName= a.ITask?.STaskName ?? "",
                iInstanceId = a.IInstanceId,
                instanceName = a.IInstance?.SServerName ?? "",
                dtStart = a.DtStartDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                dtEnd = a.DtEndDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                cron = a.SCronExpression,
                projectId = a.ProjectId,
                projectName = a.Project?.ProjectName ?? "",
                frequencyType = a.FrequencyType,
                executionTime = a.ExecutionTime?.ToString()
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetInstanceTypes()
        {
            var list = await _instanceTypeRepo.GetAllAsync();
            var res = list.Select(x => new { id = x.IInstanceTypeId, name = x.STypeName });
            return Json(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetInstancesByType(int instanceTypeId)
        {
            var list = await _instanceRepo.GetAllByInstanceTypeAsync(instanceTypeId);
            var res = list.Select(x => new { iInstanceId = x.IInstanceId, sServerName = x.SServerName });
            return Json(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskTypes()
        {
            var list = await _taskTypeRepo.GetAllAsync();
            var res = list.Select(x => new { id = x.ITaskTypeId, name = x.STypeName });
            return Json(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetTasksByType(int taskTypeId)
        {
            var list = await _taskRepo.GetAllAsync(taskTypeId);
            var res = list.Select(x => new { iTaskId = x.ITaskId, sTaskName = x.STaskName });
            return Json(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetAlignments(int taskId)
        {
            var list = await _repo.GetByTaskIdAsync(taskId);
            var result = list.Select(a => new
            {
                iAlignmentId = a.IAlignmentId,
                iTaskId = a.ITaskId,
                taskName = a.ITask?.STaskName ?? "",
                iInstanceId = a.IInstanceId,
                instanceName = a.IInstance?.SServerName ?? "",
                dtStart = a.DtStartDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                dtEnd = a.DtEndDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                cron = a.SCronExpression,
                projectId = a.ProjectId,
                projectName = a.Project?.ProjectName ?? "",
                frequencyType = a.FrequencyType,
                executionTime = a.ExecutionTime?.ToString()
            });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var a = await _repo.GetByIdAsync(id);
            if (a == null) return Json(null);
            return Json(new
            {
                iAlignmentId = a.IAlignmentId,
                iTaskId = a.ITaskId,
                taskTypeId = a.ITask?.ITaskTypeId,
                iInstanceId = a.IInstanceId,
                instanceTypeId = a.IInstance?.IInstanceTypeId,
                dtStart = a.DtStartDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                dtEnd = a.DtEndDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                cron = a.SCronExpression,
                projectId = a.ProjectId,
                frequencyType = a.FrequencyType,
                executionTime = a.ExecutionTime?.ToString(@"hh\:mm")
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var list = await _projectRepo.GetActiveProjectsAsync();

            var res = list.Select(p => new { id = p.ProjectId, name = p.ProjectName });

            return Json(res);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAjax(int IAlignmentId, int ITaskId, int? IInstanceId,
                                     DateTime? DtStartDate, DateTime? DtEndDate,
                                     string SCronExpression, int? ProjectId,
                                     int? FrequencyType, string ExecutionTime, int? intervalCount,
                                     string? weeklyDays, string? monthlyDays, string? specificDatesJson)
        {
            try
            {
                if (ITaskId == 0)
                    return Json(new { success = false, message = "Task required" });

                var username = User?.Identity?.Name ?? "system";

                TimeSpan execTs = TimeSpan.Zero;
                if (!string.IsNullOrWhiteSpace(ExecutionTime))
                    TimeSpan.TryParse(ExecutionTime, out execTs);

                if (FrequencyType.HasValue)
                {
                    var freq = FrequencyType.Value;
                    if ((freq == 1 || freq == 2) && DtStartDate.HasValue)
                    {
                        if (DtStartDate.Value.Date < DateTime.Today)
                            return Json(new { success = false, message = "Start Date cannot be in the past." });
                    }
                    else if (freq == 6)
                    {
                        if (!string.IsNullOrWhiteSpace(specificDatesJson))
                        {
                            try
                            {
                                var list = JsonSerializer.Deserialize<List<string>>(specificDatesJson);
                                if (list != null)
                                {
                                    foreach (var s in list)
                                    {
                                        if (string.IsNullOrWhiteSpace(s)) continue;
                                        if (!DateTime.TryParse(s, out var parsed))
                                            return Json(new { success = false, message = $"Invalid specific date format: {s}" });
                                        if (parsed < DateTime.Now)
                                            return Json(new { success = false, message = "One or more specific dates are in the past." });
                                    }
                                }
                            }
                            catch
                            {
                                return Json(new { success = false, message = "Invalid specific dates payload." });
                            }
                        }
                        if (DtStartDate.HasValue && DtStartDate.Value.Date < DateTime.Today)
                            return Json(new { success = false, message = "Start Date cannot be in the past." });
                    }
                    else if ((freq == 3 || freq == 4 || freq == 5 || freq == 7) && DtStartDate.HasValue)
                    {
                        var localExec = execTs; 
                        var combined = DtStartDate.Value.Date + localExec;
                        if (combined < DateTime.Now)
                            return Json(new { success = false, message = "Start date/time cannot be earlier than current date/time for this schedule type." });
                    }
                }
                else
                {
                    if (DtStartDate.HasValue)
                    {
                        var combined = DtStartDate.Value.Date + execTs;
                        if (combined < DateTime.Now)
                            return Json(new { success = false, message = "Start date/time cannot be earlier than current date/time." });
                    }
                }

                DateTime? startUtc = null;
                DateTime? endUtc = null;

                if (DtStartDate.HasValue)
                {
                    var localStart = DtStartDate.Value.Date;
                    startUtc = DateTime.SpecifyKind(localStart, DateTimeKind.Local).ToUniversalTime();
                }

                if (DtEndDate.HasValue)
                {
                    var localEndDayEnd = DtEndDate.Value.Date.AddDays(1).AddTicks(-1);
                    endUtc = DateTime.SpecifyKind(localEndDayEnd, DateTimeKind.Local).ToUniversalTime();
                }

                string cronToSave = (SCronExpression ?? "").Trim();
                var cronLines = cronToSave.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var line in cronLines)
                    CronExpression.Parse(line.Trim(), CronFormat.Standard);

                var extraConfig = new Dictionary<string, object?>();

                if (!string.IsNullOrWhiteSpace(weeklyDays))
                    extraConfig["weeklyDays"] = weeklyDays;

                if (!string.IsNullOrWhiteSpace(monthlyDays))
                    extraConfig["monthlyDays"] = monthlyDays;

                if (!string.IsNullOrWhiteSpace(specificDatesJson))
                    extraConfig["specificDates"] =
                        JsonSerializer.Deserialize<List<string>>(specificDatesJson);

                if (intervalCount.HasValue)
                    extraConfig["intervalCount"] = intervalCount.Value;

                string? extraJson = extraConfig.Count > 0
                    ? JsonSerializer.Serialize(extraConfig)
                    : null;

                var model = new TErpTaskAlignment
                {
                    IAlignmentId = IAlignmentId,
                    ITaskId = ITaskId,
                    IInstanceId = IInstanceId,
                    DtStartDate = startUtc,
                    DtEndDate = endUtc,
                    SCronExpression = cronToSave,
                    ProjectId = ProjectId,
                    FrequencyType = FrequencyType,
                    ExecutionTime = execTs,
                    ExtraConfigJson = extraJson
                };

                await _repo.SaveAsync(model, username);

                return Json(new { success = true, message = "Saved" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Unexpected error: " + ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged(int? taskId, int? projectId, int? instanceId,
                                         int page = 1, int pageSize = 5)
        {
            var result = await _repo.GetPagedAsync(taskId, projectId, instanceId, page, pageSize);

            var items = result.Items.Select(a => new
            {
                a.IAlignmentId,
                a.ITaskId,
                taskName = a.ITask?.STaskName ?? "",
                a.IInstanceId,
                instanceName = a.IInstance?.SServerName ?? "",
                projectName = a.Project?.ProjectName ?? "",
                dtStart = a.DtStartDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                dtEnd = a.DtEndDate?.ToLocalTime().ToString("yyyy-MM-dd"),
                cron = a.SCronExpression,
                frequencyType = a.FrequencyType,
                executionTime = a.ExecutionTime?.ToString()
            });

            return Json(new
            {
                items,
                result.TotalCount,
                result.PageNumber,
                result.PageSize
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            return Json(new { success = ok });
        }
    }
}
