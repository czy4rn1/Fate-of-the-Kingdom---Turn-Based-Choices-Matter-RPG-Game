using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class CastleMainPaths : MonoBehaviour
{
    public GameObject defaultEscape;
    public GameObject keyStolenPath;
    public PlayableDirector entryScene;
    public PlayableDirector playableDirector;
    public DialogueManager dialogueManager;
    public BlackoutManager blackoutManager;
    public Player player;

    void Start()
    {
         dialogueManager.timelineDirector = entryScene;
        dialogueManager.timelineDirector.Play();
        if (WorldState.Instance.keyStolen)
        {
            defaultEscape.SetActive(false);
            Destroy(defaultEscape);
            keyStolenPath.SetActive(true);
            StartCoroutine(Choice());
        }
        else {
            defaultEscape.SetActive(true);
            keyStolenPath.SetActive(false);
            Destroy(keyStolenPath);
            StartCoroutine(GiveControl());
        }
        blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(true));
    }

    IEnumerator Choice()
    {
        while(entryScene.gameObject.activeInHierarchy) yield return null;
        dialogueManager.timelineDirector = playableDirector;
        playableDirector.Play();
    }

    IEnumerator GiveControl()
    {
        while (entryScene.gameObject.activeInHierarchy) yield return null;
        player.isControllable = true;
        
    }

}
