using Company02DAL.models;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompanyG02PL.ViewModels
{
    public class EmpolyeeViewModel
    {
        public int Id { get; set; }
        [MaxLength(50, ErrorMessage = "your max chars must be 50")]
        [MinLength(5, ErrorMessage = "your min chars must be 5")]
        public string Name { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        [RegularExpression(@"^[0-9]{1,3}-[A-Za-z]{3,10}-[A-Za-z]{3,10}-[A-Za-z]{3,10}$",
            ErrorMessage = "Your Address Must Be Like 25-Street-City-Country")]
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public DateTime HireDate { get; set; }

        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
        public string ImageName { get; set; }
        public IFormFile Image { get; set; }

    }
}
