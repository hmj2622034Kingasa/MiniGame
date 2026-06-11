using UnityEngine;
using System.Collections;

public class ButtonSpawner : MonoBehaviour
{
    public static ButtonSpawner Instance;

    public RectTransform buttonRect;

    bool stopSpawn = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SpawnButton();
    }

    public void SpawnButton()
    {
        if (stopSpawn) return;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(0.1f);

        float x = Random.Range(-350f, 350f);
        float y = Random.Range(-200f, 200f);

        buttonRect.anchoredPosition =
            new Vector2(x, y);

        buttonRect.gameObject.SetActive(true);
    }

    public void StopSpawn()
    {
        stopSpawn = true;
        buttonRect.gameObject.SetActive(false);
    }
}
