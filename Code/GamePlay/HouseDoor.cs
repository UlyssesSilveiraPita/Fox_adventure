using UnityEngine;

public class HouseDoor : MonoBehaviour, IActivatable
{
    [SerializeField] private string sceneName;

    public void Activate()
    {
        Core.Instance.SceneController.LoadScene(sceneName);
    }

    public bool IsGetActivated()
    {
        return false;
    }
}
