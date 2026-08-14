using Microsoft.EntityFrameworkCore;
using payyadevara.Data;
using payyadevara.Models;

namespace payyadevara.Repositories;

public class OrderDetailsRepository(ProjectContext context) : IOrderDetailsRepository
{
    public OrderDetails? GetById(int orderDetailID) =>
        context.OrderDetails.AsNoTracking()
            .Include(detail => detail.Product)
            .SingleOrDefault(detail => detail.OrderDetailID == orderDetailID);

    public IReadOnlyCollection<OrderDetails> GetByOrder(int orderID) =>
        context.OrderDetails.AsNoTracking()
            .Include(detail => detail.Product)
            .Where(detail => detail.OrderID == orderID)
            .ToList();
}