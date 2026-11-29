using UnityEngine;

public class CastleForestState : MonoBehaviour
{
    public BlackoutManager blackoutManager;
    public Player player;
    public CameraController cameraController;
    public GameObject guard;
    void Start()
    {
        if (WorldState.Instance.ponter_state != (byte)WorldState.Ponter.Castle || WorldState.Instance.VolsenFell) Destroy(guard.gameObject);
        if (WorldState.Instance.currentLevel == "Forest") {
            player.transform.position = new Vector2(16.87698f, -13.37693f);
            cameraController.transform.position = new Vector3(9.049997f, -11.99f, -10f);
        }
        else {
            player.transform.position = new Vector2(-6.3f, -0.1f);
            cameraController.transform.position = new Vector3(-6.299999f, -3.5f, -10f);
        }
        CheckIfEndgame();
        WorldState.Instance.currentLevel = "CastleForest";        
        blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(true));
    }

    void CheckIfEndgame()
    {
        if (WorldState.Instance.raggenfall_state >= (byte)WorldState.Raggenfall.ChoiceMade && WorldState.Instance.raggenfall_state < (byte)WorldState.Raggenfall.InfoFromKid) WorldState.Instance.endingReached = true;
        if (WorldState.Instance.ahorgis_state >= (byte)WorldState.Ahorgis.ChoiceMade) WorldState.Instance.endingReached = true;
        if (WorldState.Instance.hellsGarden_state == (byte)WorldState.HellsGarden.Excalibur) WorldState.Instance.endingReached = true;
        if (WorldState.Instance.deserter_state >= (byte)WorldState.Deserter.ChoiceMade) WorldState.Instance.endingReached = true;
        if (WorldState.Instance.appleTaken || WorldState.Instance.gardenerJoins || WorldState.Instance.playerEnslaved || WorldState.Instance.blossomDarkness) WorldState.Instance.endingReached = true;
    }
}
