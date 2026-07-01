using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CardGame.Client.Cards;
using R3;

namespace CardGame.Client.User
{
    public sealed class PlayerStateService
    {
        private readonly UserApi _userApi;
        private readonly ReactiveProperty<int> _currency = new(0);
        private List<UserCardData> _ownedCards =
            new List<UserCardData>();

        public ReadOnlyReactiveProperty<int> Currency => _currency;

        public List<UserCardData> OwnedCards => _ownedCards;

        public PlayerStateService(UserApi userApi)
        {
            _userApi = userApi;
        }

        public async Task RefreshCurrencyAsync()
        {
            var profile = await _userApi.GetProfileAsync();
            _currency.Value = profile.Currency;
        }

        public async Task RefreshOwnedCardsAsync()
        {
            var ownedCards = await _userApi.GetOwnedCardsAsync();
            _ownedCards = ownedCards.ToList();
        }

        public async Task AddCurrencyAsync(int amount)
        {
            await _userApi.AddCurrencyAsync(amount);
            await RefreshCurrencyAsync();
        }

        public void SetCurrency(int amount)
        {
            _currency.Value = amount;
        }

        public void Clear()
        {
            _currency.Value = 0;
            _ownedCards.Clear();
        }
    }
}
