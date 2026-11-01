using UnityEngine;

public class GameSceneBootstrap : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.SetState(GameState.Playing);
        AudioManager.Instance.PlayMusicSfx("Music");
        AudioManager.Instance.PlayAmbientSfx("Ambience");
    }

    void OnDestroy()
    {
        if (!AudioManager.Exists) return;

        AudioManager.Instance.StopAmbient();
        AudioManager.Instance.SetWeather(null);
    }
}
