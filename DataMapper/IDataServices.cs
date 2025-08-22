using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataMapper
{
    public interface IDataServices<TEntity> where TEntity : class
    {
        bool Add(TEntity entity);
        IEnumerable<TEntity> GetAll();
        TEntity Get(int id);
        bool Remove(TEntity entity);
        bool Update(TEntity entity);
        TEntity FindDefault(Expression<Func<TEntity, bool>> predicate);
        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);

    }
}
