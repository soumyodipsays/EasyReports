using Dapper;
using EasyReport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EasyReport.Controllers
{
    public class SiteController : Controller
    {
        // GET: Site
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Save(int granteeId)
        {
            var model = new SiteModel { GranteeId = granteeId };
            ViewBag.SiteTypes = new SelectList(
                DapperORM.ReturnList<SiteTypeModel>("SiteTypes_GetAll", null),
                "Id",
                "TypeName"
            );
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SiteModel ste)
        {
            DynamicParameters param = new DynamicParameters();
            if (ste.Id > 0)
            {
                param.Add("@Id", ste.Id);
            }
            else
            {
                param.Add("@Id", 0);
            }
            param.Add("@SiteName", ste.SiteName);
            param.Add("@StreetAddress", ste.StreetAddress);
            param.Add("@City", ste.City);
            param.Add("@State", ste.State);
            param.Add("@Zip", ste.Zip);
            param.Add("@SiteTypeId", ste.SiteTypeId);
            param.Add("@GranteeId", ste.GranteeId);

            int row = DapperORM.Execute("Site_Save", param);
            if (row > 0)
            {
                return RedirectToAction("Home", "Grantee", new { id = ste.GranteeId });
            }
            else
            {
                // No rows affected — surface a helpful error
                ModelState.AddModelError("", "No rows were affected. Verify the stored procedure and parameter mapping.");
                // Repopulate ViewBag for the dropdown on error
                ViewBag.SiteTypes = new SelectList(
                    DapperORM.ReturnList<SiteTypeModel>("SiteTypes_GetAll", null),
                    "Id",
                    "TypeName"
                );
                return RedirectToAction("Home", "Grantee", new {id = ste.GranteeId});
            }
        }
        
    }
}