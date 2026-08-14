using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using payyadevara.DTO;
using payyadevara.Models;
using payyadevara.Services;

namespace payyadevara.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(
    IProductsService productsService,
    ICategoriesService categoriesService,
    IMapper mapper) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public ActionResult<IReadOnlyCollection<ProductDTO>> GetProducts()
    {
        var products = productsService.GetAll();
        return Ok(mapper.Map<IReadOnlyCollection<ProductDTO>>(products));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public ActionResult<ProductDTO> GetProduct(int id)
    {
        var product = productsService.GetById(id);
        return Ok(mapper.Map<ProductDTO>(product));
    }

    [AllowAnonymous]
    [HttpGet("Search")]
    public ActionResult<IReadOnlyCollection<ProductDTO>> Search(
        [FromQuery] string searchText)
    {
        var products = productsService.Search(searchText);
        return Ok(mapper.Map<IReadOnlyCollection<ProductDTO>>(products));
    }

    [AllowAnonymous]
    [HttpGet("Categories")]
    public ActionResult<IReadOnlyCollection<Categories>> GetCategories() =>
        Ok(categoriesService.GetAll());
}
