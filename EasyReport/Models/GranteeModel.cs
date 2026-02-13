using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasyReport.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Security.Policy;

    public class GranteeModel
    {
        public int Id { get; set; }
        public string GranteeName { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }

        // The Foreign Key for the dropdown selection
        [Required(ErrorMessage = "Please select a Grantee Type")]
        public int GranteeTypeId { get; set; }

        // --- Relationship Properties (Chapter 7: Multimapping) ---

        // 1. The full Type object (Useful when you want to display the Type Name, not just the ID)
        public GranteeTypeModel Type { get; set; }
        public string TypeName { get; set; }


        // 2. The List of Sites (One-to-Many Relationship)
        // We initialize it to an empty list so it's never null
        public List<SiteModel> Sites { get; set; } = new List<SiteModel>();
    }
}