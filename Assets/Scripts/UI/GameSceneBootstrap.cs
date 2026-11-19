using UnityEngine;

public class GameSceneBootstrap : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.SetState(GameState.Playing);
        AudioManager.PlayMusic(Sound.Music);
        AudioManager.PlayAmbient(Sound.Ambience);
    }

    void OnDestroy()
    {
        if (!AudioManager.Exists) return;

        AudioManager.Instance.StopAmbient();
        AudioManager.Instance.SetWeather(null);
    }
}
