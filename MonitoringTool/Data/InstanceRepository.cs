using Microsoft.EntityFrameworkCore;
using MonitoringTool.Data;
using MonitoringTool.Models;

namespace MonitoringTool.Data
{
    public class InstanceRepository
    {
        private readonly AppDbContext _context;

        public InstanceRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all instances for a given instanceTypeId (if null -> all)
        public async Task<List<TErpInstance>> GetAllAsync(int? instanceTypeId = null)
        {
            var q = _context.TErpInstances
                .AsNoTracking()
                .Where(x => x.IsActive == true);

            if (instanceTypeId.HasValue)
                q = q.Where(x => x.IInstanceTypeId == instanceTypeId.Value);

            return await q.OrderBy(x => x.SServerName).ToListAsync();
        }

        public async Task<List<TErpInstance>> GetAllByInstanceTypeAsync(int instanceTypeId)
        {
            return await _context.TErpInstances
                .Where(x => x.IsActive == true && x.IInstanceTypeId == instanceTypeId)
                .OrderBy(x => x.SServerName)
                .ToListAsync();
        }

        public async Task<TErpInstance?> GetByIdAsync(int id)
        {
            return await _context.TErpInstances
               .FirstOrDefaultAsync(x => x.IInstanceId == id && x.IsActive == true);
        }


        public async Task<bool> CreateAsync(TErpInstance item)
        {
            item.DtCrtdOn = DateTime.Now;
            item.IsActive = true;

            _context.TErpInstances.Add(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(TErpInstance item)
        {
            item.DtUpdOn = DateTime.Now;

            _context.TErpInstances.Update(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.TErpInstances.FirstOrDefaultAsync(x => x.IInstanceId == id && x.IsActive == true);
            if (item == null) return false;

            item.IsActive = false;
            item.DtUpdOn = DateTime.Now;

            _context.TErpInstances.Update(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
