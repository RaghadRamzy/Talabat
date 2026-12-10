using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Talabat.Core.Interfaces;
using Talabat.Infrastructure.Data.Contexts;

namespace Talabat.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>
    where T : BaseEntity
    {
        private readonly StoreContext _context;

        public GenericRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id); // set : gives the Dbset corresponding to the entity type T
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<int> SaveAsync()
        {

            return await _context.SaveChangesAsync();
        }
    }
}
