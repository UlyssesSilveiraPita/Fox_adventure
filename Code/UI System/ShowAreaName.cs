using System.Collections;
using UnityEngine;

public class ShowAreaName : MonoBehaviour
{
    [SerializeField] private string areaName;
    [SerializeField] private bool isShowByTrigger;
    [SerializeField] private bool isOnlyShow;
    [SerializeField] private float delayShow;
    private bool isDelay;
    private bool isActived;

    void Start()
    {
        if(isShowByTrigger == false)
        {
            Invoke(nameof(ShowName), 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(isDelay == true) { return; }
            if(isOnlyShow == true && isActived == true) { return; }
            ShowName();
        }
    }

    private void ShowName()
    {
        StartCoroutine(nameof(ShowNameDaleyCorroutine));
        isActived = true;
        Core.Instance.UIManager.ShowAreaName(areaName);
    }
    IEnumerator ShowNameDaleyCorroutine()
    {
        isDelay = true;
        yield return new WaitForSeconds(delayShow);
        isDelay = false;
    }
}
