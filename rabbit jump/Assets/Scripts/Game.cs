using System.Linq;
using TMPro;
using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private GameObject[] platformPrefabs;
    [SerializeField] private Transform player;
    [SerializeField] private Transform camera;
    [SerializeField] private float spawnYOffset = 5f;
    [SerializeField] private float minX = -5;
    [SerializeField] private float maxX = 5f;
    [SerializeField] private float minY = 1.5f;
    [SerializeField] private float maxY = 2f;

    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private TextMeshProUGUI dead_text;
    [SerializeField] private GameObject game_over;

    private float lastSpawnY;
    int score;
    bool isDead = false;

    private void Start()
    {
        lastSpawnY = player.position.y;
        SpawnPlatforms(5);
        score = 0;
        text.text = "Score: " + score;
    }

    private void Update()
    {
        if (player.position.y + spawnYOffset >= lastSpawnY)
        {
            SpawnPlatforms(5);
        }

        SetScore();
        HaveDied();
    }

    private void HaveDied()
    {
        if (!isDead && player.position.y < camera.position.y - 5f)
        {
            isDead = true;
            Time.timeScale = 0f;
            dead_text.text = "Score: " + score;
            game_over.SetActive(true);
            CheckScore();
        }
    }

    private void CheckScore()
    {
        string savedScores = PlayerPrefs.GetString("TopScores", "0|00.00,0|00.00,0|00.00,0|00.00");
        ScoreRecord[] topScores = savedScores.Split(',').Select(ScoreRecord.FromString).ToArray();

        string currentDate = System.DateTime.Now.ToString("dd.MM");

        for (int i = 0; i < topScores.Length; i++)
        {
            if (score > topScores[i].score)
            {
                for (int j = topScores.Length - 1; j > i; j--)
                {
                    topScores[j] = topScores[j - 1];
                }
                topScores[i] = new ScoreRecord(score, currentDate);
                break;
            }
        }

        string scoresString = string.Join(",", topScores.Select(r => r.ToString()));
        PlayerPrefs.SetString("TopScores", scoresString);
        PlayerPrefs.Save();
    }

    private void SetScore()
    {
        if (Mathf.FloorToInt(player.position.y) > score)
        {
            score = Mathf.FloorToInt(player.position.y);
            text.text = "Score: " + score;
        }
    }

    private void SpawnPlatforms(int count)
    {
        for (int i = 0; i < count; i++)
        {
            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            lastSpawnY += y;

            Instantiate(platformPrefabs[Random.Range(0, platformPrefabs.Length)], new Vector2(x, lastSpawnY), Quaternion.identity);
        }
    }
}


public struct ScoreRecord
{
    public int score;
    public string date;

    public ScoreRecord(int score, string date)
    {
        this.score = score;
        this.date = date;
    }

    public override string ToString()
    {
        return score + "|" + date;
    }

    public static ScoreRecord FromString(string s)
    {
        string[] parts = s.Split('|');
        int score = int.Parse(parts[0]);
        string date = parts[1];
        return new ScoreRecord(score, date);
    }
}