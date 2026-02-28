using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;

namespace MonitoringTool.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TaskTypeController : Controller
    {
        private readonly TaskTypeRepository _repo;

        public TaskTypeController(TaskTypeRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Workflow(int? instanceId, int? instanceTypeId)
        {
            ViewBag.InstanceId = instanceId;
            ViewBag.InstanceTypeId = instanceTypeId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Json(list.Select(x => new {
                id = x.ITaskTypeId,
                name = x.STypeName,
                desc = x.SDescription,
                createdOn = x.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm"),
                createdBy = x.SCrtdBy,
                updatedBy = x.SUpdBy
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return Json(null);

            return Json(new
            {
                id = item.ITaskTypeId,
                name = item.STypeName,
                desc = item.SDescription,
                createdOn = item.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm"),
                createdBy = item.SCrtdBy,
                updatedBy = item.SUpdBy
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateAjax(string name, string desc)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Json(new { success = false, message = "Type Name required" });

            var model = new TErpTaskType
            {
                STypeName = name,
                SDescription = desc,
                DtCrtdOn = DateTime.Now,
                IsActive = true
            };

            await _repo.CreateAsync(model);
            return Json(new { success = true, message = "Task Type added" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAjax(int id, string name, string desc)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null)
                return Json(new { success = false, message = "Not found" });

            item.STypeName = name;
            item.SDescription = desc;

            await _repo.UpdateAsync(item);
            return Json(new { success = true, message = "Updated" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var result = await _repo.DeleteAsync(id);
            return Json(new { success = result, message = result ? "Deleted" : "Not found" });
        }
    }
}
