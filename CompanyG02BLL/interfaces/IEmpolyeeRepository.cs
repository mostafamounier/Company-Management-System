using CompanyG02DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyG02BLL.interfaces
{
    public interface IEmpolyeeRepository :IGenericRpository<Empolyee>
    {
        Task <IQueryable<Empolyee>> SearchByName(string name);

    }
}
