using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace TurboAzApp.DataAccess.Repository.Abstract
{
    // 'where T : class, new()' hissəsi çox vacibdir
    public interface IRepository<T> where T : class, new()
    {
        List<T> GetAll(Expression<Func<T, bool>> filter = null);
        T Get(Expression<Func<T, bool>> filter);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
