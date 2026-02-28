using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;
using MonitoringTool.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MonitoringTool.Data
{
    public class DashboardRepository
    {
        private readonly AppDbContext _db;

        public DashboardRepository(AppDbContext db)
        {
            _db = db;
        }

        public DashboardViewModel GetPendingTasks(
            int? taskId, int? projectId, int? status, string? dateFilter,
            int pageNumber, int pageSize,
            int? sortCol = 1, string sortDir = "asc")
        {
            var nowDate = DateTime.Today;
            var missedLogs = _db.TErpTaskLogs
                .Where(l => l.IStatus == TaskLogStatus.Pending &&
                            (l.DtLogDate ?? l.DtCrtdOn).Value.Date < nowDate)
                .ToList();

            if (missedLogs.Any())
            {
                foreach (var log in missedLogs)
                    log.IStatus = TaskLogStatus.Missed;

                _db.SaveChanges();
            }

            var logQuery = _db.TErpTaskLogs
                .AsNoTracking()
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.ITask)
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.IInstance)
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.Project)
                .Where(l => l.IAlignment != null);

            var q = logQuery.Select(l => new
            {
                Log = l,
                Alignment = l.IAlignment,
                Task = l.IAlignment.ITask,
                Project = l.IAlignment.Project,
                Instance = l.IAlignment.IInstance,

                Status = l.IStatus ?? TaskLogStatus.Pending,
                LogDate = l.DtLogDate ?? l.DtCrtdOn,
                Pre = l.SPreStatus,
                Post = l.SPostStatus
            });

            q = q.Where(x => x.Status != TaskLogStatus.Completed);

            if (taskId.HasValue && taskId.Value > 0)
                q = q.Where(x => x.Alignment.ITaskId == taskId.Value);

            if (projectId.HasValue && projectId.Value > 0)
                q = q.Where(x => x.Alignment.ProjectId == projectId.Value);

            if (dateFilter == "today")
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);
                q = q.Where(x => x.LogDate >= today && x.LogDate < tomorrow);
            }

            var computed = q.Select(x => new
            {
                x.Log,
                x.Alignment,
                x.Task,
                x.Project,
                x.Instance,
                x.Pre,
                x.Post,
                x.LogDate,

                OriginalStatus = x.Status,
                ComputedStatus =
                    (x.Status == TaskLogStatus.Pending &&
                     x.LogDate.Value.Date < DateTime.Today)
                    ? TaskLogStatus.Missed
                    : x.Status
            });

            if (status.HasValue)
                computed = computed.Where(x => x.ComputedStatus == status.Value);

            int totalRecords = computed.Count();

            computed = sortCol switch
            {
                2 => (sortDir == "desc" ? computed.OrderByDescending(x => x.ComputedStatus)
                                        : computed.OrderBy(x => x.ComputedStatus)),
                3 => (sortDir == "desc" ? computed.OrderByDescending(x => x.LogDate)
                                        : computed.OrderBy(x => x.LogDate)),
                _ => (sortDir == "desc" ? computed.OrderByDescending(x => x.Task.STaskName)
                                        : computed.OrderBy(x => x.Task.STaskName)),
            };

            var pageRows = computed
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var allLogs = logQuery.ToList();

            int totalPending = allLogs.Count(l => l.IStatus == TaskLogStatus.Pending);
            int todaysPending = allLogs.Count(l =>
                l.IStatus == TaskLogStatus.Pending &&
                (l.DtLogDate ?? l.DtCrtdOn).Value.Date == DateTime.Today);

            int missed = allLogs.Count(l => l.IStatus == TaskLogStatus.Missed);


            int inProgress = allLogs.Count(l => l.IStatus == TaskLogStatus.InProgress);

            var vm = new DashboardViewModel
            {
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                TotalPendingTasks = totalPending,
                TodaysPendingTasks = todaysPending,
                MissedPendingTasks = missed,
                TotalInProgressTasks = inProgress,
                TaskList = new List<DashboardTaskItem>()
            };

            foreach (var r in pageRows)
            {
                int statusCode = r.ComputedStatus;
                string statusText = statusCode switch
                {
                    TaskLogStatus.Pending => "Pending",
                    TaskLogStatus.InProgress => "In Progress",
                    TaskLogStatus.Completed => "Completed",
                    TaskLogStatus.Missed => "Missed",
                    _ => "Unknown"
                };

                var freq = CronHumanizer.Humanize(
                    r.Alignment.SCronExpression,
                    r.Alignment.FrequencyType,
                    r.Alignment.ExtraConfigJson,
                    r.Alignment.ExecutionTime
                );

                vm.TaskList.Add(new DashboardTaskItem
                {
                    AlignmentId = r.Alignment.IAlignmentId,
                    TaskID = r.Alignment.ITaskId ?? 0,
                    TaskName = r.Task.STaskName,
                    TaskDescription = r.Task.STaskDescription,
                    InstanceName = r.Instance?.SServerName ?? "",
                    ProjectName = r.Project?.ProjectName ?? "",
                    Status = statusText,
                    StatusCode = statusCode,
                    PreStatus = r.Pre ?? "",
                    PostStatus = r.Post ?? "",
                    Frequency = freq ?? "",
                    LastChecked = r.LogDate?.ToLocalTime()

                });
            }

            return vm;
        }
    }
}
