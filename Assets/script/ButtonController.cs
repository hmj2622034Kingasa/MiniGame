using UnityEngine;

public class ButtonController : MonoBehaviour
{
    public int powerValue = 1;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip chargeSE;

    private RectTransform rectTransform;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnClickButton()
    {
        GameManager.Instance.AddPower(powerValue);

        if (chargeSE != null && audioSource != null)
        {
            audioSource.Stop(); // Å©ëOÇÃâπÇêÿÇÈ
            audioSource.PlayOneShot(chargeSE);
        }

        MoveRandom();
    }

    void MoveRandom()
    {
        float x = Random.Range(-350f, 350f);
        float y = Random.Range(-200f, 200f);

        rectTransform.anchoredPosition = new Vector2(x, y);
    }
}