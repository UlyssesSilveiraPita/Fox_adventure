using UnityEngine;

public interface IUIManager
{
    void updateLives(int value);
    void updateHP(int value);  
    void updateGems(int value); 
    void updateScore(int value);
    void ShowAreaName(string name);
    void ShowActionButton( bool showButton);
}
