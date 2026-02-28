using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoringTool.Data
{
    public class TaskLogsRepository
    {
        private readonly AppDbContext _context;

        public TaskLogsRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<PagedResult<TErpTaskLog>> GetFilteredAsync(int? taskId, int? projectId, int? instanceId, string? dateFilter, int page, int pageSize)
        {
            var query = _context.TErpTaskLogs
                .AsNoTracking()
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.ITask)
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.IInstance)
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.Project)
                .AsQueryable();

            // apply filters (note: alignment or its children can be null; adjust if your model guarantees it)
            if (taskId.HasValue && taskId.Value > 0)
                query = query.Where(l => l.IAlignment != null && l.IAlignment.ITaskId == taskId.Value);

            if (projectId.HasValue && projectId.Value > 0)
                query = query.Where(l => l.IAlignment != null && l.IAlignment.ProjectId == projectId.Value);

            if (instanceId.HasValue && instanceId.Value > 0)
                query = query.Where(l => l.IAlignment != null && l.IAlignment.IInstanceId == instanceId.Value);

            if (!string.IsNullOrEmpty(dateFilter) && dateFilter == "today")
            {
                var today = DateTime.UtcNow.Date;
                query = query.Where(l =>
                    l.DtLogDate.HasValue &&
                    l.DtLogDate.Value >= today &&
                    l.DtLogDate.Value < today.AddDays(1));
            }


            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(t => t.DtLogDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<TErpTaskLog>
            {
                Items = items,
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<(List<(int Id, string Name)> tasks, List<(int Id, string Name)> projects, List<(int Id, string Name)> instances)> GetFilterDataAsync()
        {
            var q = _context.TErpTaskLogs
                .AsNoTracking()
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.ITask)
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.IInstance)
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.Project)
                .Where(l => l.IAlignment != null);

            var tasks = await q
                .Where(l => l.IAlignment.ITask != null)
                .Select(l => new { id = l.IAlignment.ITask.ITaskId, name = l.IAlignment.ITask.STaskName })
                .Distinct()
                .OrderBy(x => x.name)
                .ToListAsync();

            var projects = await q
                .Where(l => l.IAlignment.Project != null)
                .Select(l => new { id = l.IAlignment.Project.ProjectId, name = l.IAlignment.Project.ProjectName })
                .Distinct()
                .OrderBy(x => x.name)
                .ToListAsync();

            var instances = await q
                .Where(l => l.IAlignment.IInstance != null)
                .Select(l => new { id = l.IAlignment.IInstance.IInstanceId, name = l.IAlignment.IInstance.SServerName })
                .Distinct()
                .OrderBy(x => x.name)
                .ToListAsync();

            return (
                tasks: tasks.Select(x => (x.id, x.name)).ToList(),
                projects: projects.Select(x => (x.id, x.name)).ToList(),
                instances: instances.Select(x => (x.id, x.name)).ToList()
            );
        }

        public async Task<TErpTaskLog?> GetByIdAsync(int id)
        {
            return await _context.TErpTaskLogs
                .Include(t => t.IAlignment)
                    .ThenInclude(a => a.Project)
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.ITask)
                .Include(l => l.IAlignment)
                    .ThenInclude(a => a.IInstance)
                .FirstOrDefaultAsync(x => x.ILogId == id);
        }

        public async Task AddAsync(TErpTaskLog log, string username)
        {
            log.DtCrtdOn = DateTime.Now;
            log.SCrtdBy = username ?? "system";
            log.DtLogDate = log.DtLogDate ?? DateTime.Now;

            _context.TErpTaskLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var log = await _context.TErpTaskLogs.FindAsync(id);
            if (log == null) return false;

            _context.TErpTaskLogs.Remove(log);
            await _context.SaveChangesAsync();
            return true;
        }

        // inside TaskLogsRepository (MonitoringTool.Data)
        public async Task<TErpTaskLog?> GetEarliestPendingLogByAlignmentAsync(int alignmentId)
        {
            return await _context.TErpTaskLogs
                .Where(l => l.IAlignmentId == alignmentId && (l.IStatus == null || l.IStatus == TaskLogStatus.Pending))
                .OrderBy(l => l.DtLogDate ?? l.DtCrtdOn)
                .FirstOrDefaultAsync();
        }

        public async Task<TErpTaskLog?> GetEarliestPendingOrMissedLogAsync(int alignmentId)
        {
            return await _context.TErpTaskLogs
                .Where(l => l.IAlignmentId == alignmentId &&
                       (l.IStatus == TaskLogStatus.Pending || l.IStatus == TaskLogStatus.Missed))
                .OrderBy(l => (l.DtLogDate ?? l.DtCrtdOn))
                .FirstOrDefaultAsync();
        }


        // optional update method (or you can update + SaveChanges in controller)
        public async Task UpdateAsync(TErpTaskLog log)
        {
            _context.TErpTaskLogs.Update(log);
            await _context.SaveChangesAsync();
        }

    }

    // small helper pager DTO
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
