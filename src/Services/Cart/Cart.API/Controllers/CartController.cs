using System.Text.Json;
using Cart.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace Cart.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CartController : ControllerBase
{
    private readonly IDistributedCache _cache;

    public CartController(IDistributedCache cache)
    {
        _cache = cache;
    }

    [HttpGet("{customerId}")]
    [ProducesResponseType(typeof(CustomerCart), StatusCodes.Status200OK)]
    public async Task<ActionResult<CustomerCart>> GetCart(string customerId)
    {
        var data = await _cache.GetStringAsync(customerId);
        if (data is null)
            return Ok(new CustomerCart { CustomerId = customerId });

        var cart = JsonSerializer.Deserialize<CustomerCart>(data);
        return Ok(cart);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CustomerCart), StatusCodes.Status200OK)]
    public async Task<ActionResult<CustomerCart>> UpdateCart([FromBody] CustomerCart cart)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(30)
        };

        await _cache.SetStringAsync(
            cart.CustomerId,
            JsonSerializer.Serialize(cart),
            options);

        return Ok(cart);
    }

    [HttpDelete("{customerId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCart(string customerId)
    {
        await _cache.RemoveAsync(customerId);
        return NoContent();
    }
}
