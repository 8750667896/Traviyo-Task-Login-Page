using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TraviyoTaskLoginPage.Models
{
    public class tblEmployees
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public String Email { get; set; }
        public String Password { get; set; }
        public String HashPassword { get; set; }
        public int Department { get; set; }

    }
}