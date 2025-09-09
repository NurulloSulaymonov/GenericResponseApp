using System.Net;
using Microsoft.AspNetCore.Mvc;
using WebApi.Data.Enitites;
using WebApi.Services;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: /product/get-all
    [HttpGet("get-all")]
    public IActionResult GetAll()
    {
        var products = _productService.GetAll();
        return Ok(products);
    }

    // GET: /product/get-by-id?id=1
    [HttpGet("get-by-id")]
    public IActionResult GetById([FromQuery] int id)
    {
        var response = _productService.GetById(id);
        if (response.StatusCode == (int)HttpStatusCode.NotFound)
            return NotFound($"Product with ID {id} not found");

        return Ok(response);
    }

    // POST: /product/create
    [HttpPost("create")]
    public IActionResult Create([FromBody] Product product)
    {
        var response = _productService.Create(product);
        if (response.StatusCode != (int)HttpStatusCode.OK)
        {
            return StatusCode(response.StatusCode, response.Descriptions);
        }

        return Ok(response);

    }

    // PUT: /product/update
    [HttpPut("update")]
    public IActionResult Update([FromBody] Product product)
    {
        var response = _productService.Update(product);
        if (response.StatusCode == (int)HttpStatusCode.NotFound)
            return NotFound($"Product with ID {product.Id} not found");

        return Ok(response);
    }

    // DELETE: /product/delete?id=1
    [HttpDelete("delete")]
    public IActionResult Delete([FromQuery] int id)
    {
        var response = _productService.Delete(id);
        if (response.StatusCode != (int)HttpStatusCode.OK)
            return StatusCode(response.StatusCode,response.Descriptions);

        return Ok(response);
    }
}