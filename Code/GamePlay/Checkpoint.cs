using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject checkPointBar;

    private void Start()
    {
        Core.Instance.GameManager.OnCheckPointChanged += onCheckPointChanded;
    }
    private void OnDisable()
    {
        Core.Instance.GameManager.OnCheckPointChanged -= onCheckPointChanded;

    }
    
    private void onCheckPointChanded(GameObject checkpoint)
    {
        if(checkpoint == this.gameObject)
        {
            checkPointBar.SetActive(false);    
        }
        else
        {
            checkPointBar.SetActive(true); 
        }
    }
}
