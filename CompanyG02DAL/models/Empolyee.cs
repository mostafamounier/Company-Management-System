using Company02DAL.models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyG02DAL.models
{
    public class Empolyee
    {
        public int Id { get; set; }
        [MaxLength(50)]
        [MinLength(5)]
        public string Name { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Range(10,45)]
        public int Age { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string Address { get; set; }
        public bool IsActive { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime DateOfCreate { get; set; } = DateTime.Now;

        [ForeignKey("Department")]
        public int ? DepartmentId { get; set; }
        public Department Department{ get; set; }
        public string ImageName { get; set; }
 

    }
}
