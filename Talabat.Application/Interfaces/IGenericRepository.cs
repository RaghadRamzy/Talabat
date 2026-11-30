using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Domain.Entities;

namespace Talabat.Application.Interfaces
{
    public interface IGenericRepository<T> where T :BaseEntity  // not just a class it is a class and base entity and any class that inherit from baseEntity.
    {
       
        Task<T>GetByIdAsync(int id);
        Task<IReadOnlyList<T>>GetAllAsync();
        // here i used readonly list not IEnumerable : to make sure that no one can edit on it.
        Task Add(T entity);
    }
}
