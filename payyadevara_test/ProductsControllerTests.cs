using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using payyadevara.Controllers;
using payyadevara.DTO;
using payyadevara.Models;
using payyadevara.Services;

namespace payyadevara.Tests;

public class ProductControllerTests
{
    [Fact]
    public void GetProduct_WithExistingID_ReturnsOk()
    {
        const int productID = 1;

        var product = new Products
        {
            ProductID = productID,
            ProductName = "Wireless Mouse",
            Description = "Simple wireless mouse",
            CategoryID = 1,
            Price = 799m,
            AvailableQuantity = 25
        };

        var productDTO = new ProductDTO
        {
            ProductID = productID,
            ProductName = "Wireless Mouse",
            Description = "Simple wireless mouse",
            CategoryID = 1,
            CategoryName = "Electronics",
            Price = 799m,
            AvailableQuantity = 25
        };

        var productsService =
            new Mock<IProductsService>();

        var categoriesService =
            new Mock<ICategoriesService>();

        var mapper =
            new Mock<IMapper>();

        productsService
            .Setup(service => service.GetById(productID))
            .Returns(product);

        mapper
            .Setup(service =>
                service.Map<ProductDTO>(product))
            .Returns(productDTO);

        var controller = new ProductController(
            productsService.Object,
            categoriesService.Object,
            mapper.Object);

        var result =
            controller.GetProduct(productID);

        var okResult =
            Assert.IsType<OkObjectResult>(result.Result);

        Assert.Same(productDTO, okResult.Value);

        productsService.Verify(
            service => service.GetById(productID),
            Times.Once);
    }
}