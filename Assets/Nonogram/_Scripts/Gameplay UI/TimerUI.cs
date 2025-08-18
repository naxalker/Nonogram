using TMPro;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TimerUI : MonoBehaviour
{
    private TextMeshProUGUI _timerText;

    private LevelManager _levelManager;

    [Inject]
    private void Construct(LevelManager levelManager)
    {
        _levelManager = levelManager;
    }

    private void Awake()
    {
        _timerText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        int minutes = Mathf.FloorToInt(_levelManager.ElapsedTime / 60f);
        int seconds = Mathf.FloorToInt(_levelManager.ElapsedTime % 60f);

        _timerText.text = $"{minutes:00}:{seconds:00}";
    }
}
