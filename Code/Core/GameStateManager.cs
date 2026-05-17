using System;
using UnityEngine;

public class GameStateManager : MonoBehaviour, IGameStateManager
{
    public GameState currentState {get; private set;}

    public event Action<GameState> OnGameStateChanged;

    public void SetGameState(GameState newState)
    {
        if (currentState == newState) { return; }
        currentState = newState;
        OnGameStateChanged?.Invoke(newState); // se tiver inscritos invoca um novoState

        print("Novo State " + newState.ToString());
    }

}
