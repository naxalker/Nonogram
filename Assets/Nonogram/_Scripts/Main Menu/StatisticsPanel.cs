using System;
using System.Collections;
using TMPro;
using UnityEngine;
using Zenject;

public class StatisticsPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _completedLevelsText;
    [SerializeField] private TextMeshProUGUI _noMistakesLevelsText;
    [SerializeField] private TextMeshProUGUI _attemptsSpentText;
    [SerializeField] private TextMeshProUGUI _averageTimeText;
    [SerializeField] private TextMeshProUGUI _totalTimeText;

    private StatisticsManager _statisticsManager;

    [Inject]
    private void Construct(StatisticsManager statisticsManager)
    {
        _statisticsManager = statisticsManager;
    }

    private void Start()
    {
        UpdateText();
        StartCoroutine(UpdateTotalTime());
    }

    private void UpdateText()
    {
        _completedLevelsText.text =
            _statisticsManager.CompletedLevels.ToString();

        _noMistakesLevelsText.text =
            _statisticsManager.NoMistakesLevels.ToString();

        _attemptsSpentText.text =
            _statisticsManager.AttemptsSpent.ToString();

        if (_statisticsManager.AverageTime == 0)
        {
            _averageTimeText.text = "-";
        }
        else
        {
            TimeSpan averageTime =
                TimeSpan.FromSeconds(_statisticsManager.AverageTime);

            _averageTimeText.text =
                averageTime.ToString(@"mm\:ss");
        }
    }

    private IEnumerator UpdateTotalTime()
    {
        while (true)
        {
            TimeSpan totalTime =
                TimeSpan.FromSeconds(_statisticsManager.TotalTime);

            _totalTimeText.text =
                totalTime.ToString(@"hh\:mm\:ss");

            yield return new WaitForSeconds(1f);
        }
    }
}
