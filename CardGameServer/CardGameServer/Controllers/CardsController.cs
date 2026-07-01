using System.Security.Claims;
using CardGameServer.Services.Cards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardGameServer.Controllers;

[ApiController]
[Route("api/cards")]
public sealed class CardsController(
    CardManifestService cardManifestService,
    UserCardService userCardSerivce) : ControllerBase
{
    [HttpGet("manifest")]
    public IActionResult GetManifest()
    {
        var manifest = cardManifestService.GetManifest();
        return Ok(manifest);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyCards()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
        {
            return Unauthorized();
        }

        var cards = await userCardSerivce.GetMyCardsAsync(userId);
        return Ok(cards);
    }
}