using System;

public class Item
{
    public string itemName = "";
    public int count = 1;

    public Item(string name, int amount = 1)
    {
        itemName = name;
        count = amount;
    }

    public string Use()
    {
        string desc = "";
        if (count > 0)
        {
            if (itemName == "Stat Boost")
            {
                PlayerData.Instance.dexterity += 5;
                PlayerData.Instance.strength += 5;
                PlayerData.Instance.intelligence += 5;
                PlayerData.Instance.persuasion += 5;
                desc = "Added 5 points to each stat!";
            }
            else if (itemName == "DEX Up")
            {
                PlayerData.Instance.dexterity += 5;
                desc = "Added 5 points to Dexterity!";
            }
            else if (itemName == "STR Up")
            {
                PlayerData.Instance.strength += 5;
                desc = "Added 5 points to Strength!";
            }
            else if (itemName == "INT Up")
            {
                PlayerData.Instance.intelligence += 5;
                desc = "Added 5 points to Intelligence!";
            }
            else if (itemName == "PER Up")
            {
                PlayerData.Instance.persuasion += 5;
                desc = "Added 5 points to Persuasion!";
            }
        }
        PlayerData.Instance.RemoveItem(itemName, 1);
        return desc;
    }
    
}
