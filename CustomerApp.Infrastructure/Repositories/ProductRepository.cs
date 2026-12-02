using CustomerApp.Application.Interfaces;
using CustomerApp.Domain.Entities;
using CustomerApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CustomerApp.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CustomerDbContext _context;

        public ProductRepository(CustomerDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(x => x.ProductId == id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IReadOnlyList<Product>> FindAllAsync(Expression<Func<Product, bool>> predicate)
        {
           return await _context.Products.Where(predicate).ToListAsync();
        }

        public async Task<Product?> FindFirstAsync(Expression<Func<Product, bool>> predicate)
        {
            return await _context.Products.Where(predicate).FirstOrDefaultAsync();
        }
    }
}

