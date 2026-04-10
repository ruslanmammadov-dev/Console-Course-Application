using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Common;
using DomainLayer.Entities;

namespace RepositoryLayer.Repositories.İnterfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        T GetById(Predicate<T> id);
        List<T> GetAll(Predicate<T> id);
    }
}
