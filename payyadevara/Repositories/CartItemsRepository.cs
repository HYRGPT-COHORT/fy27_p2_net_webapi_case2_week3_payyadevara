using Microsoft.EntityFrameworkCore;
using payyadevara.Data;
using payyadevara.Models;

namespace payyadevara.Repositories;

public class CartItemsRepository(ProjectContext context) : ICartItemsRepository
{
    public IReadOnlyCollection<CartItems> GetByUser(int userID) =>
        context.CartItems.AsNoTracking()
            .Include(item => item.Product)
            .Where(item => item.UserID == userID)
            .OrderBy(item => item.CartItemID)
            .ToList();

    public CartItems? GetById(int cartItemID, int userID) =>
        context.CartItems
            .Include(item => item.Product)
            .SingleOrDefault(item =>
                item.CartItemID == cartItemID && item.UserID == userID);

    public CartItems? GetByUserAndProduct(int userID, int productID) =>
        context.CartItems
            .Include(item => item.Product)
            .SingleOrDefault(item =>
                item.UserID == userID && item.ProductID == productID);

    public CartItems Add(CartItems cartItem)
    {
        context.CartItems.Add(cartItem);
        context.SaveChanges();
        return cartItem;
    }

    public CartItems Update(CartItems cartItem)
    {
        context.SaveChanges();
        return cartItem;
    }

    public void Delete(CartItems cartItem)
    {
        context.CartItems.Remove(cartItem);
        context.SaveChanges();
    }

    public void Empty(int userID)
    {
        var items = context.CartItems
            .Where(item => item.UserID == userID)
            .ToList();
        context.CartItems.RemoveRange(items);
        context.SaveChanges();
    }
}