using CustomerApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();

        Task<Order> GetByIdAsync(Guid id);

        Task<Order?> GetOrderSummaryAsync(Guid id);

        Task<Order> AddAsync(Order order);

        Task UpdateAsync(Order order);

        Task DeleteAsync(Guid id);
        Task<IReadOnlyList<Order>> FindAllAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken);
    }
}
