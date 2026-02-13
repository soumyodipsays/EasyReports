using System;
using System.Web.Mvc;
using Dapper;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using EasyReport.Models;

namespace EasyReport.Controllers
{
    public class ProgramController : Controller
    {
        // GET: Load the Create Page
        [HttpGet]
        public ActionResult Create(int granteeId)
        {
            var model = new ProgramModel { GranteeId = granteeId };

            // Load Sites for the Dropdown
            var param = new DynamicParameters();
            param.Add("@GranteeId", granteeId);
            model.AvailableSites = DapperORM.ReturnList<SiteModel>("spSites_GetByGrantee", param).ToList();

            return View(model);
        }

        // AJAX Helper: Returns the list of schools for a specific site
        [HttpPost]
        public ActionResult GetSchoolsBySite(int siteId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@SiteId", siteId);

                // Fetch schools linked to this Site
                var schools = DapperORM.ReturnList<SchoolsModel>("spSchools_GetBySite", param).ToList();

                // Return a Partial View containing just the checkboxes
                return PartialView("_SchoolCheckboxes", schools);
            }
            catch (Exception ex)
            {
                return PartialView("_SchoolCheckboxes", new List<SchoolsModel>());
            }
        }

        // POST: Save the Program
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProgramModel model)
        {
            try
            {
                // Validate model
                if (!ModelState.IsValid)
                {
                    var param = new DynamicParameters();
                    param.Add("@GranteeId", model.GranteeId);
                    model.AvailableSites = DapperORM.ReturnList<SiteModel>("spSites_GetByGrantee", param).ToList();
                    return View(model);
                }

                // Convert array of IDs (e.g., [101, 105]) to string "101,105"
                string schoolList = model.SelectedSchoolIds != null && model.SelectedSchoolIds.Length > 0
                    ? string.Join(",", model.SelectedSchoolIds)
                    : "";

                var dbParam = new DynamicParameters();
                dbParam.Add("@Id", 0, DbType.Int32, ParameterDirection.InputOutput);
                dbParam.Add("@ProgramName", model.ProgramName);
                dbParam.Add("@StartDate", model.StartDate);
                dbParam.Add("@EndDate", model.EndDate);
                dbParam.Add("@GranteeId", model.GranteeId);
                dbParam.Add("@SelectedSchoolIds", schoolList);

                DapperORM.Execute("spProgram_Save", dbParam);

                int programId = dbParam.Get<int>("@Id");

                if (programId > 0)
                {
                    return RedirectToAction("Index", "Program", new { granteeId = model.GranteeId });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to save program.");
                    var reloadParam = new DynamicParameters();
                    reloadParam.Add("@GranteeId", model.GranteeId);
                    model.AvailableSites = DapperORM.ReturnList<SiteModel>("spSites_GetByGrantee", reloadParam).ToList();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                var reloadParam = new DynamicParameters();
                reloadParam.Add("@GranteeId", model.GranteeId);
                model.AvailableSites = DapperORM.ReturnList<SiteModel>("spSites_GetByGrantee", reloadParam).ToList();
                return View(model);
            }
        }

        // GET: Index - List all programs
        public ActionResult Index(int granteeId)
        {
            var param = new DynamicParameters();
            param.Add("@GranteeId", granteeId);
            var programs = DapperORM.ReturnList<ProgramModel>("spPrograms_GetByGrantee", param);
            return View(programs);
        }
    }
}