using CompanyG02BLL.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company02DAL.contexts;

namespace CompanyG02BLL.repositrios
{
    public class UnitOfWork : IUnitOfWork
    {
        public IDepartmentRepository departmentRepository { get ; set ; }
        public IEmpolyeeRepository empolyeeRepository { get ; set ; }
        public UnitOfWork(CompanyDbContext companyDbContext)
        {
            departmentRepository =new DepartmentRepository(companyDbContext);
            empolyeeRepository =new EmpolyeeRepository(companyDbContext);
        }
    }
}
