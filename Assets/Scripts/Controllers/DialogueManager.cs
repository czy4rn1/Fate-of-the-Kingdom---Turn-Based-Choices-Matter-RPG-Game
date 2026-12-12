using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

public class DialogueManager : MonoBehaviour, INotificationReceiver
{
    public RectTransform dialoguePanel;
    public RectTransform backgroundPanel;
    public TMP_Text dialogueText;
    private float currentPanelScale = 0f;
    public float scaleFactor;
    WaitTimer waitTimer = new WaitTimer();
    
    private bool fastForward = false;
    public bool isWaitingForPlayer = false;

    public PlayableDirector timelineDirector;

    public GameObject cursor;
    private byte cursorPos = 0;
    private const float cursorYStart = -22f;
    private const float cursorYJump = 4.8f;

    private string currentTalker = "";
    
    private byte numOfCommands = 0;
    private bool commandsOpen = false;
    private KeyCode[] upKeys = {KeyCode.W, KeyCode.UpArrow};
    private KeyCode[] downKeys = {KeyCode.S, KeyCode.DownArrow};
    
    private Action<int> currentCommandCallback;
    
    public bool dialogueActive = false;
    
    private bool hideIfLast = false;

    public bool cutsceneEnded = false;
    public bool lineConfirmed = false;

    float lastPress = -10f;
    
    void Start()
    {
        StopAllCoroutines();
        StartCoroutine(HideShowPanel("hide"));
        cursor.SetActive(false);
    }
    
    public void OnNotify(Playable origin, INotification notification, object context)
    {
        if (notification is DialogueMarker marker)
        {
            string text = marker.text;
            hideIfLast = marker.isItLast;
            if (text.Contains("!<STOP_CUTSCENE>!"))
            {
                timelineDirector.Stop();
                timelineDirector.gameObject.SetActive(false);
                timelineDirector = null;
                cutsceneEnded = true;
            }
            else {
                ShowDialogue(text, true, 0, hideIfLast, null);
            }
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && dialogueActive) {
            float curPress = Time.unscaledTime;
            bool deliberate = curPress - lastPress >= 0.3f;
            lastPress = curPress;
            if (!deliberate && commandsOpen) return;
            if (!isWaitingForPlayer && !fastForward) fastForward = true;
            else if(isWaitingForPlayer)
            {
                dialogueText.text = "";
                isWaitingForPlayer = false;
                fastForward = false;
                lineConfirmed = true;
                bool hideNow = hideIfLast;
                hideIfLast = false;
                if(hideNow)
                {
                    StopAllCoroutines();
                    StartCoroutine(HideShowPanel("hide"));
                }
                if (currentCommandCallback != null)
                {
                    if(cursor!=null) cursor.SetActive(false);
                    Action<int> callbackToExecute = currentCommandCallback;
                    currentCommandCallback = null;
                    callbackToExecute.Invoke(cursorPos);                    
                }
                else if (commandsOpen)
                {
                    commandsOpen = false;
                    if(cursor!=null) cursor.SetActive(false);
                }
                else
                {
                    if(timelineDirector != null)
                    {
                        if (timelineDirector.playableGraph.IsValid()) timelineDirector.playableGraph.GetRootPlayable(0).Play();
                    }
                }
            }
        }
        if (commandsOpen && isWaitingForPlayer)
        {
            if (cursor != null && cursor.activeInHierarchy && upKeys.Any(key => Input.GetKeyDown(key))) UpdateCursor(true);
            else if (cursor != null && cursor.activeInHierarchy && downKeys.Any(key => Input.GetKeyDown(key))) UpdateCursor(false);
        }
    }
    
