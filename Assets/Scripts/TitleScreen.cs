using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public BlackoutManager blackoutManager;
    void Start()
    {
        blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(true));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)) StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        if (WorldState.Instance != null) Destroy(WorldState.Instance.gameObject);
        if (PlayerData.Instance != null) Destroy(PlayerData.Instance.gameObject);
        WorldState.ClearInstance();
        PlayerData.ClearInstance();
        yield return null;
        new GameObject("WorldState").AddComponent<WorldState>();
        new GameObject("PlayerData").AddComponent<PlayerData>();
        if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine);
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        SceneManager.LoadScene("OpeningCutscene");
    }
    
}
