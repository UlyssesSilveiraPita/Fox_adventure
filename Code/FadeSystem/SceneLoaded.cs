using UnityEngine;

public class SceneLoaded : MonoBehaviour
{
    [SerializeField] private bool isUpdateUI;

    void Start()
    {
        Invoke(nameof(startFade), 0.1f);
    }

    void startFade()
    {
        Core.Instance.SceneController.SceneLoaded();

        if (isUpdateUI == true) // validacao para garantir que vai atualizar a UI ao Startar o fade
        {
            Core.Instance.GameManager.upDateUI();
        }
        Core.Instance.fadeSysteme.fade();
    }

}
