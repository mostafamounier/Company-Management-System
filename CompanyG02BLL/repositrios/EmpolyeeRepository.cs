using Company02DAL.contexts;
using Company02DAL.models;
using CompanyG02BLL.interfaces;
using CompanyG02DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyG02BLL.repositrios
{
    public class EmpolyeeRepository :GenericRepository<Empolyee>,IEmpolyeeRepository
    {
        //private readonly CompanyDbContext _Context;

        public EmpolyeeRepository(CompanyDbContext _Context):base(_Context)
        {
            
            
        }

        public async Task<IQueryable<Empolyee>> SearchByName(string name)
        {

             return  DbContext.Empolyees.Where(e => e.Name.Contains(name));
        }
    }
}
