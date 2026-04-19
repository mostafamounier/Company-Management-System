using Company02DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyG02BLL.interfaces
{
    public interface IGenericRpository <T>
    {

        public Task<IEnumerable<T>> GetAll();
        public Task<T> GetById(int id);
        public Task<int> Add(T Element);
        public  int Update(T Element);
        public int Delete(int id);
    }
}
