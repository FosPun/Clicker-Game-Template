using UnityEngine;
using TMPro;
using DG.Tweening;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textElement;
    [SerializeField] private float duration = 1f;
    [SerializeField] private float moveDistance = 100f;

    public void Setup(uint amount)
    {
        textElement.text = $"+{amount}";

        // Анимация полета вверх
        transform.DOLocalMoveY(transform.localPosition.y + moveDistance, duration).SetEase(Ease.OutQuad);
        
        // Анимация исчезновения (альфа-канал)
        textElement.DOFade(0, duration).OnComplete(() => {
            Destroy(gameObject); // Удаляем объект после завершения анимации
        });
    }
}