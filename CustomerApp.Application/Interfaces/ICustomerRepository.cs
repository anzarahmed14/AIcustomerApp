using CustomerApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();

        Task<Customer> GetByIdAsync(Guid id);

        Task AddAsync(Customer customer);

        Task UpdateAsync(Customer customer);

        Task DeleteAsync(Guid id);

        Task<IReadOnlyList<Customer>> FindAllAsync(Expression<Func<Customer, bool>> predicate);

        Task<Customer?> FindFirstAsync(Expression<Func<Customer, bool>> predicate);
    }
}
