using UnityEngine;
using System.Collections;

public class BlockWall : MonoBehaviour, IActivatable
{
    [SerializeField] private Transform targetWall;
    [SerializeField] private Transform locked;
    [SerializeField] private Transform opened;
    [SerializeField] private float openSpeed;

    [SerializeField] private GameObject cutSceneCam;

    private bool isActived;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetWall.position = locked.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(isActived == true) // movendo a parede de pedra
        {
            targetWall.position = Vector3.MoveTowards(targetWall.position, opened.position, openSpeed * Time.deltaTime);
        }
    } 
    
    public void Activate()
    {
        isActived = true;
        Core.Instance.GameStateManager.SetGameState(GameState.CUTSCENE);
        StartCoroutine(nameof(IEcutSceneCorroutine));   
    }

    IEnumerator IEcutSceneCorroutine() // Corroutine de evento abertura da perade de pedra
    {
        if(cutSceneCam !=null) // validacao para evitar erro
        {
            cutSceneCam.SetActive(true); // camera recebe verdadeiro
        }
        yield return new WaitUntil(() => targetWall.position == opened.position); // aguarde ate que => posicao da perede esteja na posicao aberta

        if (cutSceneCam != null)// validacao para evitar erro
        {
            cutSceneCam.SetActive(false); // camere recebe falto
        }
        Core.Instance.GameStateManager.SetGameState(GameState.GAMEPLAY); // stade retorna para gameplay
    }

    public bool IsGetActivated()
    {
        return isActived;
    }
}
