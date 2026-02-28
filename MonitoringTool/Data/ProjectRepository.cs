// Data/ProjectRepository.cs
using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoringTool.Data
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _db;

        public ProjectRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<int> AddAsync(Project project)
        {
            if (project == null) throw new ArgumentNullException(nameof(project));

            project.DtCrtdOn = project.DtCrtdOn ?? DateTime.UtcNow;
            _db.Projects.Add(project);
            await _db.SaveChangesAsync();
            return project.ProjectId;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Projects.FindAsync(id);
            if (entity == null) return;
            _db.Projects.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        { 
           return await _db.Projects.AnyAsync(p => p.ProjectId == id);
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _db.Projects
                .Include(p => p.Members)           
                    .ThenInclude(m => m.User)       
                .AsNoTracking()
                .OrderByDescending(p => p.DtCrtdOn)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _db.Projects
                .Include(p => p.Members)
                    .ThenInclude(m => m.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectId == id);
        }


        public async Task UpdateAsync(Project updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));

            var existing = await _db.Projects.FindAsync(updated.ProjectId);
            if (existing == null) return;

            existing.ProjectName = updated.ProjectName;
            existing.Description = updated.Description;
            existing.IsActive = updated.IsActive;

            existing.SUpdBy = updated.SUpdBy;
            existing.DtUpdOn = updated.DtUpdOn;

            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            return await _db.Projects
                .Where(p => p.IsActive == true)
                .OrderBy(p => p.ProjectName)
                .ToListAsync();
        }

    }
}
