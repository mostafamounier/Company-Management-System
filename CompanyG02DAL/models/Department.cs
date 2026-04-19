using CompanyG02DAL.models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company02DAL.models
{
    public class Department
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Department name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Department code is required.")]
        public string Code { get; set; }
        public DateTime DateOfCreation { get; set; }
        public ICollection<Empolyee> Empolyees { get; set; }=new HashSet<Empolyee>();
    }
}
