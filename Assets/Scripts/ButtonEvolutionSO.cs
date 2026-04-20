using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ButtonEvolution", menuName = "Scriptable Objects/Button Evolution")]
public class ButtonEvolutionSO : ScriptableObject
{
    [Serializable]
    public struct EvolutionStage
    {
        public int scoreThreshold; // Порог очков
        public Sprite buttonSprite; // Спрайт для этого порога
        public AudioClip ClipOnClick;
    }

    public Sprite defaultSprite; // Спрайт, если очков меньше первого порога
    public AudioClip defaultClip; // Спрайт, если очков меньше первого порога
    public List<EvolutionStage> stages; // Список стадий (лучше держать отсортированным по возрастанию)
}