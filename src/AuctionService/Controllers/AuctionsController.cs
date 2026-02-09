using Microsoft.AspNetCore.Mvc;

namespace AuctionService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuctionsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<object>> GetAuctions(string date)
    {
        return Ok(new List<object>());
    }
}
