using CardGameServer.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CardGameServer.Controllers;

[ApiController]
[Route("api/version")]
public class VersionController(IOptions<ClientVersionOptions> options) : ControllerBase
{
    [HttpGet("")]
    public IActionResult GetVersion() => Ok(new {
        requiredVersion = options.Value.RequiredVersion,
    });
}