using UnityEngine;

public class EndingState : MonoBehaviour
{
    public BlackoutManager bm;
    void Start()
    {
        bm.currentCoroutine = StartCoroutine(bm.Fade(true));
    }

}
