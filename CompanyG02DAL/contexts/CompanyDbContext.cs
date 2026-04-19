using CompanyG02DAL.models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company02DAL.contexts
{
    public class CompanyDbContext :IdentityDbContext<ApplicationUser>
    {

 
            public CompanyDbContext(DbContextOptions<CompanyDbContext> options) : base(options)
            {

            }



        public DbSet<models.Department> Departments { get; set; }
        public DbSet<Empolyee> Empolyees { get; set; }
    }
}
