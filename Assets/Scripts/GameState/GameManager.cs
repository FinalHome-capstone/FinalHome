using System;
using UnityEngine;

public enum GameState
{
    Menu,
    Playing,
    Paused,
    Death,
    Win
}

public class GameManager : MonoBehaviour
{
    static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject(nameof(GameManager));
                _instance = go.AddComponent<GameManager>();
                DontDestroyOnLoad(go);
            }

            return _instance;
        }
    }

    public GameState CurrentState { get; private set; } = GameState.Menu;

    public event Action<GameState> OnStateChanged;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetState(GameState newState)
    {
        if (newState == CurrentState) return;

        CurrentState = newState;
        bool freeze = newState == GameState.Paused
            || newState == GameState.Death
            || newState == GameState.Win;
        Time.timeScale = freeze ? 0f : 1f;
        OnStateChanged?.Invoke(newState);
    }
}
