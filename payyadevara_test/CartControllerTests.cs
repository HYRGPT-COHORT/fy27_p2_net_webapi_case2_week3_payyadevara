using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using payyadevara.Controllers;
using payyadevara.DTO;
using payyadevara.Models;
using payyadevara.Services;

namespace payyadevara.Tests;

public class CartControllerTests
{
    private const int UserID = 1;

    private readonly Mock<ICartItemsService>
        _cartItemsService = new();

    private readonly Mock<IMapper> _mapper = new();

    [Fact]
    public void ViewCart_WithAuthenticatedUser_ReturnsCartSummary()
    {
        IReadOnlyCollection<CartItems> cartItems =
        [
            new CartItems
            {
                CartItemID = 10,
                UserID = UserID,
                ProductID = 2,
                Quantity = 2
            }
        ];

        IReadOnlyCollection<CartItemDTO> cartItemDTOs =
        [
            new CartItemDTO
            {
                CartItemID = 10,
                ProductID = 2,
                ProductName = "Wireless Mouse",
                UnitPrice = 500m,
                Quantity = 2,
                Subtotal = 1000m
            }
        ];

        _cartItemsService
            .Setup(service => service.GetByUser(UserID))
            .Returns(cartItems);

        _mapper
            .Setup(mapper =>
                mapper.Map<IReadOnlyCollection<CartItemDTO>>(
                    cartItems))
            .Returns(cartItemDTOs);

        var controller = CreateController();

        var result = controller.ViewCart();

        var okResult =
            Assert.IsType<OkObjectResult>(result.Result);

        var summary =
            Assert.IsType<CartSummaryDTO>(okResult.Value);

        Assert.Equal(2, summary.NumberOfItems);
        Assert.Equal(1000m, summary.TotalAmount);
        Assert.Same(cartItemDTOs, summary.Items);

        _cartItemsService.Verify(
            service => service.GetByUser(UserID),
            Times.Once);
    }

    [Fact]
    public void AddToCart_WithValidRequest_ReturnsOk()
    {
        var request = new AddToCartDTO
        {
            ProductID = 2,
            Quantity = 1
        };

        var cartItem = new CartItems
        {
            CartItemID = 10,
            UserID = UserID,
            ProductID = 2,
            Quantity = 1
        };

        var cartItemDTO = new CartItemDTO
        {
            CartItemID = 10,
            ProductID = 2,
            ProductName = "Wireless Mouse",
            UnitPrice = 500m,
            Quantity = 1,
            Subtotal = 500m
        };

        _cartItemsService
            .Setup(service => service.Add(UserID, request))
            .Returns(cartItem);

        _mapper
            .Setup(mapper => mapper.Map<CartItemDTO>(cartItem))
            .Returns(cartItemDTO);

        var controller = CreateController();

        var result = controller.AddToCart(request);

        var okResult =
            Assert.IsType<OkObjectResult>(result.Result);

        Assert.Same(cartItemDTO, okResult.Value);

        _cartItemsService.Verify(
            service => service.Add(UserID, request),
            Times.Once);
    }

    [Fact]
    public void AddToCart_WithInsufficientStock_ThrowsInvalidOperationException()
    {
        var request = new AddToCartDTO
        {
            ProductID = 2,
            Quantity = 100
        };

        _cartItemsService
            .Setup(service => service.Add(UserID, request))
            .Throws(new InvalidOperationException(
                "Only 5 units of Wireless Mouse are available."));

        var controller = CreateController();

        var exception =
            Assert.Throws<InvalidOperationException>(
                () => controller.AddToCart(request));

        Assert.Equal(
            "Only 5 units of Wireless Mouse are available.",
            exception.Message);

        _cartItemsService.Verify(
            service => service.Add(UserID, request),
            Times.Once);
    }

    [Fact]
    public void UpdateCart_WithValidRequest_ReturnsOk()
    {
        const int cartItemID = 10;

        var request = new UpdateCartDTO
        {
            Quantity = 3
        };

        var cartItem = new CartItems
        {
            CartItemID = cartItemID,
            UserID = UserID,
            ProductID = 2,
            Quantity = 3
        };

        var cartItemDTO = new CartItemDTO
        {
            CartItemID = cartItemID,
            ProductID = 2,
            ProductName = "Wireless Mouse",
            UnitPrice = 500m,
            Quantity = 3,
            Subtotal = 1500m
        };

        _cartItemsService
            .Setup(service => service.Update(
                UserID,
                cartItemID,
                request.Quantity))
            .Returns(cartItem);

        _mapper
            .Setup(mapper => mapper.Map<CartItemDTO>(cartItem))
            .Returns(cartItemDTO);

        var controller = CreateController();

        var result =
            controller.UpdateCart(cartItemID, request);

        var okResult =
            Assert.IsType<OkObjectResult>(result.Result);

        Assert.Same(cartItemDTO, okResult.Value);

        _cartItemsService.Verify(
            service => service.Update(
                UserID,
                cartItemID,
                request.Quantity),
            Times.Once);
    }

    [Fact]
    public void UpdateCart_WithMissingCartItem_ThrowsKeyNotFoundException()
    {
        const int cartItemID = 99;

        var request = new UpdateCartDTO
        {
            Quantity = 2
        };

        _cartItemsService
            .Setup(service => service.Update(
                UserID,
                cartItemID,
                request.Quantity))
            .Throws(new KeyNotFoundException(
                $"Cart item with ID {cartItemID} was not found."));

        var controller = CreateController();

        var exception =
            Assert.Throws<KeyNotFoundException>(
                () => controller.UpdateCart(
                    cartItemID,
                    request));

        Assert.Equal(
            $"Cart item with ID {cartItemID} was not found.",
            exception.Message);

        _cartItemsService.Verify(
            service => service.Update(
                UserID,
                cartItemID,
                request.Quantity),
            Times.Once);
    }

    private CartController CreateController()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(
                ClaimTypes.NameIdentifier,
                UserID.ToString())
        ],
        "TestAuthentication");

        return new CartController(
            _cartItemsService.Object,
            _mapper.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            }
        };
    }
}