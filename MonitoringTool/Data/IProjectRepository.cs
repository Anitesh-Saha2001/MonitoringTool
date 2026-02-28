// Data/IProjectRepository.cs
using MonitoringTool.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoringTool.Data
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task<int> AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
    }
}
