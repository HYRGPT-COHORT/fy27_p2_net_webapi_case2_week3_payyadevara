using payyadevara.Models;

namespace payyadevara.Repositories;

public interface ICartItemsRepository
{
    IReadOnlyCollection<CartItems> GetByUser(int userID);
    CartItems? GetById(int cartItemID, int userID);
    CartItems? GetByUserAndProduct(int userID, int productID);
    CartItems Add(CartItems cartItem);
    CartItems Update(CartItems cartItem);
    void Delete(CartItems cartItem);
    void Empty(int userID);
}