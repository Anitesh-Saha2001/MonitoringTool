using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;
using Cronos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;

namespace MonitoringTool.Data
{
    public class TaskAlignmentRepository
    {
        private readonly AppDbContext _db;
        private const int MAX_OCCURRENCES = 200; // safe upper bound

        public TaskAlignmentRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<TErpTaskAlignment>> GetByTaskIdAsync(int taskId)
        {
            return await _db.TErpTaskAlignments
                .AsNoTracking()
                .Include(a => a.IInstance)
                .Include(a => a.Project)
                .Where(a => a.ITaskId == taskId)
                .OrderByDescending(a => a.DtCrtdOn)
                .ToListAsync();
        }

        public async Task<List<TErpTaskAlignment>> GetAllAsync()
        {
            return await _db.TErpTaskAlignments
                .AsNoTracking()
                .Include(a => a.ITask)
                .Include(a => a.IInstance)
                .Include(a => a.Project)
                .OrderByDescending(a => a.DtCrtdOn)
                .ToListAsync();
        }

        public async Task<TErpTaskAlignment?> GetByIdAsync(int id)
        {
            return await _db.TErpTaskAlignments
                .Include(a => a.IInstance)
                .Include(a => a.Project)
                .Include(a => a.TErpTaskLogs)
                .FirstOrDefaultAsync(a => a.IAlignmentId == id);
        }

        public async Task<int> CreateAsync(TErpTaskAlignment item)
        {
            item.DtCrtdOn = DateTime.UtcNow;
            _db.TErpTaskAlignments.Add(item);
            await _db.SaveChangesAsync();
            return item.IAlignmentId;
        }

        public async Task<bool> UpdateAsync(TErpTaskAlignment item)
        {
            var existing = await _db.TErpTaskAlignments.FindAsync(item.IAlignmentId);
            if (existing == null) return false;

            existing.ITaskId = item.ITaskId;
            existing.IInstanceId = item.IInstanceId;
            existing.DtStartDate = item.DtStartDate;
            existing.DtEndDate = item.DtEndDate;
            existing.SCronExpression = item.SCronExpression;
            existing.ProjectId = item.ProjectId;

            existing.FrequencyType = item.FrequencyType;
            existing.ExecutionTime = item.ExecutionTime;
            existing.ExtraConfigJson = item.ExtraConfigJson;

            existing.SUpdBy = item.SUpdBy;
            existing.DtUpdOn = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.TErpTaskAlignments.FindAsync(id);
            if (e == null) return false;

            // delete associated logs too
            var logs = _db.TErpTaskLogs.Where(l => l.IAlignmentId == id);
            _db.TErpTaskLogs.RemoveRange(logs);

            _db.TErpTaskAlignments.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Save (create or update) alignment. On create it will create scheduled logs;
        /// on update it removes future logs and regenerates schedule.
        /// </summary>
        public async Task SaveAsync(TErpTaskAlignment item, string username)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (string.IsNullOrWhiteSpace(username)) username = "system";

            if (item.IAlignmentId == 0)
            {
                // create and then generate logs
                item.SCrtdBy = username;
                item.DtCrtdOn = DateTime.UtcNow;
                await CreateAsync(item);

                await GenerateAndSaveLogsForAlignment(item, username);
            }
            else
            {
                // update fields first
                item.SUpdBy = username;
                item.DtUpdOn = DateTime.UtcNow;
                var ok = await UpdateAsync(item);
                if (!ok) throw new InvalidOperationException("Alignment not found for update");

                // remove future logs and regenerate
                await RemoveFutureLogs(item.IAlignmentId);
                await GenerateAndSaveLogsForAlignment(item, username);
            }
        }

