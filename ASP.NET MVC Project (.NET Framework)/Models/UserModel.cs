using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ASP.NET_MVC_Project__.NET_Framework_.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; }
        public string Gender { get; set; }
        public string Hobbies { get; set; }
        public string Country { get; set; }
        public string About { get; set; }
    }
}