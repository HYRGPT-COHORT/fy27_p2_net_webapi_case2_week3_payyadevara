using payyadevara.Models;

namespace payyadevara.Repositories;

public interface IOrderDetailsRepository
{
    OrderDetails? GetById(int orderDetailID);
    IReadOnlyCollection<OrderDetails> GetByOrder(int orderID);
}