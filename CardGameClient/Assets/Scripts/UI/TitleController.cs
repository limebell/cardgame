using System;
using System.Threading.Tasks;
using CardGame.Client.App;
using CardGame.Client.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CardGame.Client.UI
{
    public sealed class TitleController : MonoBehaviour
    {
        private AppRoot _appRoot;
        private AuthService _authService;

        [Header("Login UI")]
        [SerializeField] private GameObject _loginPanel;
        [SerializeField] private TMP_InputField _userNameInput;
        [SerializeField] private TMP_InputField _passwordInput;
        [SerializeField] private TMP_Text _loginStatusText;
        [SerializeField] private Button _registerButton;
        [SerializeField] private Button _loginButton;

        [Header("Register UI")]
        [SerializeField] private GameObject _registerPanel;
        [SerializeField] private TMP_InputField _registerUserNameInput;
        [SerializeField] private TMP_InputField _registerPasswordInput;
        [SerializeField] private TMP_InputField _registerPasswordConfirmInput;
        [SerializeField] private TMP_Text _registerStatusText;
        [SerializeField] private Button _registerBackButton;
        [SerializeField] private Button _registerConfirmButton;

        [Header("Start Game UI")]
        [SerializeField] private GameObject _startGamePanel;
        [SerializeField] private TMP_Text _startGameUserNameLabel;
        [SerializeField] private TMP_Text _startGameUserIdLabel;
        [SerializeField] private Button _startGameLogoutButton;
        [SerializeField] private Button _startGameButton;

        private void Awake()
        {
            _appRoot = FindObjectsByType<AppRoot>(FindObjectsSortMode.None)[0] ??
                throw new Exception("AppRoot not found");
            _authService = _appRoot.AuthService;
        }

        private void Start()
        {
            _loginButton.onClick.AddListener(OnLoginClicked);
            _registerButton.onClick.AddListener(ShowRegister);
            _registerBackButton.onClick.AddListener(ShowLogin);
            _registerConfirmButton.onClick.AddListener(OnRegisterConfirmClicked);
            _startGameLogoutButton.onClick.AddListener(OnLogoutClicked);
            _startGameButton.onClick.AddListener(OnStartGameClicked);

            OnViewReady();
        }

        private async void OnViewReady()
        {
            ShowLoading();

            if (await _authService.TryRestoreSessionAsync())
            {
                ShowStartGame();
            }
            else
            {
                ShowLogin();
            }
        }

        private async void OnLoginClicked()
        {
            var userName = _userNameInput.text;
            var password = _passwordInput.text;

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Username and password are required.");
                return;
            }

            ShowLoading();

            try
            {
                await _authService.LoginAsync(userName, password);
                ShowStartGame();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                ShowError("Login failed. " + ex.Message);
                ShowLogin();
            }
        }

        private async void OnRegisterConfirmClicked()
        {
            var userName = _registerUserNameInput.text;
            var password = _registerPasswordInput.text;

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Username and password are required.");
                return;
            }

            if (password != _registerPasswordConfirmInput.text)
            {
                ShowError("Passwords do not match.");
                return;
            }

            ShowLoading();

            try
            {
                await _authService.RegisterAsync(userName, password);
                ShowLogin();
                ShowError("Registration successful. Please login.");
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                ShowError("Registration failed. " + ex.Message);
                ShowRegister();
            }
        }

        private void OnLogoutClicked()
        {
            _authService.Logout();
            _appRoot.PlayerStateService.Clear();
            ShowLogin();
        }

        private async void OnStartGameClicked()
        {
            // TODO: Add loading screen
            await _appRoot.PlayerStateService.RefreshCurrencyAsync();
            await _appRoot.PlayerStateService.RefreshOwnedCardsAsync();
            _appRoot.GameNetworkService.Initialize(
                () => Task.FromResult(_authService.Session.AccessToken));
            SceneManager.LoadScene(SceneNames.Lobby);
        }

        private void ShowLogin()
        {
            _loginStatusText.text = string.Empty;
            _loginPanel.SetActive(true);
            _registerPanel.SetActive(false);
            _startGamePanel.SetActive(false);
        }

        private void ShowRegister()
        {
            _registerStatusText.text = string.Empty;
            _loginPanel.SetActive(false);
            _registerPanel.SetActive(true);
            _startGamePanel.SetActive(false);
        }

        private void ShowStartGame()
        {
            _startGameUserNameLabel.text = _authService.Session.UserName;
            _startGameUserIdLabel.text = _authService.Session.UserId;
            _loginPanel.SetActive(false);
            _registerPanel.SetActive(false);
            _startGamePanel.SetActive(true);
        }

        private void ShowLoading()
        {
            _loginPanel.SetActive(false);
            _registerPanel.SetActive(false);
            _startGamePanel.SetActive(false);
        }

        private void ShowError(string message)
        {
            _loginStatusText.text = message;
            _registerStatusText.text = message;
            Debug.LogError(message);
        }
    }
}
