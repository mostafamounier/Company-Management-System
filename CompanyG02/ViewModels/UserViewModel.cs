using System.Collections;
using System.Collections.Generic;

namespace CompanyG02PL.ViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }
        public string Fname { get; set; }
        public string LName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public IEnumerable<string> Roles{ get; set; }
    }
}
