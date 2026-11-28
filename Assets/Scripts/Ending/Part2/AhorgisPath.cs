using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AhorgisPath : AbstractPath
{
    public PlayDialogueLines dialoguePlayer;
    public Combat combat;
    public Player player;
    public Portal playerPortal;
    public Portal playerShadow;
    public CharacterAnimation ponter;
    public Enemy magnus;
    public Magnus cameraShake;
    WaitTimer waitTimer = new WaitTimer();
    public BlackoutManager blackoutManager;
    public Portal flashScreen;
    public Portal magnusGlassBox;

    public string[] posessedPre;
    public string[] posessedPost;

    public string[] preFight;
    public string[] preFightFlood;
    public string[] postFight;
    public string[] postFightFlood;

    public string[] ponterFight;

    public SpriteRenderer trident;
    public Portal tridentShadow;
    Color tridentColor;
    public SpriteRenderer magnusThrone;
    public Color vanquishColor;
    public Color playerDeadColor;

    override public IEnumerator StartPath()
    {
        tridentColor = trident.color;
        Color playerColor = player.GetComponent<SpriteRenderer>().color;
        Vector2 ogPos = magnus.transform.position;
        yield return null;
        
        if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Trident) yield return StartCoroutine(dialoguePlayer.PlayDialogue(preFight));
        else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Flood) yield return StartCoroutine(dialoguePlayer.PlayDialogue(preFightFlood));
        else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Posessed) yield return StartCoroutine(dialoguePlayer.PlayDialogue(posessedPre));

        combat.enemies[0] = magnus;
        combat.disableEscape = true;
        StartCoroutine(combat.StartBattle());
        while(!player.isControllable) yield return null;
        player.isControllable = false;
        player.GetComponent<SpriteRenderer>().flipX = false;
        cameraShake.cameraController.followPlayer = false;
        magnus.transform.position = ogPos;

        if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Flood)
        {
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(postFightFlood[..3]));
            yield return StartCoroutine(StartVanquish(2));
            Coroutine coroutine = StartCoroutine(cameraShake.CameraShake());
            yield return StartCoroutine(StartVanquish(1));
            yield return StartCoroutine(waitTimer.Wait(1f));
            flashScreen.gameObject.SetActive(true);
            yield return StartCoroutine(waitTimer.Wait(2f));
            StopCoroutine(coroutine);
            Destroy(magnusThrone.gameObject);
            yield return StartCoroutine(waitTimer.Wait(2f));
            flashScreen.visible = false;
            yield return StartCoroutine(waitTimer.Wait(1f));
            player.GetComponent<SpriteRenderer>().color = playerColor;
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(postFightFlood[3..]));
            dialoguePlayer.PlayCommand(postFightFlood[postFightFlood.Length-1]+"\n1. You are right\n2. I won't let you stop me", 2, OnChosenCommand);

        }
        else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Trident)
        {
            trident.gameObject.SetActive(true);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(postFight));          
            yield return StartCoroutine(StartVanquish(0));
            Coroutine coroutine = StartCoroutine(cameraShake.CameraShake());
            yield return StartCoroutine(StartVanquish(1));
            yield return StartCoroutine(waitTimer.Wait(1f));
            flashScreen.gameObject.SetActive(true);
            yield return StartCoroutine(waitTimer.Wait(2f));
            StopCoroutine(coroutine);
            Destroy(magnusThrone.gameObject);
            yield return StartCoroutine(waitTimer.Wait(2f));
            flashScreen.visible = false;
            yield return StartCoroutine(waitTimer.Wait(1f));
            trident.color = tridentColor;
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Ponter: It's finally over. Magnus' reign is no more.", "!<NAME>!: I can't believe we've done it!", 
            "!<NAME>!: I'm so tired. Let's get back to town and rest up... I'm going to sleep for 3 days straight!", "Ponter: What about the king of Ahorgis?", "!<NAME>!: My brain is fried right now. We can discuss it another day...", 
            "!<NAME>!: We've won."}));
            trident.GetComponent<Portal>().visible = false;
            tridentShadow.visible = false;
            yield return StartCoroutine(MoveCharacter());
            if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine);
            yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false)); 
            SceneManager.LoadScene("EndingPart3");  
        }
        else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Posessed)
        {
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(posessedPost[..3]));
            magnusGlassBox.gameObject.SetActive(true);
            yield return StartCoroutine(waitTimer.Wait(2f));
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(posessedPost[3..8]));
            magnusGlassBox.visible = magnusThrone.GetComponent<Portal>().visible = false;
            yield return StartCoroutine(waitTimer.Wait(2f));
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(posessedPost[8..]));
            yield return StartCoroutine(MoveCharacter());
            if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine);
            yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false)); 
            SceneManager.LoadScene("EndingPart3");  
        }

    }

    IEnumerator KillPlayer()
    {
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"!<NAME>!: All I wanted to do was to defeat Magnus.", "!<NAME>!: I know what I've done, and if I got the chance to go back in time, I would do the same.",
        "!<NAME>!: I understand that the crime I've commited is unjustifiable. And I'm fine with my fate.", "!<NAME>!: Please, end me.", "Ponter: I'm sorry, !<NAME>!"}));
        yield return StartCoroutine(StartVanquish(2, true));
        yield return StartCoroutine(waitTimer.Wait(2f));
        playerPortal.visible = false;
        playerShadow.visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        yield return StartCoroutine(MoveCharacter());
        WorldState.Instance.ahorgis_state = (byte)WorldState.Ahorgis.PlayerDead;
        if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine);
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        SceneManager.LoadScene("EndingPart3"); 
    }

    IEnumerator FightPonter()
    {
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"!<NAME>!: It had to be done this way!", "!<NAME>!: If you really want to die this much, so be it! Let's fight!"}));
        combat.enemies[0] = ponter.GetComponent<Enemy>();
        combat.disableEscape = true;
        StartCoroutine(combat.StartBattle());
        while(!player.isControllable) yield return null;
        player.isControllable = false;
        player.GetComponent<SpriteRenderer>().flipX = false;
        cameraShake.cameraController.followPlayer = false;
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"!<NAME>!: I'm so sorry it had to be this way.", "!<NAME>!: You left me no choice...", "!<NAME>!: Or was it me, that left you no choice?", "!<NAME>!: The mission is done."}));
        yield return StartCoroutine(MoveCharacter());
        WorldState.Instance.ahorgis_state = (byte)WorldState.Ahorgis.PonterDead;
        if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine);
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        SceneManager.LoadScene("EndingPart3"); 

    }

    void OnChosenCommand(int command)
    {
        if (command == 0)
        {
            StartCoroutine(KillPlayer());
        }
        else if (command == 1)
        {
            StartCoroutine(FightPonter());
        }
    }

    IEnumerator StartVanquish(byte type, bool killPlayer = false) // 0 - trident, 1 - magnus
    {
        Color curColor;
        if (type == 0)
        {
            curColor = trident.color;
        }
        else if (type == 1)
        {
            curColor = magnusThrone.color;   
        }
        else
        {
            curColor = player.GetComponent<SpriteRenderer>().color;
        }
        for (float time = 0f; time < 1f; time+=Time.deltaTime)
        {
            if (type == 1) magnusThrone.color = Color.Lerp(curColor, vanquishColor, time / 1f);
            else if (type == 0) trident.color = Color.Lerp(curColor, vanquishColor, time / 1f);
            else {
                if (!killPlayer) player.GetComponent<SpriteRenderer>().color = Color.Lerp(curColor, vanquishColor, time / 1f);
                else player.GetComponent<SpriteRenderer>().color = Color.Lerp(curColor, playerDeadColor, time / 1f);
            }
            yield return null;
        }

    }

    IEnumerator MoveCharacter()
    {
        float moveSpeed = 3f;
        Vector2 targetPos = new Vector2(-0.85f, -7.41f);;
        player.StopMoving();
        if (ponter != null) ponter.isRunning = true;
        while (Vector2.Distance(player.transform.position, targetPos) > 0.05f)
        {              
            player.characterAnimation.isRunning = true; 
            player.transform.position = Vector2.MoveTowards(player.transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }
        if (ponter != null) ponter.isRunning = false;
        player.characterAnimation.isRunning = false; 

    }
}
