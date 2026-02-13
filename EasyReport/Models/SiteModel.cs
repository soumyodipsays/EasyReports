using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasyReport.Models
{
    public class SiteModel
    {
        // --- Raw Database Columns ---
        public int Id { get; set; }
        public string SiteName { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }

        // Foreign Key: Who owns this site?
        public int GranteeId { get; set; }

        // Foreign Key: What type of site is this?
        public int SiteTypeId { get; set; }

        // --- Relationship Properties ---
        public string SiteTypeName { get; set; }

        // The full Type object
        public SiteTypeModel Type { get; set; }
    }
}