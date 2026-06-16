using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text resultText;
    public GameObject resultPanel;
    public static GameManager Instance;

    public int power = 0;
    public float gameTime = 5f;

    bool gameEnd = false;
    public bool neverPressed = true;

    [Header("SE")]
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip startSE;   // 追加（開始SE）
    [SerializeField] private AudioClip gongSE;
    [SerializeField] private AudioClip finishGongSE;

    [SerializeField] private AudioClip fanfareSE;
    [SerializeField] private AudioClip cheerSE;
    [SerializeField] private AudioClip booSE;

    [Header("Rank SE")]
    [SerializeField] private AudioClip rankSSE;
    [SerializeField] private AudioClip rankASE;
    [SerializeField] private AudioClip rankBtoDSE;
    [SerializeField] private AudioClip rankESE;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        //  開始SE（追加）
        if (audioSource != null && startSE != null)
        {
            audioSource.PlayOneShot(startSE);
        }

        // ゴング（少し遅らせても良い）
        if (audioSource != null && gongSE != null)
        {
            audioSource.PlayOneShot(gongSE);
        }
    }

    private void Update()
    {
        if (gameEnd) return;

        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            gameEnd = true;

            ButtonSpawner.Instance.StopSpawn();

            if (audioSource != null && finishGongSE != null)
            {
                audioSource.PlayOneShot(finishGongSE);
            }

            if (!neverPressed && fanfareSE != null)
            {
                audioSource.PlayOneShot(fanfareSE);
            }

            PlayRankSE();

            if (audioSource != null)
            {
                if (neverPressed && booSE != null)
                    audioSource.PlayOneShot(booSE);
                else if (cheerSE != null)
                    audioSource.PlayOneShot(cheerSE);
            }

            BreakTiles();
        }
    }

    public void AddPower(int amount)
    {
        power += amount;
        neverPressed = false;
    }

    void PlayRankSE()
    {
        int tileCount = power;

        if (audioSource == null) return;

        if (tileCount >= 33)
        {
            if (rankSSE != null) audioSource.PlayOneShot(rankSSE);
        }
        else if (tileCount >= 30)
        {
            if (rankASE != null) audioSource.PlayOneShot(rankASE);
        }
        else if (tileCount >= 1)
        {
            if (rankBtoDSE != null) audioSource.PlayOneShot(rankBtoDSE);
        }
        else
        {
            if (rankESE != null) audioSource.PlayOneShot(rankESE);
        }
    }

    void BreakTiles()
    {
        int tileCount = power;

        string rank;

        if (tileCount >= 33) rank = "S　マジでスゴイ!!!!!!!!";
        else if (tileCount >= 30) rank = "A　よくできました!!!";
        else if (tileCount >= 20) rank = "B　かなりすごい!";
        else if (tileCount >= 10) rank = "C　まだまだいける!";
        else if (tileCount >= 1) rank = "D　Try Again！";
        else rank = "E　わざと？";

        resultPanel.SetActive(true);

        resultText.text =
            $"結果\n" +
            $"割れた瓦 : {tileCount}枚\n" +
            $"評価 : {rank}";

        Invoke(nameof(ReturnToTitle), 3f);
    }

    void ReturnToTitle()
    {
        SceneManager.LoadScene("TittleScene");
    }
}