using Microsoft.EntityFrameworkCore;
using MonitoringTool.Data;
using MonitoringTool.Models;

namespace MonitoringTool.Data
{
    public class TaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TErpTask>> GetAllAsync(int taskTypeId)
        {
            return await _context.TErpTasks
                .Where(t => t.IsActive == true && t.ITaskTypeId == taskTypeId)
                .OrderBy(t => t.STaskName)
                .ToListAsync();
        }

        public async Task<TErpTask?> GetByIdAsync(int id)
        {
            return await _context.TErpTasks
                .FirstOrDefaultAsync(t => t.ITaskId == id && t.IsActive == true);
        }

        public async Task<bool> CreateAsync(TErpTask task)
        {
            task.DtCrtdOn = DateTime.Now;
            task.IsActive = true;

            _context.TErpTasks.Add(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(TErpTask task)
        {
            task.DtUpdOn = DateTime.Now;
            _context.TErpTasks.Update(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task == null) return false;

            task.IsActive = false;
            task.DtUpdOn = DateTime.Now;

            _context.TErpTasks.Update(task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
