using Company02DAL.contexts;
using CompanyG02BLL.interfaces;
using CompanyG02DAL.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyG02BLL.repositrios
{
    public class GenericRepository<T> : IGenericRpository<T> where T : class
    {
        protected CompanyDbContext DbContext { get; set; }
        public GenericRepository(CompanyDbContext context)
        {
            DbContext = context;
        }

        public async Task<int> Add(T Element)
        {
           await DbContext.Set<T>().AddAsync(Element);
            return DbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            
            DbContext.Set<T>().Remove(DbContext.Set<T>().Find(id));
            return DbContext.SaveChanges();
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            if(typeof(T)==typeof(Empolyee))
            {
                return (IEnumerable<T>) await DbContext.Empolyees.Include(e=>e.Department).ToListAsync();
            }
            return await DbContext.Set<T>().ToListAsync();
        }

        public  async Task<T> GetById(int id)
        {
            return await DbContext.Set<T>().FindAsync(id);
        }

        public int Update(T Element)
        {
            DbContext.Set<T>().Update(Element);
            return DbContext.SaveChanges();
        }
    }
}
