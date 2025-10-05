using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Model
{
    public interface IRepository<TEntity> where TEntity : class
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        public List<TEntity> Get_All();
        TEntity GetBy_ID(string Id);
        void Delete(string Id);
        bool EntityExists(string Id); // Define the method signature for checking entity existence

    }
}
