using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler
{
    [Header("Настройки цвета")]
    public Color hoverColor = new Color(0.7f, 0.9f, 1f, 1f);
    public Color clickColor = new Color(0.5f, 0.8f, 1f, 1f);
    private Color _originalColor;

    [Header("Настройки анимации")]
    public float duration = 0.2f;
    public float hoverScale = 1.05f;

    [SerializeField] private Image _backgroundImage;
    private Vector3 _originalScale;

    private void Start()
    {
        _originalColor = _backgroundImage.color;
        _originalScale = _backgroundImage.gameObject.transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Плавно меняем цвет и увеличиваем кнопку при наведении курсора
        _backgroundImage.DOColor(hoverColor, duration).SetEase(Ease.OutQuad);
        transform.DOScale(_originalScale * hoverScale, duration).SetEase(Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Возвращаем исходные значения, когда курсор уходит
        _backgroundImage.DOColor(_originalColor, duration).SetEase(Ease.OutQuad);
        transform.DOScale(_originalScale, duration).SetEase(Ease.OutQuad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Эффект нажатия: немного уменьшаем размер и делаем цвет темнее/ярче
        _backgroundImage.DOColor(clickColor, duration / 2).SetEase(Ease.OutQuad);
        transform.DOScale(_originalScale * 0.95f, duration / 2).SetEase(Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Возврат к состоянию наведения после отпускания кнопки мыши
        _backgroundImage.DOColor(hoverColor, duration / 2).SetEase(Ease.OutQuad);
        transform.DOScale(_originalScale * hoverScale, duration / 2).SetEase(Ease.OutBack);
    }
    
    private void OnDestroy()
    {
        // Обязательно очищаем активные твины при удалении объекта, чтобы избежать ошибок утечки памяти
        transform.DOKill();
        _backgroundImage.DOKill();
    }
}