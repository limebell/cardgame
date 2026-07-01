using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CardGame.Client.Cards;
using CardGame.Client.Network;
using CardGame.Contracts;
using CardGame.Contracts.Auth;
using CardGame.Contracts.Cards;
using UnityEngine;

namespace CardGame.Client.User
{
    public sealed class UserApi
    {
        private readonly ApiClient _apiClient;

        public UserApi(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<UserResponse> GetProfileAsync()
        {
            return await _apiClient.GetJsonAsync<UserResponse>("/api/user/me");
        }

        public async Task AddCurrencyAsync(int amount)
        {
            await _apiClient.PostJsonAsync<AddCurrencyRequest>(
                "/api/user/add-currency",
                new AddCurrencyRequest { Amount = amount });
        }

        public async Task<List<UserCardData>> GetOwnedCardsAsync()
        {
            try
            {
                var responses = await _apiClient.GetJsonAsync<UserCardResponse[]>("/api/cards/my");
                return responses
                    .Select(response =>
                        new UserCardData { cardId = response.CardId, count = response.Count })
                    .OrderBy(card => card.cardId)
                    .ToList();
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to get owned cards: " + ex.Message);
                return new List<UserCardData>();
            }
        }
    }
}
