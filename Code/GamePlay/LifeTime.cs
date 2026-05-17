using UnityEngine;
using System.Collections;
public class LifeTime : MonoBehaviour
{
    [SerializeField] private float lifetime;

    private void OnEnable()
    {
        StartCoroutine(nameof(LifeTimeCorroutine));
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    IEnumerator LifeTimeCorroutine()
    {
        yield return new WaitForSeconds(lifetime);
        this.gameObject.SetActive(false);
    }
}
