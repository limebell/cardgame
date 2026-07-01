using System;
using CardGame.Contracts.Battle;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleCardView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private GameObject _frontFace;
    [SerializeField] private GameObject _backFace;
    [SerializeField] private GameObject _cardImageObject;

    [Header("Stats")]
    [SerializeField] private GameObject _manaIcon;
    [SerializeField] private TMP_Text _manaText;
    [SerializeField] private GameObject _attackIcon;
    [SerializeField] private TMP_Text _attackText;
    [SerializeField] private GameObject _healthIcon;
    [SerializeField] private TMP_Text _healthText;

    private Action<BattleCardView> _onClick;

    public string InstanceId { get; private set; } = string.Empty;

    public bool IsFaceDown { get; private set; }

    private void Awake()
    {
        _button.onClick.AddListener(() => _onClick?.Invoke(this));
    }

    public void BindCardBack()
    {
        InstanceId = string.Empty;
        IsFaceDown = true;
        _onClick = null;
        _frontFace.SetActive(false);
        _backFace.SetActive(true);
        _label.text = string.Empty;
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
        SetInteractable(true);
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (_cardImageObject == null)
        {
            return;
        }

        var anchoredPosition = selected ? new Vector2(0f, 20f) : Vector2.zero;
        _cardImageObject.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
    }

    public void SetInteractable(bool interactable)
    {
        _button.interactable = interactable;
    }
}
