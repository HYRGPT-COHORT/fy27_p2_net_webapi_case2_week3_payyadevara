using payyadevara.Models;

namespace payyadevara.Repositories;

public interface IOrdersRepository
{
    IReadOnlyCollection<Orders> GetByUser(int userID);
    Orders Checkout(int userID, string paymentMethod);
}