        private async Task RemoveFutureLogs(int alignmentId)
        {
            var now = DateTime.UtcNow;
            var future = await _db.TErpTaskLogs
                .Where(l => l.IAlignmentId == alignmentId && (l.DtLogDate ?? l.DtCrtdOn) >= now)
                .ToListAsync();

            if (future.Any())
            {
                _db.TErpTaskLogs.RemoveRange(future);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<PagedResult<TErpTaskAlignment>> GetPagedAsync(
            int? taskId, int? projectId, int? instanceId,
            int page, int pageSize)
        {
            var query = _db.TErpTaskAlignments
                .AsNoTracking()
                .Include(a => a.ITask)
                .Include(a => a.IInstance)
                .Include(a => a.Project)
                .AsQueryable();

            if (taskId.HasValue && taskId > 0)
                query = query.Where(a => a.ITaskId == taskId);

            if (projectId.HasValue && projectId > 0)
                query = query.Where(a => a.ProjectId == projectId);

            if (instanceId.HasValue && instanceId > 0)
                query = query.Where(a => a.IInstanceId == instanceId);

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(a => a.DtCrtdOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<TErpTaskAlignment>
            {
                Items = items,
                TotalCount = total,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Generate occurrences using Cronos library and create pending TErpTaskLog rows.
        /// SCronExpression may contain multiple lines (for SpecificDates).
        /// Generation window is based on stored UTC DtStartDate/DtEndDate.
        /// We pass UTC windows to Cronos (it requires UTC kind).
        /// We only persist future occurrences (>= DateTime.UtcNow).
        /// </summary>
        private async Task GenerateAndSaveLogsForAlignment(TErpTaskAlignment item, string username)
        {
            if (item == null) return;

            if (string.IsNullOrWhiteSpace(item.SCronExpression))
            {
                // nothing to generate
                return;
            }

            // SCronExpression may contain multiple lines (e.g. specific dates)
            var cronLines = item.SCronExpression
                                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .Where(s => s.Length > 0)
                                .ToList();

            // Determine generation window (use stored UTC values)
            // item.DtStartDate and DtEndDate are expected to be UTC if saved by controller above.
            DateTime windowStartUtc;
            if (item.DtStartDate.HasValue)
            {
                // Use provided start (already UTC); keep as-is.
                windowStartUtc = DateTime.SpecifyKind(item.DtStartDate.Value, DateTimeKind.Utc);
            }
            else
            {
                // default to now (UTC)
                windowStartUtc = DateTime.UtcNow;
            }

            DateTime windowEndUtc;
            if (item.DtEndDate.HasValue)
            {
                // item.DtEndDate stored as UTC end-of-day
                windowEndUtc = DateTime.SpecifyKind(item.DtEndDate.Value, DateTimeKind.Utc);
            }
            else
            {
                // safe horizon: 30 days after windowStart
                windowEndUtc = windowStartUtc.AddDays(30);
            }

            var logsToAdd = new List<TErpTaskLog>();

            foreach (var cronExpr in cronLines)
            {
                CronExpression? expression = null;
                try
                {
                    expression = CronExpression.Parse(cronExpr, CronFormat.Standard);
                }
                catch
                {
                    // ignore invalid cron line (controller validated earlier)
                    continue;
                }

                // Get occurrences in the UTC window. Cronos GetOccurrences expects UTC if you pass UTC times.
                var occurrences = expression.GetOccurrences(windowStartUtc, windowEndUtc, fromInclusive: true)
                                            .Take(MAX_OCCURRENCES)
                                            .ToList();

                foreach (var occ in occurrences)
                {
                    // Cronos returns DateTime (often Unspecified) — treat it as UTC because we passed UTC window.
                    var occUtc = DateTime.SpecifyKind(occ, DateTimeKind.Utc);

                    // Only create logs for occurrences at or after now (future or present)
                    if (occUtc < DateTime.UtcNow) continue;

                    // Occurrence must be within window (defensive)
                    if (occUtc < windowStartUtc || occUtc > windowEndUtc) continue;

                    var log = new TErpTaskLog
                    {
                        IAlignmentId = item.IAlignmentId,
                        IStatus = TaskLogStatus.Pending,
                        SPreStatus = "",
                        SPostStatus = "",
                        SCrtdBy = username,
                        DtCrtdOn = DateTime.UtcNow,
                        DtLogDate = occUtc
                    };
                    logsToAdd.Add(log);
                }
            }

            if (logsToAdd.Any())
            {
                _db.TErpTaskLogs.AddRange(logsToAdd);
                await _db.SaveChangesAsync();
            }
        }
    }
}
