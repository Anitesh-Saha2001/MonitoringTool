using MonitoringTool.Models;
using Microsoft.EntityFrameworkCore;

namespace MonitoringTool.Data
{
    public class InstanceTypeRepository
    {
        private readonly AppDbContext _context;

        public InstanceTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TErpInstanceType>> GetAllAsync()
        {
            return await _context.TErpInstanceTypes
                .Where(x => x.IsActive == true)
                .OrderBy(x => x.STypeName)
                .ToListAsync();
        }

        public async Task<TErpInstanceType?> GetByIdAsync(int id)
        {
            return await _context.TErpInstanceTypes
                .FirstOrDefaultAsync(x => x.IInstanceTypeId == id && x.IsActive == true);
        }

        public async Task<bool> CreateAsync(TErpInstanceType item)
        {
            item.DtCrtdOn = DateTime.Now;
            item.IsActive = true;

            _context.TErpInstanceTypes.Add(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(TErpInstanceType item)
        {
            item.DtUpdOn = DateTime.Now;

            _context.TErpInstanceTypes.Update(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await GetByIdAsync(id);
            if (item == null) return false;

            item.IsActive = false;
            item.DtUpdOn = DateTime.Now;

            _context.TErpInstanceTypes.Update(item);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
