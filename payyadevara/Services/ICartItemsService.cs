using payyadevara.DTO;
using payyadevara.Models;

namespace payyadevara.Services;

public interface ICartItemsService
{
    IReadOnlyCollection<CartItems> GetByUser(int userID);
    CartItems Add(int userID, AddToCartDTO addToCartDTO);
    CartItems Update(int userID, int cartItemID, int quantity);
    void Delete(int userID, int cartItemID);
    void Empty(int userID);
}