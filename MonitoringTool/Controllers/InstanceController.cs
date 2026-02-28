using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;

namespace MonitoringTool.Controllers
{
    public class InstanceController : Controller
    {
        private readonly InstanceRepository _repo;
        private readonly InstanceTypeRepository _instanceTypeRepo;

        public InstanceController(InstanceRepository repo, InstanceTypeRepository instanceTypeRepo)
        {
            _repo = repo;
            _instanceTypeRepo = instanceTypeRepo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Workflow(int? instanceTypeId = null)
        {
            ViewBag.InstanceTypeId = instanceTypeId;  
            ViewData["SelectedInstanceTypeId"] = instanceTypeId;
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetAll(int? instanceTypeId)
        {
            var list = await _repo.GetAllAsync(instanceTypeId);

            return Json(list.Select(x => new {
                iInstanceId = x.IInstanceId,
                sServerName = x.SServerName,
                iInstanceTypeId = x.IInstanceTypeId,
                dtCrtdOn = x.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm"),
                createdBy = x.SCrtdBy,
                updatedBy = x.SUpdBy
            }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAjax(string sServerName, int instanceTypeId)
        {
            if (string.IsNullOrWhiteSpace(sServerName))
                return Json(new { success = false, message = "Server name required" });

            var model = new TErpInstance
            {
                SServerName = sServerName,
                IInstanceTypeId = instanceTypeId,
                IsActive = true,
                DtCrtdOn = DateTime.Now
            };

            try
            {
                await _repo.CreateAsync(model);
                return Json(new { success = true, message = "Instance added" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return Json(null);

            return Json(new
            {
                iInstanceId = item.IInstanceId,
                sServerName = item.SServerName,
                iInstanceTypeId = item.IInstanceTypeId,
                dtCrtdOn = item.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm"),
                createdBy = item.SCrtdBy,
                updatedBy = item.SUpdBy
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAjax(int iInstanceId, string sServerName)
        {
            var item = await _repo.GetByIdAsync(iInstanceId);
            if (item == null)
                return Json(new { success = false, message = "Not found" });

            item.SServerName = sServerName;
            await _repo.UpdateAsync(item);

            return Json(new { success = true, message = "Updated" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var result = await _repo.DeleteAsync(id);

            return Json(new
            {
                success = result,
                message = result ? "Deleted" : "Not found"
            });
        }
    }
}
