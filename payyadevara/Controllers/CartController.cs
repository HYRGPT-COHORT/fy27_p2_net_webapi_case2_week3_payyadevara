using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using payyadevara.DTO;
using payyadevara.Extensions;
using payyadevara.Services;

namespace payyadevara.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartController(
    ICartItemsService cartItemsService,
    IMapper mapper) : ControllerBase
{
    [HttpGet("ViewCart")]
    public ActionResult<CartSummaryDTO> ViewCart()
    {
        var items = mapper.Map<IReadOnlyCollection<CartItemDTO>>(
            cartItemsService.GetByUser(User.GetUserID()));
        return Ok(CreateSummary(items));
    }

    [HttpPost("AddToCart")]
    public ActionResult<CartItemDTO> AddToCart(AddToCartDTO addToCartDTO)
    {
        var item = cartItemsService.Add(User.GetUserID(), addToCartDTO);
        return Ok(mapper.Map<CartItemDTO>(item));
    }

    [HttpPut("UpdateCart/{cartItemID:int}")]
    public ActionResult<CartItemDTO> UpdateCart(
        int cartItemID,
        UpdateCartDTO updateCartDTO)
    {
        var item = cartItemsService.Update(
            User.GetUserID(),
            cartItemID,
            updateCartDTO.Quantity);
        return Ok(mapper.Map<CartItemDTO>(item));
    }

    [HttpDelete("DeleteFromCart/{cartItemID:int}")]
    public IActionResult DeleteFromCart(int cartItemID)
    {
        cartItemsService.Delete(User.GetUserID(), cartItemID);
        return NoContent();
    }

    [HttpDelete("EmptyCart")]
    public IActionResult EmptyCart()
    {
        cartItemsService.Empty(User.GetUserID());
        return NoContent();
    }

    private static CartSummaryDTO CreateSummary(
        IReadOnlyCollection<CartItemDTO> items) =>
        new()
        {
            Items = items,
            NumberOfItems = items.Sum(item => item.Quantity),
            TotalAmount = items.Sum(item => item.Subtotal)
        };
}