using UnityEngine;

public class ForestState : MonoBehaviour
{
    public BlackoutManager blackoutManager;
    public Player player;
    public CameraController cameraController;
    void Start()
    {
        if (WorldState.Instance.currentLevel == "CastleForest") {
            player.transform.position = new Vector2(-12.2464f, 3.365173f);
            cameraController.transform.position = new Vector3(-4.480146f, 3.365172f, -10f);
        }
        else if (WorldState.Instance.currentLevel == "Volsen" || WorldState.Instance.currentLevel == "MayhemIsland" || WorldState.Instance.currentLevel == "Deserter" ){
            player.transform.position = new Vector2(34.59998f, 2.15f);
            cameraController.transform.position = new Vector3(27.44072f, 2.15f, -10f);
        }
        WorldState.Instance.currentLevel = "Forest";        
        blackoutManager.currentCoroutine = StartCoroutine(blackoutManager.Fade(true));
    }
}
