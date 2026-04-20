using System;
using TMPro;
using UnityEngine;

public class ScorePerClickTextUI : MonoBehaviour
{
    
    [SerializeField] private TextMeshProUGUI scorePerClickText;

    private void Awake()
    {
       GameManager.Instance.OnScorePerClickChanged += RefreshUI;
    }

    private void RefreshUI(uint amount)
    {
        scorePerClickText.text = $"Очков за клик: {amount}";
    }
}
