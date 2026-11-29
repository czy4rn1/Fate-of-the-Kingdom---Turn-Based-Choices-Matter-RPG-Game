using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoEnd : MonoBehaviour
{
    InitInteraction initInteraction;
    public PlayDialogueLines dialoguePlayer;
    public BlackoutManager blackoutManager;

    void Start()
    {
        initInteraction = GetComponent<InitInteraction>();
    }

    
    void Update()
    {
        if (!WorldState.Instance.endingReached) {
            initInteraction.EnableInteraction(false);
            return;
        }
        initInteraction.enabled = true;
        initInteraction.EnableInteraction(true);
        if (initInteraction.Interaction())
        {
            dialoguePlayer.PlayCommand("Are you ready for the final battle?\n1. Not yet\n2. Put an end to Magnus' reign", 2, OnChosenCommand);
        }
    }

    void OnChosenCommand(int command)
    {
        if (command == 1)
        {
            StartCoroutine(Begin());
        } else initInteraction.CloseInteraction(command);
    }
    IEnumerator Begin()
    {
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        SceneManager.LoadScene("EndingPart1");
    }

    

    
}
