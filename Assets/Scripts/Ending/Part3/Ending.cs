using System.Collections;
using UnityEngine;

public class Ending : MonoBehaviour
{
    public Portal[] characters = new Portal[14];
    public Portal kidgolem, magnus;
    public BlackoutManager blackoutManager;
    WaitTimer waitTimer = new WaitTimer();
    public PlayDialogueLines dialoguePlayer;
    public GameObject[] theEnd = new GameObject[3];

    void Start()
    {
        StartCoroutine(PlayEnding());
    }

    IEnumerator PlayEnding()
    {
        blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(true));
        string[] currentLine = {""};
        yield return StartCoroutine(waitTimer.Wait(2f));

        if (WorldState.Instance.dungeon_state <= (byte)WorldState.Dungeon.IntroNotPlayed) currentLine[0] = "!<NAME>! never met Kilmor.";
        else if (WorldState.Instance.dungeon_state > (byte)WorldState.Dungeon.QuestStarted && WorldState.Instance.dungeon_state < (byte)WorldState.Dungeon.QuestEnded) currentLine[0] = "!<NAME>! never managed to save Kilmor's children.";
        else if (WorldState.Instance.dungeon_state == (byte)WorldState.Dungeon.Attacked) currentLine[0] = "Kilmor died by the hands of !<NAME>! in the Magnus' castle.";
        else if (WorldState.Instance.dungeon_state == (byte)WorldState.Dungeon.Ignored) currentLine[0] = "!<NAME>! never helped Kilmor. Kilmor left the dungeon I died alone on an island far away...";
        else if (WorldState.Instance.dungeon_state == (byte)WorldState.Dungeon.Saved) currentLine[0] = "Kilmor helped !<NAME>! during his invasion of the Magnus' castle, and lived a long, happy life with his children.";
        else if (WorldState.Instance.dungeon_state == (byte)WorldState.Dungeon.Dead) currentLine[0] = "Kilmor was killed during !<NAME>!'s failed attempt at saving Kilmor's children.";
     
