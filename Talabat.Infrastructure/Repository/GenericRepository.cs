using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.Interfaces;
using Talabat.Domain.Entities;
using Talabat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Talabat.Infrastructure.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly StoreContext Context;
        public GenericRepository(StoreContext context)
        {
            Context = context;
        }



        public async Task<IReadOnlyList<T>> GetAllAsync()
            => await Context.Set<T>().ToListAsync();


        public async Task<T> GetByIdAsync(int id)
           =>  await Context.Set<T>().FindAsync(id);

        public async Task Add(T entity)
          => Context.Set<T>().Add(entity);


    }
}
