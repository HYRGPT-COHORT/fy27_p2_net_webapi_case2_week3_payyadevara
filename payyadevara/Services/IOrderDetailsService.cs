using payyadevara.Models;

namespace payyadevara.Services;

public interface IOrderDetailsService
{
    OrderDetails GetById(int orderDetailID);
    IReadOnlyCollection<OrderDetails> GetByOrder(int orderID);
}