using Microsoft.EntityFrameworkCore;
using MonitoringTool.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoringTool.Data
{
    public class ProjectMemberRepository
    {
        private readonly AppDbContext _db;

        public ProjectMemberRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ProjectMember>> GetMembersByProjectAsync(int projectId)
        {
            return await _db.ProjectMembers
                .Include(pm => pm.User)
                .Where(pm => pm.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<List<string>> GetMemberUserIdsAsync(int projectId)
        {
            return await _db.ProjectMembers
                .Where(pm => pm.ProjectId == projectId)
                .Select(pm => pm.UserId)
                .ToListAsync();
        }

        public async Task SaveMembersAsync(int projectId, IEnumerable<string> userIds, string? addedBy)
        {
            var newList = (userIds ?? Enumerable.Empty<string>()).Distinct().ToList();
            var existing = await _db.ProjectMembers.Where(pm => pm.ProjectId == projectId).ToListAsync();
            var toRemove = existing.Where(e => !newList.Contains(e.UserId)).ToList();

            if (toRemove.Any())
            {
                _db.ProjectMembers.RemoveRange(toRemove);
            }

            var existingUserIds = existing.Select(e => e.UserId).ToHashSet();
            var toAdd = newList.Where(u => !existingUserIds.Contains(u))
                               .Select(u => new ProjectMember
                               {
                                   ProjectId = projectId,
                                   UserId = u,
                                   DtCrtdOn = System.DateTime.UtcNow,
                                   SCrtdBy = addedBy
                               }).ToList();

            if (toAdd.Any())
                await _db.ProjectMembers.AddRangeAsync(toAdd);

            await _db.SaveChangesAsync();
        }

        public async Task RemoveMemberByIdAsync(int memberId)
        {
            var m = await _db.ProjectMembers.FindAsync(memberId);
            if (m == null) return;
            _db.ProjectMembers.Remove(m);
            await _db.SaveChangesAsync();
        }
    }
}
