using System;
using System.Linq;
using CardGame.Client.User;
using TMPro;
using UnityEngine;

public class CardsController : MonoBehaviour
{
    private PlayerStateService _playerStateService;
    [SerializeField] private TMP_Text _cardsText;

    private void Awake()
    {
        var appRoot = FindObjectsByType<AppRoot>(FindObjectsSortMode.None)[0] ??
            throw new Exception("AppRoot not found");
        _playerStateService = appRoot.PlayerStateService;
    }

    public void Open()
    {
        gameObject.SetActive(true);
        _cardsText.text = string.Join("\n", _playerStateService.OwnedCards
            .Select(card => $"{card.cardId} x {card.count}"));
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