    public void ShowDialogue(string text, bool isItDialogue, byte numOfCommands, bool isItLast, Action<int> onCommandSelected = null)
    {
        lineConfirmed = false;
        isWaitingForPlayer = false;
        fastForward = false;
        if (timelineDirector != null) {
            if(timelineDirector.playableGraph.IsValid()) timelineDirector.playableGraph.GetRootPlayable(0).Pause();
        }
        if (text.Contains("!<NAME>!"))
            {
                text = text.Replace("!<NAME>!", PlayerData.Instance.playerName);
            } 
        this.numOfCommands = numOfCommands;  
        hideIfLast = isItLast;
        currentCommandCallback = onCommandSelected; 
        if(!isItDialogue) fastForward = true;

        if (isItDialogue) {
            dialoguePanel.sizeDelta = new Vector2(dialoguePanel.sizeDelta.x, 30f);
            backgroundPanel.sizeDelta = new Vector2(dialoguePanel.sizeDelta.x, 30f);
            backgroundPanel.transform.localPosition = new Vector3(0f, 15f);
        }
        else {
            byte x = numOfCommands;
            float panelsHeight = 20f;
            float inc = 3f;
            if (x > 1) {
                for(int i=0; i<x; i++)
                {
                    panelsHeight += inc;
                    inc += 1f;
                }
                panelsHeight -= numOfCommands - 1f;
            }
            dialogueText.rectTransform.sizeDelta = new Vector2(dialogueText.rectTransform.sizeDelta.x, panelsHeight);
            
            dialoguePanel.sizeDelta = new Vector2(dialoguePanel.sizeDelta.x, panelsHeight);
            backgroundPanel.sizeDelta = new Vector2(dialoguePanel.sizeDelta.x, panelsHeight);
            backgroundPanel.transform.localPosition = new Vector3(0f, panelsHeight/2);
        }
        
        StopAllCoroutines();
        StartCoroutine(HideShowPanel("show"));               
        StartCoroutine(TypeText(text));
        commandsOpen = !isItDialogue;
        
        cursorPos = 0;
        if(!isItDialogue && cursor != null) cursor.SetActive(true);
        cursor.transform.localPosition = new Vector3(cursor.transform.localPosition.x, cursorYStart - cursorPos * cursorYJump);
        if (isItDialogue && cursor != null) cursor.SetActive(false);
    }

    private IEnumerator TypeText(string text)
    {
        int charsPerSecond;
        int shown;
        int index = text.IndexOf(':');
        if (index != -1) {
            string talker = text[..index];
            if (talker != currentTalker) shown = 0;
            else {
                shown = talker.Length;
            }
            currentTalker = talker;
        }
        else shown = 0;
        float budget = shown;
        dialogueText.text = text;
        dialogueText.ForceMeshUpdate();
        int total = text.Length;
        while (shown < total)
        {
            if (!fastForward) {
            charsPerSecond = 33; 
            }
            else {
                charsPerSecond = 500; 
            }
            budget += Time.unscaledDeltaTime*charsPerSecond;
            shown = Mathf.Min(total, (int)budget);
            dialogueText.maxVisibleCharacters = shown;
            yield return null;
        }
        fastForward = false;
        isWaitingForPlayer = true;
    }
    
    public IEnumerator HideShowPanel(string command)
    {
        if (dialoguePanel.TryGetComponent<CanvasGroup>(out CanvasGroup group))
        {
            if (command == "show") {
                group.alpha = 1;
                while(currentPanelScale < 1f)
                {
                    currentPanelScale += scaleFactor * Time.deltaTime;
                    if (currentPanelScale > 1f) currentPanelScale = 1f;
                    dialoguePanel.localScale = new Vector3(currentPanelScale, currentPanelScale, 1f);
                    yield return null;
                }
                dialogueActive = true;
            }
            else if (command == "hide") {
                while (currentPanelScale > 0f)
                {
                    currentPanelScale -= scaleFactor * Time.deltaTime;
                    if (currentPanelScale < 0f) currentPanelScale = 0f;
                    dialoguePanel.localScale = new Vector3(currentPanelScale, currentPanelScale, 1f);
                    yield return null;
                }
                group.alpha = 0;
                dialogueActive = false;
            }
        }   
    }
    public void setFastForward(bool x)
    {
        fastForward = x;
    }
    
    void UpdateCursor(bool moveUp)
    {
        if (moveUp)
        {
            if (cursorPos > 0) cursorPos--;
        }
        else if (!moveUp)
        {

            if (cursorPos < numOfCommands - 1) cursorPos++;

        }
        cursor.transform.localPosition = new Vector3(cursor.transform.localPosition.x, cursorYStart - cursorPos * cursorYJump);
    }
        
}
