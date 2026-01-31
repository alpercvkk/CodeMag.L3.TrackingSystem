using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Data.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task SaveAsync();

        IQueryable<T> GetQueryable();

        Task<T> GetByIdAsync(int id);
    }
}
