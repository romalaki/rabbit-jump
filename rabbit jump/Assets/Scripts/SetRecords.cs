using System.Linq;
using TMPro;
using UnityEngine;

public class SetRecords : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] texts;

    void Start()
    {
        DisplayTopScores();
    }

    private void DisplayTopScores()
    {
        string savedScores = PlayerPrefs.GetString("TopScores", "0|00.00,0|00.00,0|00.00,0|00.00");
        ScoreRecord[] topScores = savedScores.Split(',').Select(ScoreRecord.FromString).ToArray();

        for (int i = 0; i < topScores.Length; i++)
        {
            if(topScores[i].score>0)
                texts[i].text = ($"{topScores[i].score} - {topScores[i].date}");
            else
                texts[i].text = ($"{i + 1}: ---");
        }
    }
}
