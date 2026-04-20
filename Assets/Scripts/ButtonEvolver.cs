using System;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.Audio;

public class ButtonEvolver : MonoBehaviour
{
    [SerializeField] private ButtonEvolutionSO evolutionData;
    [SerializeField] private Image targetImage;
    private SoundManager soundManager;

    private void Awake()
    {
        soundManager = SoundManager.Instance;
    }

    private void OnEnable()
    {
        // Подписываемся на изменение счета из нашего GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateButtonInfo;
            // Сразу проверяем текущий счет при включении
            UpdateButtonInfo(GameManager.Instance.Score);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnScoreChanged -= UpdateButtonInfo;
    }

    private void UpdateButtonInfo(uint currentScore)
    {
        if (evolutionData == null || targetImage == null) return; 

        // Ищем самую высокую стадию, порог которой мы достигли
        // Мы фильтруем список стадий по Score
        var reachedStage = evolutionData.stages
            .Where(s => currentScore >= s.scoreThreshold)
            .OrderByDescending(s => s.scoreThreshold)
            .FirstOrDefault();

        // Если стадия найдена — ставим её спрайт, иначе — дефолтный
        if (reachedStage.buttonSprite != null)
        {
            targetImage.sprite = reachedStage.buttonSprite;
            targetImage.SetNativeSize();
            soundManager.Setup(reachedStage.ClipOnClick);
            
        }
        else
        {
            targetImage.sprite = evolutionData.defaultSprite;
            soundManager.Setup(evolutionData.defaultClip);
            targetImage.SetNativeSize();
        }
    }
    
}