using cc.falaqfood.api.Services;
using Microsoft.AspNetCore.Mvc;

namespace cc.falaqfood.api.Controllers;

[ApiController]
[Route("api/crm")]
public class CrmController : ControllerBase
{
    private readonly ICrmService _crm;

    public CrmController(ICrmService crm)
    {
        _crm = crm;
    }

    [HttpGet("lookup")]
    public async Task<IActionResult> LookupByPhone([FromQuery] string phone)
    {
        var contact = await _crm.LookupByPhoneAsync(phone);
        return contact is null ? NotFound() : Ok(contact);
    }
}