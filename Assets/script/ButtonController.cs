using UnityEngine;

public class ButtonController : MonoBehaviour
{
    public int powerValue = 1;
    private RectTransform rectTransform;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnClickButton()
    {
        GameManager.Instance.AddPower(powerValue);

        MoveRandom();
    }

    void MoveRandom()
    {
        float x = Random.Range(-350f, 350f);
        float y = Random.Range(-200f, 200f);
    }
}