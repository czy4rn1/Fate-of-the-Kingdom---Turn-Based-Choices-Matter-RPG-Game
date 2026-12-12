using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour
{
    public string chest_id;
    private bool isOpen = false;
    private SpriteRenderer spriteRenderer;
    public Sprite openChestSprite;

    public string item;
    public int amount;
    public short money;
    public string equipment;
    public string type;
    public byte[] stats = new byte[4];
    InitInteraction initInteraction;
    public PlayDialogueLines dialoguePlayer;
    public string[] possibleItems = {"DEX Up", "STR Up", "INT Up", "PER Up"};

    void Start()
    {
        initInteraction = GetComponent<InitInteraction>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (WorldState.Instance.IsChestOpen(chest_id)) setOpenChest();
    }

    void Update()
    {
        if (!isOpen && initInteraction.Interaction())
        {
            StartCoroutine(OpenChest());
        }
    }
    IEnumerator OpenChest()
    {
        isOpen = true;
        spriteRenderer.sprite = openChestSprite;
        if (item != "NULL")
        {
            if (item == "Stat Up") {
                yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {$"Found x{amount} of {item}!"}));
                string choices = "Which stat do you wish to upgrade?\n1. Dexterity\n2. Strength\n3. Intelligence\n4. Persuasion";
                dialoguePlayer.PlayCommand(choices, 4, OnChosenCommand);
            }
            else if (item == "Money")
            {
                PlayerData.Instance.money += money;
                WorldState.Instance.MarkChestOpen(chest_id);
                yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {$"Found {money} of Money!"}, initInteraction.CloseInteraction));
                
            }
            else
            {
                PlayerData.Instance.AddItem(item, amount);
                WorldState.Instance.MarkChestOpen(chest_id);
                yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {$"Found x{amount} of {item}!"}, initInteraction.CloseInteraction));                
            }
        }
        else
        {
            PlayerData.Instance.AddEquipment(equipment, type, stats);
            WorldState.Instance.MarkChestOpen(chest_id);
            yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {$"Found {type}: {equipment}!"}, initInteraction.CloseInteraction));           
        }
        initInteraction.EnableInteraction(false);
    }

    void OnChosenCommand(int command)
    {
        item = possibleItems[command];
        PlayerData.Instance.AddItem(item, amount);
        WorldState.Instance.MarkChestOpen(chest_id);
        initInteraction.EnableInteraction(false);
        StartCoroutine(informPlayer());
    }

    IEnumerator informPlayer()
    {
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(new string[] {$"Obtained x{amount} of {item}!"}, initInteraction.CloseInteraction));
    }

    private void setOpenChest()
    {
        isOpen = true;
        initInteraction.EnableInteraction(false);
        spriteRenderer.sprite = openChestSprite;
    }
}
