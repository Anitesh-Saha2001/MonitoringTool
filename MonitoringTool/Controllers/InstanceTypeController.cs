using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MonitoringTool.Data;
using MonitoringTool.Models;

namespace MonitoringTool.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InstanceTypeController : Controller
    {
        private readonly InstanceTypeRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;

        public InstanceTypeController(
            InstanceTypeRepository repo,
            UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();

            return Json(list.Select(x => new {
                iInstanceTypeId = x.IInstanceTypeId,
                sTypeName = x.STypeName,
                sDescription = x.SDescription,
                dtCrtdOn = x.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm")
            }));
        }


        [HttpPost]
        public async Task<IActionResult> CreateAjax(string STypeName, string SDescription)
        {
            if (string.IsNullOrWhiteSpace(STypeName))
                return Json(new { success = false, message = "Name required" });

            var username = User.Identity?.Name; 

            var model = new TErpInstanceType
            {
                STypeName = STypeName,
                SDescription = SDescription,
                IsActive = true,
                DtCrtdOn = DateTime.Now,
                SCrtdBy = username   
            };

            await _repo.CreateAsync(model);

            return Json(new { success = true, message = "Added successfully" });
        }


        [HttpGet]
        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null)
                return Json(null);

            return Json(new
            {
                iInstanceTypeId = item.IInstanceTypeId,
                sTypeName = item.STypeName,
                sDescription = item.SDescription,
                dtCrtdOn = item.DtCrtdOn?.ToString("yyyy-MM-dd HH:mm")
            });
        }


        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> UpdateAjax(int IInstanceTypeId, string STypeName, string SDescription)
        {
            var item = await _repo.GetByIdAsync(IInstanceTypeId);
            if (item == null)
                return Json(new { success = false, message = "Not found!" });

            var username = User.Identity?.Name;  

            item.STypeName = STypeName;
            item.SDescription = SDescription;
            item.SUpdBy = username;              

            await _repo.UpdateAsync(item);

            return Json(new { success = true, message = "Updated Successfully!" });
        }



        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var result = await _repo.DeleteAsync(id);

            return Json(new {
                success = result,
                message = result ? "Deleted" : "Not found"
            });
        }

    }
}
