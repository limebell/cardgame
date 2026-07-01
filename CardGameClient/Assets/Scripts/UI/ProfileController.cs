using System;
using System.Linq;
using System.Threading.Tasks;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardGame.Client.UI
{
    public sealed class ProfileController : MonoBehaviour
    {
        private AppRoot _appRoot;
        private IDisposable _currencySubscription;

        [SerializeField] private TMP_Text _userNameText;
        [SerializeField] private TMP_Text _currentCurrencyText;
        [SerializeField] private Button _addCurrencyButton;

        private void Awake()
        {
            _appRoot = FindObjectsByType<AppRoot>(FindObjectsSortMode.None).FirstOrDefault() ??
                throw new Exception("AppRoot not found");
        }

        private void Start()
        {
            _userNameText.text = _appRoot.AuthService.Session.UserName;

            _currencySubscription = _appRoot.PlayerStateService.Currency
                .Subscribe(currency => _currentCurrencyText.text = currency.ToString());

            _addCurrencyButton.onClick.AddListener(OnAddCurrencyClicked);

            RefreshProfile();
        }

        private void OnDestroy()
        {
            _currencySubscription?.Dispose();
        }

        private async void RefreshProfile()
        {
            try
            {
                await _appRoot.PlayerStateService.RefreshCurrencyAsync();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        private async void OnAddCurrencyClicked()
        {
            await _appRoot.PlayerStateService.AddCurrencyAsync(130);
        }
    }
}
