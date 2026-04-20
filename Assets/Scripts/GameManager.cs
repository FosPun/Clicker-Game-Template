using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Action<uint> OnScoreChanged;
    public Action<uint> OnScorePerClickChanged;
    public Action<uint> OnScorePerSecondChanged;
    
    public uint Score = 0;
    
    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private RectTransform canvasTransform;
    [SerializeField] private Button mainButton;
    
    
    private uint scorePerClick = 1;
    private uint scorePerSecond = 0;

    private float timer = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        mainButton.onClick.AddListener(AddScoreOnClick);
    }
    private void OnDisable()
    {
        mainButton.onClick.RemoveAllListeners();
    }
    public void AdjustScorePerClick(uint amount)
    {
        scorePerClick += amount;
        OnScorePerClickChanged?.Invoke(scorePerClick);
    }
    public void AdjustScorePerSecond(uint amount)
    {
        scorePerSecond += amount;
        OnScorePerSecondChanged?.Invoke(scorePerSecond);
    }
    public void AddScore(uint amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }
    public void ReduceScore(uint amount)
    {
        Score -= amount;
        OnScoreChanged?.Invoke(Score);
    }
    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        AddScoreOnSecond();
    }

    private void AddScoreOnClick()
    {
        Score += scorePerClick;
        OnScoreChanged?.Invoke(Score);
        
        SpawnFloatingText();
    }
    private void AddScoreOnSecond()
    {
        if (!(timer >= 1)) return;
        Score += scorePerSecond;
        timer = 0;
        OnScoreChanged?.Invoke(Score);
    }
    private void SpawnFloatingText()
    {
        if (floatingTextPrefab == null) return;

        // Создаем текст в позиции курсора (для UI)
        GameObject textObj = Instantiate(floatingTextPrefab, canvasTransform);
    
        // Устанавливаем позицию текста в место клика мыши
        textObj.transform.position = mainButton.transform.position;

        // Инициализируем анимацию
        if (textObj.TryGetComponent(out FloatingText ft))
        {
            ft.Setup(scorePerClick);
        }
    }
}
