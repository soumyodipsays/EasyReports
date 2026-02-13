using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace EasyReport.Models
{
    public class SchoolsModel
    {
        public int Id { get; set; }

        [Display(Name = "School Name")]
        public string SchoolName { get; set; }
        public string District { get; set; }
        public string Zip { get; set; }
        public int GranteeId { get; set; }

        // --- DROPDOWN INFO ---
        public int SchoolTypeId { get; set; }
        public string SchoolTypeName { get; set; }

        // --- CHECKBOX INFO ---

        // 1. For Display (e.g. "1, 2, 5") - Used in Details View
        public string GradesServed { get; set; }

        // 2. For Saving - The array of IDs user selects
        public int[] SelectedGradeIds { get; set; }

        // 3. For Loading Edit Mode - The "Bridge" Property
        // Dapper puts the raw "1,2,5" string here.
        // You generally don't show this in the View.
        public string SelectedGradeIdsString { get; set; }

        // 4. The list of all checkboxes
        public List<GradeModel> AvailableGrades { get; set; } = new List<GradeModel>();
        public string SiteName { get; set; }
    }

}