using Cadastro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Cadastro.Infrastructure.Data.Common
{
    public class EfRepository<T> where T : BaseModel
    {
        protected readonly RegisterContext DbContext;

        public EfRepository(RegisterContext dbContext)
        {
            DbContext = dbContext;
        }

        public void Delete(int id)
        {
            var entity = Get(id);
            DbContext.Set<T>().Remove(entity);
            DbContext.SaveChanges();
        }

        public T Get(int id)
        {
            var keyValues = new object[] { id };
            return DbContext.Set<T>().Find(keyValues);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return DbContext.Set<T>().ToList();
        }

        public void Insert(T entity)
        {
            DbContext.Set<T>().AddAsync(entity);
            DbContext.SaveChanges();
        }

        public void Update(T entity)
        {
            DbContext.Entry(entity).State = EntityState.Modified;
            DbContext.SaveChanges();
        }
    }
}
