using System.Security.Cryptography;
using CardGame.Contracts.Cards;

namespace CardGameServer.Services.Cards;

public sealed class CardManifestService(IWebHostEnvironment environment)
{
    public CardManifestResponse GetManifest()
    {
        Console.WriteLine("GetManifest");
        var path = Path.Combine(
            environment.ContentRootPath,
            "GameData",
            "cards.json"
        );

        var json = File.ReadAllBytes(path);

        var hashBytes = SHA256.HashData(json);

        var hash = Convert.ToHexString(hashBytes);

        var cardCount = json.Count(x => x == '{');

        var versionPath = Path.Combine(
            environment.ContentRootPath,
            "GameData",
            "cards.version"
        );

        var version = File.ReadAllText(versionPath);

        return new CardManifestResponse
        {
            Version = version,
            Hash = hash,
            CardCount = cardCount
        };
    }
}