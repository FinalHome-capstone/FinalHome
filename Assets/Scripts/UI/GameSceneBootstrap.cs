using UnityEngine;

public class GameSceneBootstrap : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.SetState(GameState.Playing);
    }
}
