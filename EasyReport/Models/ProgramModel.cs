using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EasyReport.Models
{
    public class ProgramModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Program Name")]
        public string ProgramName { get; set; } // "School Year 2025-2026"

        [Required]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public int GranteeId { get; set; }

        // --- Selection Logic ---

        // 1. To select a Site (to filter schools)
        public int SelectedSiteId { get; set; }

        // 2. The Schools user checked: [101, 105]
        public int[] SelectedSchoolIds { get; set; }

        // 3. The List of Schools to show in the UI checkboxes
        public List<SchoolsModel> AvailableSchools { get; set; } = new List<SchoolsModel>();

        // 4. List of Sites (for the dropdown)
        public List<SiteModel> AvailableSites { get; set; } = new List<SiteModel>();
    }
}