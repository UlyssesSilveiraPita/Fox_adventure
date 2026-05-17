using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class SceneController : MonoBehaviour, ISceneController
{
    [SerializeField] private string sceneToLoad;
    private bool isLoading;

    public void LoadScene(string sceneName)
    {
        if(isLoading == true) { return; }   
        isLoading = true;
        sceneToLoad = sceneName;
        StartCoroutine(nameof(LoadSceneCorroutine));  
    }

    public void SceneLoaded()
    {
        isLoading = false;
    }

   IEnumerator LoadSceneCorroutine()
    {
        Core.Instance.fadeSysteme.fade();
        yield return new WaitUntil(() => Core.Instance.fadeSysteme.getFadeComplete());
        SceneManager.LoadScene(sceneToLoad);
    }

}
