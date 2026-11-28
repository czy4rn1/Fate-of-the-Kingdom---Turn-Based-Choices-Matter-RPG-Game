using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BlossomGardenPath : AbstractPath
{

    public PlayDialogueLines dialoguePlayer;
    public Combat combat;
    public Portal gardener;
    public string[] applePre;
    public string[] applePost;
    public string[] posPre;
    public string[] posPost;

    public string[] darkPre;
    public string[] darkPost;

    public string[] gardPre;
    public string[] gardenerKing;
    public GameObject apple;
    public Player player;
    public CharacterAnimation ponter;
    public Enemy magnus;
    public SpriteRenderer magnusThrone;
    public Magnus cameraShake;
    WaitTimer waitTimer = new WaitTimer();
    public BlackoutManager blackoutManager;
    public Color targetColor;
    public GameObject magnusFire;
    public Sprite gardenerAction;
    public SpriteRenderer gardenerSR;
    public GameObject gardenerFire;

    override public IEnumerator StartPath()
    {
        Vector2 ogPos = magnus.transform.position;
        yield return null;

        if (WorldState.Instance.appleTaken)
        {
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(applePre[..5]));
            apple.SetActive(true);
            yield return StartCoroutine(waitTimer.Wait(2f));
            apple.SetActive(false);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(applePre[5..]));
        }
        else if (WorldState.Instance.blossomDarkness)
        {
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(darkPre));
            magnusFire.SetActive(true);
            Color curColor = magnusThrone.color;
            Coroutine coroutine = StartCoroutine(cameraShake.CameraShake());
            for (float time = 0f; time < 1f; time+=Time.deltaTime)
            {
                magnusThrone.color = Color.Lerp(curColor, targetColor, time / 1f);
                yield return null;
            }
            yield return StartCoroutine(waitTimer.Wait(3f));
            magnusFire.SetActive(false);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(darkPost));
            magnusThrone.GetComponent<Portal>().visible = false;
            yield return StartCoroutine(waitTimer.Wait(2f));
            Destroy(magnusThrone.gameObject);
            StopCoroutine(coroutine);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Ponter: We did it! Magnus is finally gone! We beat a demon!", "!<NAME>!: I can't believe we've done it!", 
            "!<NAME>!: Okay, Ponter. Let's get back and rest up. We deserve it.", "Ponter: What about the other demons?", "!<NAME>!: That is a mission for another day. Especially the Lu thing. It's over.", 
            "!<NAME>!: We've won."}));
            yield return StartCoroutine(MoveCharacter());
        }
        else if (WorldState.Instance.playerEnslaved)
        {
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(posPre));
        }
        else if (WorldState.Instance.gardenerJoins)
        {
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"!<NAME>!: Gardener! Would be nice if you showed yourself right now!"}));
            gardener.gameObject.SetActive(true);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(gardPre));
            Sprite ogSprite = gardenerSR.sprite;
            gardenerSR.sprite = gardenerAction;
            Coroutine coroutine = StartCoroutine(cameraShake.CameraShake());
            magnusFire.SetActive(true);
            yield return StartCoroutine(waitTimer.Wait(3f));
            gardenerSR.sprite = ogSprite;
            magnusFire.SetActive(false);
            StopCoroutine(coroutine);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Magnus: Arghh!!! Did you think this would kill me?! You're going to die!", "Gardener: Hmm..."}));
            coroutine = StartCoroutine(cameraShake.CameraShake());
            gardener.visible = gardenerSR.GetComponent<Portal>().visible = false;
            gardenerFire.SetActive(true);
            yield return StartCoroutine(waitTimer.Wait(3f));
            gardenerFire.SetActive(false);
            StopCoroutine(coroutine);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Magnus: And now it's time for you both!", "!<NAME>!: Get ready, Ponter!"}));
        }
        if (!WorldState.Instance.blossomDarkness) {
            combat.enemies[0] = magnus;
            combat.disableEscape = true;
            StartCoroutine(combat.StartBattle());
            while(!player.isControllable) yield return null;
            player.isControllable = false;
            player.GetComponent<SpriteRenderer>().flipX = false;
            cameraShake.cameraController.followPlayer = false;
            magnus.transform.position = ogPos;
        }
        if (WorldState.Instance.appleTaken)
        {
            magnusThrone.color = targetColor;
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(applePost));
            magnusThrone.GetComponent<Portal>().visible = false;
            yield return StartCoroutine(waitTimer.Wait(2f));
            Destroy(magnusThrone.gameObject);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Ponter: We did it! Magnus is finally gone! We beat a demon!", "!<NAME>!: I can't believe we've done it!", 
            "!<NAME>!: Okay, Ponter. Let's get back and rest up. We deserve it.", "Ponter: What about the other demons?", "!<NAME>!: That is a mission for another day. It's over.", 
            "!<NAME>!: We've won."}));
            yield return StartCoroutine(MoveCharacter());
        }
        else if (WorldState.Instance.playerEnslaved)
        {
            magnusThrone.color = targetColor;
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(posPost));
            magnusThrone.GetComponent<Portal>().visible = false;
            yield return StartCoroutine(waitTimer.Wait(2f));
            Destroy(magnusThrone.gameObject);
            gardener.gameObject.SetActive(true);
            player.GetComponent<SpriteRenderer>().flipX = true;
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(gardenerKing));
            player.GetComponent<SpriteRenderer>().flipX = false;
            yield return StartCoroutine(MoveCharacter());
            yield return StartCoroutine(MoveCharacter(237));
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Gardener: A throne room... How I have missed a place like this.", "Gardener: Now there is nobody stopping me from my true goal.", 
            "Gardener: Let the operation Apocalypse commence."}));
        }
        else if (WorldState.Instance.gardenerJoins)
        {
            magnusThrone.color = targetColor;
            yield return StartCoroutine(waitTimer.Wait(2f));
            magnusThrone.GetComponent<Portal>().visible = false;
            yield return StartCoroutine(waitTimer.Wait(2f));
            Destroy(magnusThrone.gameObject);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Ponter: We did it! Magnus is finally gone! We beat a demon!", "!<NAME>!: I can't believe we've done it!", 
            "!<NAME>!: Gardener died, but maybe it's for the better. He was a demon after all.", "!<NAME>!: Okay, Ponter. Let's get back and rest up. We deserve it.", "Ponter: What about the other demons?", "!<NAME>!: That is a mission for another day. It's over.", 
            "!<NAME>!: We've won."}));
            yield return StartCoroutine(MoveCharacter());
            gardener.visible = gardenerSR.GetComponent<Portal>().visible = true;
            yield return StartCoroutine(waitTimer.Wait(2f));
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {"Gardener: Interesting. I couldn't stop Magnus, yet the humans succeeded.", "Gardener: I'll have to keep an eye on them. They might be useful in the long run.", "Gardener: My Apocalypse must happen."}));
        }
        if (blackoutManager.currentCoroutine != null) StopCoroutine(blackoutManager.currentCoroutine);
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));  
        SceneManager.LoadScene("EndingPart3");
    }

    IEnumerator MoveCharacter(byte character = 0)
    {
        float moveSpeed = 3f;
        if (character == 0) {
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
        else
        {
            Vector2 targetPos = new Vector2(0f, 2.87f);
            while (Vector2.Distance(gardener.transform.position, targetPos) > 0.05f)
            {              
                gardener.transform.position = Vector2.MoveTowards(gardener.transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

        }
    }
}
