using System;

public enum GameState
{ 
    GAMEPLAY,CUTSCENE,FADE,PAUSE
}

public interface IGameStateManager
{
    GameState currentState { get; }    
    void SetGameState(GameState newState);

    event Action<GameState> OnGameStateChanged;

}
