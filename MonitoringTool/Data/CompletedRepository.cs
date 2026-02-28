using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;
using MonitoringTool.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MonitoringTool.Data
{
    public class CompletedRepository
    {
        private readonly AppDbContext _db;

        public CompletedRepository(AppDbContext db)
        {
            _db = db;
        }

        public CompletedTasksViewModel GetCompletedTasks(
            int? taskId,
            int? projectId,
            int pageNumber = 1,
            int pageSize = 5)
        {
            // Base query: READ FROM LOGS, not alignments
            var logsQ = _db.TErpTaskLogs
                .AsNoTracking()
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.ITask)
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.Project)
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.IInstance)
                .Where(l => l.IAlignment != null &&
                            l.IStatus == TaskLogStatus.Completed);   // ONLY completed logs

            // Apply filters
            if (taskId.HasValue && taskId.Value > 0)
                logsQ = logsQ.Where(l => l.IAlignment.ITaskId == taskId.Value);

            if (projectId.HasValue && projectId.Value > 0)
                logsQ = logsQ.Where(l => l.IAlignment.ProjectId == projectId.Value);

            // Count
            int totalRecords = logsQ.Count();

            var rows = logsQ
                .OrderByDescending(l => l.DtLogDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var vm = new CompletedTasksViewModel
            {
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                TotalCompletedTasks = totalRecords,
                TaskList = new List<CompletedTaskItem>()
            };

            foreach (var log in rows)
            {
                var alignment = log.IAlignment;
                var task = alignment.ITask;

                var freqLabel = CronHumanizer.Humanize(
                    alignment.SCronExpression,
                    alignment.FrequencyType,
                    alignment.ExtraConfigJson,
                    alignment.ExecutionTime);

                vm.TaskList.Add(new CompletedTaskItem
                {
                    TaskID = task.ITaskId,
                    TaskName = task.STaskName,
                    TaskDescription = task.STaskDescription,
                    Status = "Completed",
                    PreStatus = log.SPreStatus ?? "",
                    PostStatus = log.SPostStatus ?? "",
                    Frequency = freqLabel ?? "Schedule"
                });
            }

            return vm;
        }
    }
}
