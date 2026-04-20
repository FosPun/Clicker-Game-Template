using DG.Tweening;
using UnityEngine;

public class MainButtonAnim : MonoBehaviour
{
    [SerializeField] private RectTransform buttonTransform;
    private Sequence animationSequence;

    public void PlayButtonEffect()
    {
        // Если анимация уже идет, сбрасываем её перед новым запуском
        animationSequence?.Kill(true);

        animationSequence = DOTween.Sequence();

        // 1. Немного увеличиваем масштаб (например, до 1.1)
        animationSequence.Append(buttonTransform.DOScale(1.1f, 0.15f).SetEase(Ease.OutQuad));

        // 2. Тряска влево-вправо (PunchPosition)
        // Параметры: направление/сила, длительность, частота, эластичность
        animationSequence.Append(buttonTransform.DOPunchPosition(new Vector3(10, 0, 0), 0.3f, 15, 0.5f));

        // 3. Возвращаем размер в исходное состояние (1.0)
        animationSequence.Append(buttonTransform.DOScale(1.0f, 0.15f).SetEase(Ease.InQuad));
    }
}
