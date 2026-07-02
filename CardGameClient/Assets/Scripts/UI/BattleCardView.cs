using System;
using System.Linq;
using CardGame.Client.Cards;
using CardGame.Contracts.Battle;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public sealed class BattleCardView : MonoBehaviour
{
    private const string CardImageAddressPrefix = "Assets/Images/cards/";

    [Header("UI")]
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private GameObject _frontFace;
    [SerializeField] private GameObject _backFace;
    [SerializeField] private GameObject _cardObject;

    [Header("Stats")]
    [SerializeField] private Image _cardImage;
    [SerializeField] private GameObject _manaIcon;
    [SerializeField] private TMP_Text _manaText;
    [SerializeField] private GameObject _attackIcon;
    [SerializeField] private TMP_Text _attackText;
    [SerializeField] private GameObject _healthIcon;
    [SerializeField] private TMP_Text _healthText;

    private Action<BattleCardView> _onClick;
    private AsyncOperationHandle<Sprite> _cardImageHandle;
    private int _cardImageLoadVersion;

    public string InstanceId { get; private set; } = string.Empty;

    public bool IsFaceDown { get; private set; }

    private void Awake()
    {
        _button.onClick.AddListener(() => _onClick?.Invoke(this));
    }

    private void OnDestroy()
    {
        ReleaseCardImage();
    }

    public void BindCardBack()
    {
        InstanceId = string.Empty;
        IsFaceDown = true;
        _onClick = null;
        _frontFace.SetActive(false);
        _backFace.SetActive(true);
        _label.text = string.Empty;
        ClearCardImage();
        SetSelected(false);
        SetInteractable(false);
    }

    public void BindHandCard(
        HandCardResponse card,
        string displayName,
        Action<BattleCardView> onClick)
    {
        InstanceId = card.InstanceId;
        IsFaceDown = false;
        _onClick = onClick;
        _frontFace.SetActive(true);
        _backFace.SetActive(false);
        _label.text = displayName;
        _manaIcon.SetActive(true);
        _manaText.text = card.Cost.ToString();
        _attackIcon.SetActive(true);
        _attackText.text = card.Attack.ToString();
        _healthIcon.SetActive(true);
        _healthText.text = card.Health.ToString();
        LoadCardImage(card.CardId);
        SetInteractable(true);
        SetSelected(false);
    }

    public void BindMinion(
        BoardMinionResponse minion,
        string displayName,
        Action<BattleCardView> onClick)
    {
        InstanceId = minion.InstanceId;
        IsFaceDown = false;
        _onClick = onClick;
        _frontFace.SetActive(true);
        _backFace.SetActive(false);
        _label.text = displayName;
        _manaIcon.SetActive(false);
        _attackIcon.SetActive(true);
        _attackText.text = minion.Attack.ToString();
        _healthIcon.SetActive(true);
        _healthText.text = minion.Health.ToString();
        LoadCardImage(minion.CardId);
        SetInteractable(true);
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (_cardObject == null)
        {
            return;
        }

        var anchoredPosition = selected ? new Vector2(0f, 20f) : Vector2.zero;
        _cardObject.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
    }

    public void SetInteractable(bool interactable)
    {
        _button.interactable = interactable;
    }

    private void LoadCardImage(int cardId)
    {
        var address = GetCardImageAddress(cardId);
        if (address == null)
        {
            ClearCardImage();
            return;
        }

        _cardImageLoadVersion++;
        var loadVersion = _cardImageLoadVersion;

        ReleaseCardImage();
        _cardImageHandle = Addressables.LoadAssetAsync<Sprite>(address);
        _cardImageHandle.Completed += handle => OnCardImageLoaded(handle, loadVersion);
    }

    private void OnCardImageLoaded(
        AsyncOperationHandle<Sprite> handle,
        int loadVersion)
    {
        if (loadVersion != _cardImageLoadVersion)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }

            return;
        }

        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogWarning($"Failed to load card image: {handle.OperationException?.Message}");
            ClearCardImage();
            return;
        }

        if (_cardImage != null)
        {
            _cardImage.sprite = handle.Result;
        }
    }

    private static string GetCardImageAddress(int cardId)
    {
        var cardData = CardDatabase.Cards.FirstOrDefault(card => card.id == cardId);
        if (cardData == null || string.IsNullOrEmpty(cardData.addressableKey))
        {
            return null;
        }

        return CardImageAddressPrefix + cardData.addressableKey;
    }

    private void ClearCardImage()
    {
        _cardImageLoadVersion++;

        if (_cardImage != null)
        {
            _cardImage.sprite = null;
        }

        ReleaseCardImage();
    }

    private void ReleaseCardImage()
    {
        if (_cardImageHandle.IsValid())
        {
            Addressables.Release(_cardImageHandle);
        }

        _cardImageHandle = default;
    }
}
