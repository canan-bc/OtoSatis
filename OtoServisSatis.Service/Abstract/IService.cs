using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OtoSatisServis.Data.Abstract;
using OtoServisSatis.Entities;

namespace OtoServisSatis.Service.Abstract
{
    public interface IService<T> : IRepository<T> where T : class, IEntity, new()
    {
        // IService<T> inherits all methods from IRepository<T>
        // AddAsync(T entity) and SaveAsync() are already available from IRepository<T>
        Task<string?> DeleteAsync(int id);
    }
}
