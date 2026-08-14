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
public class OrderController(
    IOrdersService ordersService,
    IMapper mapper) : ControllerBase
{
    [HttpGet("OrderHistory")]
    public ActionResult<IReadOnlyCollection<OrderDTO>> OrderHistory()
    {
        var orders = ordersService.GetHistory(User.GetUserID());
        return Ok(mapper.Map<IReadOnlyCollection<OrderDTO>>(orders));
    }

    [HttpPost("Checkout")]
    public ActionResult<OrderDTO> Checkout(CheckoutDTO checkoutDTO)
    {
        var order = ordersService.Checkout(
            User.GetUserID(),
            checkoutDTO.PaymentMethod);
        return Ok(mapper.Map<OrderDTO>(order));
    }
}
