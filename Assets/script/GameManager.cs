using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text resultText;
    public GameObject resultPanel;
    public static GameManager Instance;
    public RectTransform buttonRect;
    public int power = 0;
    public float gameTime = 5f;

    bool gameEnd = false;

    

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (gameEnd) return;

        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            gameEnd = true;

            ButtonSpawner.Instance.StopSpawn();

            BreakTiles();
        }
    }

    public void AddPower(int amount)
    {
        power += amount;
    }

    void BreakTiles()
    {
        int tileCount = power;

        string rank;

        if (tileCount >= 33)
        {
            rank = "S　マジでスゴイ!!!!!!!!";
        }
        else if (tileCount >= 30)
        {
            rank = "A　よくできました!!!";
        }
        else if (tileCount >= 20)
        {
            rank = "B　かなりすごい!";
        }
        else if (tileCount >= 10)
        {
            rank = "C　まだまだいける!";
        }
        else if (tileCount >= 1)
        {
            rank = "D　Try Again！";
        }
        else
        {
            rank = "E　わざと？";
        }

        resultPanel.SetActive(true);

        resultText.text =
            $"結果\n" +
            $"割れた瓦 : {tileCount}枚\n" +
            $"評価 : {rank}";
    }
}
