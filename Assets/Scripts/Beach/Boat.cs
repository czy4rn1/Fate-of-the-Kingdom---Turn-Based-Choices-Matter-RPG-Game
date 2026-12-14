using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class Boat : MonoBehaviour
{
    public Player player;
    public DialogueManager dialogueManager;
    public PlayerDetection playerDetection;
    public BlackoutManager blackoutManager;
    public InitInteraction initInteraction;
    public PlayDialogueLines dialoguePlayer;
    public string[] mayhemIslandLines;
    public GameObject fisherman;
    public PlayableDirector moveCamera;
    public SceneLoader sceneLoader;
    byte type = 0;
    void Start()
    {
        if (WorldState.Instance.currentLevel == "Volsen")
        {
            sceneLoader = GetComponent<SceneLoader>();
            if (WorldState.Instance.fisher_state < (byte)WorldState.Fisher.questEnded) Destroy(gameObject);
            if (fisherman != null) if (WorldState.Instance.fisher_state == (byte)WorldState.Fisher.killed) Destroy(fisherman);
        }
    }
    void Update()
    {
        if (initInteraction.Interaction())
        {
            if (WorldState.Instance.currentLevel == "Beach")
            {
                if(WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Flood)
                {
                    sceneLoader.sceneName = "MayhemIsland";
                    StartCoroutine(sceneLoader.LoadArea());
                }
                else {
                    if (WorldState.Instance.fisher_state >= (byte)WorldState.Fisher.questEnded)
                    {
                        StartCoroutine(LoadTransition());
                    }
                    else {
                        StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"There's a boat here. It might be useful."}, initInteraction.CloseInteraction));
                    }
                }
            }
            else if (WorldState.Instance.currentLevel == "Volsen")
            {
                if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.MayhemIsland && WorldState.Instance.fisher_state == (byte)WorldState.Fisher.willHelp)
                {
                    type = 0;
                    dialoguePlayer.PlayCommand("Fisherman: Where to, my friend?\n1. Go to Mayhem Island\n2. Go to the Beach\n3. Leave", 3, OnChosenCommand);
                }
                else StartCoroutine(LoadTransition());
            }
            else if (WorldState.Instance.currentLevel == "MayhemIsland") {
                type = 1;
                dialoguePlayer.PlayCommand("Fisherman: Where to, my friend?\n1. Towards Volsen\n2. Go to the Beach\n3. Leave", 3, OnChosenCommand);
            }
        }
    }

    void OnChosenCommand(int command)
    {
        if (type == 0) {
            if (command == 0)
            {
                if (WorldState.Instance.mayhem_state <= (byte)WorldState.Mayhem.NotEntered)
                {
                    StartCoroutine(MayhemIsland());
                }
                else StartCoroutine(sceneLoader.LoadArea());
            }
            else if (command == 1) StartCoroutine(LoadTransition());
            else initInteraction.CloseInteraction(command);
        }
        else if (type == 1)
        {
            if (command == 0)
            {
                sceneLoader.sceneName = "Volsen";
                StartCoroutine(sceneLoader.LoadArea());
            }
            else if (command == 1)
            {
                sceneLoader.sceneName = "Beach";
                StartCoroutine(sceneLoader.LoadArea());
            }
            else initInteraction.CloseInteraction(command);
        }
        type = 0;
    }

    IEnumerator LoadTransition()
    {
        if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine); 
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        while (blackoutManager.curAlpha < 1f) yield return null;
        SceneManager.LoadScene("BoatTransition");
    }

    IEnumerator MayhemIsland()
    {
        if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine); 
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        if (moveCamera != null) moveCamera.Play();
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(true));
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(mayhemIslandLines));
        yield return StartCoroutine(sceneLoader.LoadArea());
    }
}
