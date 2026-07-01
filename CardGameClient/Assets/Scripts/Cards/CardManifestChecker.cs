using System.IO;
using System.Threading.Tasks;
using CardGame.Client.Network;
using CardGame.Contracts.Cards;
using CardGame.Client.Utils;
using UnityEngine;

namespace CardGame.Client.Cards
{
    public class CardManifestChecker
    {
        private readonly ApiClient _apiClient;

        public CardManifestChecker(ApiClient apiCleint)
        {
            _apiClient = apiCleint;
        }

        public async Task<bool> CheckAsync()
        {
            var localPath = Path.Combine(
                Application.streamingAssetsPath,
                "cards.json"
            );

            if (!File.Exists(localPath))
            {
                Debug.LogError("Card data file not found at path: " + localPath);
                return false;
            }

            var localData = await File.ReadAllBytesAsync(localPath);
            var localHash = SHA256HashUtil.ComputeHash(localData);

            var cardManifestResponse = await _apiClient.GetJsonAsync<CardManifestResponse>("/api/cards/manifest");
            var equals = cardManifestResponse.Hash == localHash;

            if (!equals)
            {
                Debug.LogError(
                    $"Card data hash mismatch. " +
                    $"Expected: {cardManifestResponse.Hash}(version: {cardManifestResponse.Version}, count: {cardManifestResponse.CardCount}) " +
                    $"but got: {localHash}(version: {Application.version}, count: {CardDatabase.Cards.Count})");
                return false;
            }

            return true;
        }
    }
}