using Dapper;
using EasyReport.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace EasyReport.Controllers
{
    public class SchoolController : Controller
    {
        // GET: School
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Home(int id)
        {
            ViewBag.GranteeId = id;
            return View(DapperORM.ReturnList<SchoolsModel>("Get_Schools", new DynamicParameters(new { GranteeId = id })));
        }

        [HttpGet]
        public ActionResult Save(int GranteeId)
        {
            var model = new SchoolsModel() { GranteeId = GranteeId };

            ViewBag.SchoolTypes = new SelectList(
                DapperORM.ReturnList<SchoolTypeModel>("SchoolTypes_GetAll", null),
                "Id",       // value field
                "TypeName"  // text field
            );
            model.AvailableGrades = DapperORM.ReturnList<GradeModel>("Grades_GetAll").ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SchoolsModel school)
        {
            var param = new DynamicParameters();

            // ✅ OUTPUT parameter must be added BEFORE execution
            param.Add(
                "@Id",
                school.Id, // 0 for insert, >0 for update
                DbType.Int32,
                ParameterDirection.InputOutput
            );

            param.Add("@SchoolName", school.SchoolName);
            param.Add("@District", school.District);
            param.Add("@Zip", school.Zip);
            param.Add("@SchoolTypeId", school.SchoolTypeId);
            param.Add("@GranteeId", school.GranteeId);

            var gradeCsv = school.SelectedGradeIds != null
                ? string.Join(",", school.SelectedGradeIds)
                : "";

            param.Add("@GradeList", gradeCsv);

            // Execute SP
            DapperORM.Execute("spSchool_Save", param);

            // ✅ Read OUTPUT Id AFTER execution
            school.Id = param.Get<int>("@Id");

            if (school.Id > 0)
            {
                return RedirectToAction("Home", "Grantee", new { id = school.GranteeId });
            }

            // Error path
            ModelState.AddModelError("", "Failed to save school.");

            ViewBag.SchoolTypes = new SelectList(
                DapperORM.ReturnList<SchoolTypeModel>("SchoolTypes_GetAll"),
                "Id",
                "TypeName"
            );

            return RedirectToAction("Home","Schools");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var schools = DapperORM.ReturnList<SchoolsModel>("School_GetById", new DynamicParameters(new { Id = id }));
            var model = schools.FirstOrDefault();
            if (model == null)
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var model = DapperORM.ReturnList<SchoolsModel>("School_GetById", new DynamicParameters(new { Id = id })).FirstOrDefault();

            if (model == null) return HttpNotFound();

            var types = DapperORM.ReturnList<SchoolTypeModel>("SchoolTypes_GetAll");
            ViewBag.SchoolTypes = new SelectList(types, "Id", "TypeName", model.SchoolTypeId);

            model.AvailableGrades = DapperORM.ReturnList<GradeModel>("Grades_GetAll").ToList();

            if (!string.IsNullOrEmpty(model.SelectedGradeIdsString))
            {
                model.SelectedGradeIds = model.SelectedGradeIdsString
                                              .Split(',')
                                              .Select(int.Parse)
                                              .ToArray();
            }

            return View(model);
        }

        public ActionResult LinkWithSite(int id)
        {
            var param = new DynamicParameters();
            param.Add("@GranteeId", id);

            var model = DapperORM.MultipleReturnList(
                "spSiteAndSchools_ByGranteeId",
                param,
                map =>
                {
                    var schools = map.Read<SchoolsModel>().ToList();
                    var sites = map.Read<SiteModel>().ToList();

                    return new SiteSchoolLinkModel
                    {
                        schools = schools,
                        sites = sites,
                        GranteeId = id
                    };
                }) ?? new SiteSchoolLinkModel
                {
                    GranteeId = id,
                    schools = new List<SchoolsModel>(),
                    sites = new List<SiteModel>()
                };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveSchoolSiteLink(int SchoolId, int SiteId, int GranteeId)
        {
            var param = new DynamicParameters();
            param.Add("@SchoolId", SchoolId);
            param.Add("@SiteId", SiteId);

            DapperORM.Execute("spSchool_LinkToSite", param);

            return RedirectToAction("LinkWithSite", new { id = GranteeId });
        }

        public ActionResult Delete(int id, int GranteeId)
        {
            var param = new DynamicParameters();
            param.Add("@Id", id);
            DapperORM.Execute("sp_DeleteSchoolById", param);
            return RedirectToAction("Home", "School", new { id = GranteeId });
        }
    }
}
