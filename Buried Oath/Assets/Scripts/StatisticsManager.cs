using System;
using TMPro;
using UnityEngine;

public class StatisticsManager : MonoBehaviour
{
    SaveSystem saveSystem;
    ScoreData scoreData;

    [SerializeField] TextMeshProUGUI gameTimeString;
    [SerializeField] TextMeshProUGUI deathCountString;

    void Start()
    {
        saveSystem = SaveSystem.Instance;
        scoreData = saveSystem.LoadScore();
        if(scoreData == null)
        {
            gameTimeString.text = "--:--:--";
            deathCountString.text = "-";
        }
        else
        {
            int totalSeconds = Mathf.FloorToInt(scoreData.gameTime);
            int hours = totalSeconds / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int seconds = totalSeconds % 60;
            string formattedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);

            gameTimeString.text = formattedTime;
            deathCountString.text = scoreData.playerDeathCount.ToString();
        }
    }
}
