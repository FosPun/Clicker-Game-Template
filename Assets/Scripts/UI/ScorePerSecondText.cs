using TMPro;
using UnityEngine;

public class ScorePerSecondText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scorePerSecondText;

    private void Awake()
    {
        GameManager.Instance.OnScorePerSecondChanged += RefreshUI;
    }

    private void RefreshUI(uint amount)
    {
        scorePerSecondText.text = $"Очков в секунду: {amount}";
    }
}
