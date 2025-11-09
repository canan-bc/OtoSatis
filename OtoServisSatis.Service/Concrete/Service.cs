using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OtoSatisServis.Data;
using OtoSatisServis.Data.Abstract;
using OtoSatisServis.Data.Concrete;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.Service.Concrete
{
    public class Service<T> : Repository<T>,IService<T> where T : class, IEntity, new()
    {
        public Service(DatabaseContext context):base(context)
        {



        }

        public async Task<string?> DeleteAsync(int id)
        {
            try
            {
                var entity = await FindAsync(id);
                if (entity != null)
                {
                    Delete(entity);
                    await SaveAsync();
                    return null; // Success
                }
                return "Entity not found";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

    }
}