        characters[0].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[0].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[0].gameObject);

        if (WorldState.Instance.fisher_state <= (byte)WorldState.Fisher.introNotPlayed) currentLine[0] = "!<NAME>! never met the Fisher.";
        else if (WorldState.Instance.fisher_state == (byte)WorldState.Fisher.questEnded) currentLine[0] = "Fisher helped !<NAME>! get to Volsen, and served him as a helmsman when needed. Fisher never reconciled with his son.";
        else if (WorldState.Instance.fisher_state == (byte)WorldState.Fisher.willHelp) {
            if (WorldState.Instance.fisherSonSaved) currentLine[0] = "Fisher reconciled with his son, and together they moved to another town.";
            else currentLine[0] = "Fisher helped !<NAME>! in his mission, but never got to reconcile with his son.";
        }
        else if (WorldState.Instance.fisher_state == (byte)WorldState.Fisher.killed) currentLine[0] = "!<NAME>! killed Fisher and stole his boat to get to Volsen.";


        characters[1].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[1].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[1].gameObject);

        if (WorldState.Instance.fisher_state == (byte)WorldState.Fisher.willHelp)
        {
            if (WorldState.Instance.fisherSonSaved) currentLine[0] = "!<NAME>! convinced Fisher's son to leave Magnus' army and reconcile with his father.";
            else currentLine[0] = "!<NAME>! slew the Fisher's son, during his invasion of the Magnus' castle.";
        }
        else currentLine[0] = "!<NAME>! never knew that one of the guards he slew during his raid on Magnus' castle was Fisher's son.";

        characters[2].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[2].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[2].gameObject);

        if (WorldState.Instance.forest_state == (byte)WorldState.Forest.NotStarted || WorldState.Instance.forest_state == (byte)WorldState.Forest.LostGem) {
            if (!WorldState.Instance.venardRemorse) currentLine[0] = "!<NAME>! slew the golem family during his raid on Magnus' castle.";
            else currentLine[0] = "Venard defeated the golem family, during !<NAME>!'s raid on Magnus' castle.";
        }
        else if (WorldState.Instance.forest_state == (byte)WorldState.Forest.PickedGem) currentLine[0] = "Embarassed by losing the very important gem, the golem family decided to run away to a different country.";

        characters[3].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[3].visible = false;
        kidgolem.visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[3].gameObject);
        Destroy(kidgolem.gameObject);

        if(!WorldState.Instance.venardRemorse) currentLine[0] = "!<NAME>! slew Venard during his raid on Magnus' castle.";
        else
        {
            if (WorldState.Instance.forest_state == (byte)WorldState.Forest.NotStarted || WorldState.Instance.forest_state == (byte)WorldState.Forest.LostGem) currentLine[0] = "Venard defeated the golem family, during !<NAME>!'s raid on Magnus' castle.";
            else currentLine[0] = "Venard sacrificed himself to weaken Magnus before his final battle with !<NAME>!.";
        }

        characters[4].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[4].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[4].gameObject);

        if (WorldState.Instance.deserter_state <= (byte)WorldState.Deserter.NotStarted) currentLine[0] = "!<NAME>! never met the deserter of Magnus' army.";
        else if (WorldState.Instance.deserter_state == (byte)WorldState.Deserter.KilledDeserter) currentLine[0] = "!<NAME>! killed the deserter shortly after meeting him.";
        else if (WorldState.Instance.deserter_state == (byte)WorldState.Deserter.JoinedDeserter) currentLine[0] = "Viktor helped !<NAME>! in defeating Magnus, and continued traveling around the world.";

        characters[5].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[5].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[5].gameObject);

        if (WorldState.Instance.raggenfall_state < (byte)WorldState.Raggenfall.EnteredMountain) currentLine[0] = "!<NAME>! never met Garen. Garen continued his treasure hunting journey.";
        else
        {
            if (WorldState.Instance.tookKid) currentLine[0] = "Garen took the girl found in the Hell's Garden under his wings and took care of her in Volsen.";
            else if (WorldState.Instance.sparedGaren) currentLine[0] = "!<NAME>! defeated Garen in battle but spared him. Garen scared for his life moved to another country and stopped his treasure hunting journey.";
            else if (WorldState.Instance.killedGaren) currentLine[0] = "!<NAME>! defeated Garen in battle and killed him after.";
            else if (!WorldState.Instance.sparedGaren && !WorldState.Instance.killedGaren) currentLine[0] = "Garen helped !<NAME>! with his mission, and then continued his treasure hunting journey.";
            else currentLine[0] = "Garen scared for his life moved to another country and stopped his treasure hunting journey.";
        }

        characters[6].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[6].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[6].gameObject);

        if (!WorldState.Instance.destroyedWall) currentLine[0] = "!<NAME>! never found the little girl.";
        else
        {
            if (WorldState.Instance.tookKid) currentLine[0] = "Garen took the girl under his wings and took care of her in Volsen. But who is she really?";
            else currentLine[0] = "!<NAME>! forbid Garen from taking her. She died after !<NAME>! obtained the Excalibur.";
        }

        characters[7].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[7].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[7].gameObject);

        if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.NotStarted) currentLine[0] = "!<NAME>! never met the demon from Raggenfall.";
        else
        {
            if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.Moon) currentLine[0] = "The demon handed !<NAME>! the seal and continued observing the Moon.";
            else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.DemonMoon) currentLine[0] = "The demon died after !<NAME>! activated the seal inside him, taking Magnus with him to the afterlife.";
            else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.PosessedMoon) currentLine[0] = "The demon posessed !<NAME>! and forced him to activate the seal to destroy Magnus. The demon took over Magnus and began his reign of terror.";
            else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.JewelBlade) currentLine[0] = "The demon helped !<NAME>! reach the Hell's Garden, and continued observing the Moon.";

        }

        characters[8].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[8].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[8].gameObject);

        if (WorldState.Instance.ponter_state != (byte)WorldState.Ponter.BlossomGarden) currentLine[0] = "!<NAME>! never met the Gardener.";
        else
        {
            if (WorldState.Instance.playerEnslaved) currentLine[0] = "Gardener revealed himself to be Lucifer, and commenced his Apocalypse operation.";
            else if (WorldState.Instance.blossomDarkness) currentLine[0] = "Gardener handed the Power of Darkness to !<NAME>! and continued observing the hero.";
            else if (WorldState.Instance.appleTaken) currentLine[0] = "Gardener let !<NAME>! take the Forbidden Fruit and continued observing the hero.";
            else if (WorldState.Instance.gardenerJoins) currentLine[0] = "Gardener faked his death during !<NAME>!'s raid on Magnus' castle and kept his eye on the hero.";
        }

        characters[9].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[9].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[9].gameObject);

        if (WorldState.Instance.ahorgis_state <= (byte)WorldState.Ahorgis.NotStarted) currentLine[0] = "!<NAME>! never met the King of Ahorgis.";
        else
        {
            if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Trident) currentLine[0] = "The King of Ahorgis gave his Trident to !<NAME>! and awaited his return.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Flood ||
                WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.PonterDead ||
                WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.PlayerDead) currentLine[0] = "The King of Ahorgis took Volsen and began rebuilding his Empire.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Posessed) currentLine[0] = "The King of Ahorgis took !<NAME>! as his vessel and used him to rebuild his underwater Empire.";
        }

        characters[10].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[10].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[10].gameObject);

        if (WorldState.Instance.deserter_state != (byte)WorldState.Deserter.Failed) currentLine[0] = "Magnus was slain during !<NAME>! raid on his castle. The country was finally free from his reign of terror.";
        else currentLine[0] = "Magnus defeated !<NAME>! and Ponter. His reign of terror continued until he burned the planet and transcended to another dimension.";

        characters[11].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[11].visible = false;
        magnus.visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[11].gameObject);
        Destroy(magnus.gameObject);

        if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.Raggenfall)
        {
            if (WorldState.Instance.raggenfall_state != (byte)WorldState.Raggenfall.JewelBlade)
            {
                if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.Moon) currentLine[0] = "Ponter witnessed his best friend sacrifice himself for the planet's safety. Ponter became the king of the Kingdom.";
                else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.DemonMoon) currentLine[0] = "Ponter and !<NAME>! used the demon from Raggenfall to destroy Magnus. Ponter became the king of the Kingdom.";
                else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.PosessedMoon) currentLine[0] = "Ponter was captured and imprisoned by the demon from Raggenfall and suffered eternal tortures.";
            }
            else
            {
                currentLine[0] = "Ponter witnessed !<NAME>! use the Excalibur to defeat Magnus. Ponter became the new king of the Kingdom.";
            }
        }
        else if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.Castle)
        {
            if (WorldState.Instance.deserter_state != (byte)WorldState.Deserter.Failed)
            {
                if (WorldState.Instance.deserter_state == (byte)WorldState.Deserter.KilledDeserter) currentLine[0] = "Ponter and !<NAME>! managed to perform an exorcism on Magnus to defeat him. Ponter became the new king of the Kingdom and began rebuilding Volsen.";
                else if (WorldState.Instance.deserter_state == (byte)WorldState.Deserter.JoinedDeserter) currentLine[0] = "Ponter and !<NAME>! with the help of Viktor managed to defeat Magnus once and for all. Ponter became the new king of the Kingdom and began rebuilding Volsen.";
            }
            else currentLine[0] = "Ponter and !<NAME>! were defeated by Magnus. His reign of terror continued until he burned the planet and transcended to another dimension.";
        }
        else if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.MayhemIsland)
        {
            if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Trident) currentLine[0] = "Ponter and !<NAME>! used the power of the Trident to vanquish Magnus. Ponter became the new king of the Kingdom.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.PonterDead) currentLine[0] = "Ponter was slain by his best friend - !<NAME>! after the raid on Magnus' castle.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.PlayerDead) currentLine[0] = "Ponter killed !<NAME>! for his crime of sacrificing their hometown - Volsen. Ponter became the new king of the Kingdom and began rebuilding Volsen.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Posessed) currentLine[0] = "Ponter was imprisoned by the king of Ahorgis for the rest of his life.";
        }
        else if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.BlossomGarden)
        {
            if (WorldState.Instance.playerEnslaved) currentLine[0] = "Ponter was murdered in cold blood by the Gardener, later revealed to be Lucifer.";
            else if (WorldState.Instance.blossomDarkness) currentLine[0] = "Ponter and !<NAME>! used the Power of Darkness to defeat Magnus. Ponter became the new king of the Kingdom.";
            else if (WorldState.Instance.appleTaken) currentLine[0] = "Ponter and !<NAME>! used the Forbidden Fruit to defeat Magnus. Ponter became the new king of the Kingdom.";
            else if (WorldState.Instance.gardenerJoins) currentLine[0] = "Ponter and !<NAME>! defeated Magnus. Ponter ruled the country as the new king, until the Gardener appeared...";
        }

        characters[12].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[12].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[12].gameObject);

        if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.Raggenfall)
        {
            if (WorldState.Instance.raggenfall_state != (byte)WorldState.Raggenfall.JewelBlade)
            {
                if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.Moon) currentLine[0] = "!<NAME>! sacrificed his life to save his planet.";
                else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.DemonMoon) currentLine[0] = "!<NAME>! used his immense power to force the Raggenfall demon to activate the seal inside him and destroy Magnus.";
                else if (WorldState.Instance.raggenfall_state == (byte)WorldState.Raggenfall.PosessedMoon) currentLine[0] = "!<NAME>! was posessed by the demon from Raggenfall and activated the seal to defeat Magnus, taking his own life with it.";
            }
            else
            {
                currentLine[0] = "!<NAME>! used the Excalibur to destroy Magnus. !<NAME>! became Ponter's right hand.";
            }
        }
        else if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.Castle)
        {
            if (WorldState.Instance.deserter_state != (byte)WorldState.Deserter.Failed)
            {
                if (WorldState.Instance.deserter_state == (byte)WorldState.Deserter.KilledDeserter) currentLine[0] = "!<NAME>! managed to perform an exorcism on Magnus to defeat him. After the raid on Magnus' castle he decided to leave the country.";
                else if (WorldState.Instance.deserter_state == (byte)WorldState.Deserter.JoinedDeserter) currentLine[0] = "!<NAME>! and Ponter with the help of Viktor managed to defeat Magnus once and for all. !<NAME>! became Ponter's right hand.";
            }
            else currentLine[0] = "!<NAME>! and Ponter were defeated by Magnus. His reign of terror continued until he burned the planet and transcended to another dimension.";
        }
        else if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.MayhemIsland)
        {
            if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Trident) currentLine[0] = "!<NAME>! and Ponter used the power of the Trident to vanquish Magnus. !<NAME>! became Ponter's right hand.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.PonterDead) currentLine[0] = "!<NAME>! killed his best friend - Ponter, after he threatened to kill him for his crime. After the raid on Magnus' castle he decided to leave the country.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.PlayerDead) currentLine[0] = "!<NAME>! accepted his fate and let Ponter punish him for his crime of sacrificing Volsen. His soul entered Purgatory and never left.";
            else if (WorldState.Instance.ahorgis_state == (byte)WorldState.Ahorgis.Posessed) currentLine[0] = "!<NAME>! destroyed Magnus and began rebuilding the Ahorgis King's Empire.";
        }
        else if (WorldState.Instance.ponter_state == (byte)WorldState.Ponter.BlossomGarden)
        {
            if (WorldState.Instance.playerEnslaved) currentLine[0] = "!<NAME>! became Lucifer's right hand and began building an army to lead during the Apocalypse.";
            else if (WorldState.Instance.blossomDarkness) currentLine[0] = "!<NAME>! and Ponter used the Power of Darkness to defeat Magnus. !<NAME>! became Ponter's right hand.";
            else if (WorldState.Instance.appleTaken) currentLine[0] = "!<NAME>! and Ponter used the Forbidden Fruit to defeat Magnus. !<NAME>! became Ponter's right hand.";
            else if (WorldState.Instance.gardenerJoins) currentLine[0] = "!<NAME>! and Ponter defeated Magnus. !<NAME>! served as the right hand of Ponter, until the Gardener appeared...";
        }

        characters[13].gameObject.SetActive(true);
        yield return StartCoroutine(dialoguePlayer.PlayDialogue(currentLine));
        characters[13].visible = false;
        yield return StartCoroutine(waitTimer.Wait(2f));
        Destroy(characters[13].gameObject);

        theEnd[0].SetActive(true);
        yield return StartCoroutine(waitTimer.Wait(3f));
        theEnd[1].SetActive(true);
        yield return StartCoroutine(waitTimer.Wait(3f));
        theEnd[2].SetActive(true);
        yield return StartCoroutine(waitTimer.Wait(10f));
        yield return blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(false));
        Application.Quit();
    }
}
