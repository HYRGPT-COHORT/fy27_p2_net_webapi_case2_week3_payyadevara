using Microsoft.Extensions.Logging;
using payyadevara.DTO;
using payyadevara.Models;
using payyadevara.Repositories;

namespace payyadevara.Services;

public class CartItemsService(
    ICartItemsRepository cartItemsRepository,
    IProductsRepository productsRepository,
    ILogger<CartItemsService> logger) : ICartItemsService
{
    public IReadOnlyCollection<CartItems> GetByUser(int userID)
    {
        try
        {
            return cartItemsRepository.GetByUser(userID);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get cart for user {UserID}.", userID);
            throw;
        }
    }

    public CartItems Add(int userID, AddToCartDTO addToCartDTO)
    {
        try
        {
            var product = productsRepository.GetById(addToCartDTO.ProductID)
                ?? throw new KeyNotFoundException(
                    $"Product with ID {addToCartDTO.ProductID} was not found.");

            var existingItem = cartItemsRepository.GetByUserAndProduct(
                userID,
                addToCartDTO.ProductID);

            var newQuantity =
                (existingItem?.Quantity ?? 0) + addToCartDTO.Quantity;

            ValidateStock(product, newQuantity);

            if (existingItem is not null)
            {
                existingItem.Quantity = newQuantity;
                return cartItemsRepository.Update(existingItem);
            }

            var newItem = cartItemsRepository.Add(new CartItems
            {
                UserID = userID,
                ProductID = addToCartDTO.ProductID,
                Quantity = addToCartDTO.Quantity
            });

            newItem.Product = product;
            return newItem;
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to add product {ProductID} to cart for user {UserID}.",
                addToCartDTO.ProductID,
                userID);

            throw;
        }
    }

    public CartItems Update(int userID, int cartItemID, int quantity)
    {
        try
        {
            var cartItem = cartItemsRepository.GetById(cartItemID, userID)
                ?? throw new KeyNotFoundException(
                    $"Cart item with ID {cartItemID} was not found.");

            if (cartItem.Product is null)
            {
                throw new KeyNotFoundException(
                    $"Product with ID {cartItem.ProductID} was not found.");
            }

            ValidateStock(cartItem.Product, quantity);

            cartItem.Quantity = quantity;
            return cartItemsRepository.Update(cartItem);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to update cart item {CartItemID} for user {UserID}.",
                cartItemID,
                userID);

            throw;
        }
    }

    public void Delete(int userID, int cartItemID)
    {
        try
        {
            var cartItem = cartItemsRepository.GetById(cartItemID, userID)
                ?? throw new KeyNotFoundException(
                    $"Cart item with ID {cartItemID} was not found.");

            cartItemsRepository.Delete(cartItem);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to delete cart item {CartItemID} for user {UserID}.",
                cartItemID,
                userID);

            throw;
        }
    }

    public void Empty(int userID)
    {
        try
        {
            cartItemsRepository.Empty(userID);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to empty cart for user {UserID}.",
                userID);

            throw;
        }
    }

    private static void ValidateStock(
        Products product,
        int requestedQuantity)
    {
        if (requestedQuantity > product.AvailableQuantity)
        {
            throw new InvalidOperationException(
                $"Only {product.AvailableQuantity} units of " +
                $"{product.ProductName} are available.");
        }
    }
}