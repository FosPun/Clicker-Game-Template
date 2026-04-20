using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Добавляем DOTween

public class UpgradeSlotUI : MonoBehaviour
{
    [SerializeField] private UpgradeSO _upgradeSO;
    [SerializeField] private TextMeshProUGUI upgradeText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Image upgradeImage;
    [SerializeField] private Image costImage;
    [SerializeField] private Button upgradeButton;
    
    [Header("Настройки анимации доступности")]
    [SerializeField] private Image buttonBackground; // Перетащи сюда фон кнопки
    [SerializeField] private Color canAffordColor = Color.white;
    [SerializeField] private Color cantAffordColor = new Color(0.5f, 0.5f, 0.5f, 0.8f); // Серый полупрозрачный
    [SerializeField] private float transitionDuration = 0.3f;

    private void Awake()
    {
        upgradeText.text = _upgradeSO.UpgradeDescription;
        costText.text = _upgradeSO.Cost.ToString();
        upgradeImage.sprite = _upgradeSO._Sprite;
        costImage.sprite = _upgradeSO._CostSprite;

        // Если фон не назначен вручную, попробуем взять его у кнопки
        if (buttonBackground == null)
            buttonBackground = upgradeButton.GetComponent<Image>();
    }

    private void OnEnable()
    {
        upgradeButton.onClick.AddListener(Upgrade);
        
        // Подписываемся на обновление счета
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += RefreshUI;
            // Сразу проверяем состояние при включении
            RefreshUI(GameManager.Instance.Score);
        }
    }

    private void OnDisable()
    {
        upgradeButton.onClick.RemoveListener(Upgrade);
        
        // Отписываемся, чтобы избежать ошибок
        if (GameManager.Instance != null)
            GameManager.Instance.OnScoreChanged -= RefreshUI;
    }

    private void RefreshUI(uint currentScore)
    {
        bool canAfford = currentScore >= _upgradeSO.Cost;

        // Анимируем цвет фона
        Color targetColor = canAfford ? canAffordColor : cantAffordColor;
        buttonBackground.DOColor(targetColor, transitionDuration).SetEase(Ease.InOutQuad);

        // Опционально: делаем кнопку неактивной для кликов, если денег нет
        upgradeButton.interactable = canAfford;
    }

    private void Upgrade()
    {
        if(GameManager.Instance.Score < _upgradeSO.Cost) return;
        
        GameManager.Instance.ReduceScore(_upgradeSO.Cost);
        GameManager.Instance.AdjustScorePerClick(_upgradeSO.ScorePerClick);
        GameManager.Instance.AdjustScorePerSecond(_upgradeSO.ScorePerSecond);
        
        // После покупки сразу обновляем состояние (счет уже изменился внутри ChangeScore)
        RefreshUI(GameManager.Instance.Score);
    }
}