using UnityEngine;
public class TitleScene : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    private bool isPlayGame;

  
    // Update is called once per frame
   private void Update()
    {
        
        if (InputManager.Input.buttonStart.WasPressedThisFrame())
        {
            PlayGame();
        }

    }

    void PlayGame()
    {
        if (isPlayGame == false)
        {
            isPlayGame = true;
            Core.Instance.SceneController.LoadScene(sceneToLoad);

        }
       
    }
}
