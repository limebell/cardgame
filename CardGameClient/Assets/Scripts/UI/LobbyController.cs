using UnityEngine;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button _deckButton;
    [SerializeField] private Button _cardsButton;
    [SerializeField] private Button _gachaButton;
    [SerializeField] private Button _startGameButton;

    [Header("Controllers")]
    [SerializeField] private CardsController _cardsController;
    [SerializeField] private StartGameController _startGameController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _deckButton.onClick.AddListener(OnDeckButtonClicked);
        _cardsButton.onClick.AddListener(OnCardsButtonClicked);
        _gachaButton.onClick.AddListener(OnGachaButtonClicked);
        _startGameButton.onClick.AddListener(OnStartGameButtonClicked);

        _cardsController.Close();
        _startGameController.Close();
    }

    private void OnDeckButtonClicked()
    {
        Debug.Log("OnDeckButtonClicked");
    }

    private void OnCardsButtonClicked()
    {
        _cardsController.Open();
    }

    private void OnGachaButtonClicked()
    {
        Debug.Log("OnGachaButtonClicked");
    }

    private void OnStartGameButtonClicked()
    {
        _startGameController.Open();
    }
}
