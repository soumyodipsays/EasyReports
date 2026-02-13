using Dapper;
using EasyReport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace EasyReport.Controllers
{
    public class GranteeController : Controller
    {
        // GET: Grantee
        public ActionResult Index()
        {
            return View(DapperORM.ReturnList<GranteeModel>("GranteeViewAll", null));
        }
        [HttpGet]
        public ActionResult Save()
        {
            var model = new GranteeModel();
            ViewBag.GranteeTypes = new SelectList(
                   DapperORM.ReturnList<GranteeTypeModel>("GranteeTypes_GetAll", null),
                   "Id",       // value field
                   "TypeName"  // text field
               );
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(GranteeModel grn)
        {
            DynamicParameters param  = new DynamicParameters();
            if (grn.Id> 0)
            {
                param.Add("@Id", grn.Id);
            }
            else
            {
                param.Add("@Id", 0);
            }
            param.Add("@GranteeName", grn.GranteeName);
            param.Add("@StreetAddress", grn.StreetAddress);
            param.Add("@City", grn.City);
            param.Add("@State", grn.State);
            param.Add("@Zip", grn.Zip);
            param.Add("@GranteeTypeId", grn.GranteeTypeId);

            int row = DapperORM.Execute("Grantee_Save", param);
            if (row > 0)
            {
                return RedirectToAction("Index");
            }
            else
            {
                // No rows affected — surface a helpful error
                //ModelState.AddModelError("", "No rows were affected. Verify the stored procedure and parameter mapping.");
                // Repopulate ViewBag for the dropdown on error
                ViewBag.GranteeTypes = new SelectList(
                    DapperORM.ReturnList<GranteeTypeModel>("GranteeTypes_GetAll", null),
                    "Id",
                    "TypeName"
                );
                return RedirectToAction("Index");
            }
        }
        public ActionResult Home(int id)
        {
            var param = new DynamicParameters();
            param.Add("@Id", id);
            var model = DapperORM.MultipleReturnList<GranteeModel>("Grantee_GetWithSites", param, (grid) =>
            {
                var grantee = grid.Read<GranteeModel>().FirstOrDefault();
                if (grantee != null)
                {
                    grantee.Sites = grid.Read<SiteModel>().ToList();
                }
                return grantee;
            });
            return View(model);
        }

        public ActionResult Grantee_Home(int id)
        {
            var param = new GranteeModel();
            param.Id = id;
            return View(param);
        }
        public ActionResult Grantee_School(int id)
        {
            var param = new DynamicParameters();
            param.Add("@Id", id);
            var model = DapperORM.MultipleReturnList<GranteeModel>("Grantee_GetWithSites", param, (grid) =>
            {
                var grantee = grid.Read<GranteeModel>().FirstOrDefault();
                if (grantee != null)
                {
                    grantee.Sites = grid.Read<SiteModel>().ToList();
                }
                return grantee;
            });
            return View(model);
        }

    }
}