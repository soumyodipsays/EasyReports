using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasyReport.Models
{
    public class GradeModel
    {
        public int Id { get; set; }
        public string GradeName { get; set; }
        public bool IsChecked { get; set; } // Helper for "Edit" mode later
    }
}