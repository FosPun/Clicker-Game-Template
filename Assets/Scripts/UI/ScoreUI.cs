using System;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    
    private void OnEnable()
    {
        GameManager.Instance.OnScoreChanged += UpdateScoreText;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnScoreChanged -= UpdateScoreText;
    }

    private void UpdateScoreText(uint score)
    {
        scoreText.text = score.ToString();
    }
}
