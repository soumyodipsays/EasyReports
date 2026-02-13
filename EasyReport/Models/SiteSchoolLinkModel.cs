using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasyReport.Models
{
    public class SiteSchoolLinkModel
    {
        public List<SchoolsModel> schools { get; set; } = new List<SchoolsModel>();
        public List<SiteModel> sites { get; set; } = new List<SiteModel>();
        public int GranteeId { get; set; }
    }
}