using UnityEngine;
using System;
using System.Collections;
public class PreTitleManager : MonoBehaviour
{

    [SerializeField] private string sceneToLoad;
    [SerializeField] private PretitleSlide[] Slides;
    private int slideID;

    private void Start()
    {
        StartCoroutine(nameof(PreTitleCorroutine));
    }

    IEnumerator PreTitleCorroutine()
    {
       
        yield return new WaitForSeconds(1);
        
        for(int i = 0; i < Slides.Length; i++)
        {
            DisableSlides();

            Slides[i].slide.SetActive(true);
            Core.Instance.fadeSysteme.fade();// clarear a tela
            yield return new WaitUntil(() => Core.Instance.fadeSysteme.getFadeComplete() == true);

            yield return new WaitForSeconds(Slides[slideID].duration);

            if(i <  Slides.Length - 1)
            {
                Core.Instance.fadeSysteme.fade(); // Escurecer a tela
                yield return new WaitUntil(() => Core.Instance.fadeSysteme.getFadeComplete() == true);

            }

        }

        Core.Instance.SceneController.LoadScene(sceneToLoad);

        yield return null;
    }

    void DisableSlides()
    {
        foreach (var s in Slides)
        {
            s.slide.SetActive(false);
        }

    }

}

[Serializable]
public struct PretitleSlide
{
    public GameObject slide;
    public float duration;
}

 