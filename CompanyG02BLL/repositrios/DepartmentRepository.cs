using Company02DAL.contexts;
using Company02DAL.models;
using CompanyG02BLL.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyG02BLL.repositrios
{
    public class DepartmentRepository :GenericRepository<Department>, IDepartmentRepository
    {

        public DepartmentRepository(CompanyDbContext context) :base(context)
        {
            
        }



    }
}
