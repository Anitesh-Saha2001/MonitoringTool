using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;

namespace MonitoringTool.Data
{
    public class TaskTypeRepository
    {
        private readonly AppDbContext _context;

        public TaskTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TErpTaskType>> GetAllAsync()
        {
            return await _context.TErpTaskTypes
                .Where(x => x.IsActive == true)
                .OrderBy(x => x.STypeName)
                .ToListAsync();
        }

        public async Task<TErpTaskType?> GetByIdAsync(int id)
        {
            return await _context.TErpTaskTypes
                .FirstOrDefaultAsync(x => x.ITaskTypeId == id && x.IsActive == true);
        }

        public async Task<bool> CreateAsync(TErpTaskType item)
        {
            item.DtCrtdOn = DateTime.Now;
            item.IsActive = true;

            _context.TErpTaskTypes.Add(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(TErpTaskType item)
        {
            item.DtUpdOn = DateTime.Now;
            _context.TErpTaskTypes.Update(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await GetByIdAsync(id);
            if (item == null) return false;

            item.IsActive = false;
            item.DtUpdOn = DateTime.Now;

            _context.TErpTaskTypes.Update(item);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
