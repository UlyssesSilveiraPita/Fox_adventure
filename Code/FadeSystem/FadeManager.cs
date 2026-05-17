using UnityEngine;

public class FadeManager : MonoBehaviour, IFadeSystem
{
    [SerializeField] private GameObject fadePanel; //armazena o painel de fade
    [SerializeField] private Animator animator;
    private bool isFadeComplete = true;

    private void Awake()
    {
        fadePanel.SetActive(true); // liga o painel de fade antes do start
    }

    void Start()
    {
        Core.Instance.FadeRegister(this); // inicializando o metodo FadeRegister do Core ao startar
    }
    public void fade()
    {
        if(isFadeComplete ==  false) { return; }

        isFadeComplete = false;
        animator.SetTrigger("fade");
    }

    public bool getFadeComplete()
    {
        return isFadeComplete;
    }
    public void fadeComplete()
    {
        isFadeComplete = true;
    }

    
}
