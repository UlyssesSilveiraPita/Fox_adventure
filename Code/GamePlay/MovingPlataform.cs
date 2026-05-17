using UnityEngine;
using System.Collections;

public class MovingPlataform : MonoBehaviour, IActivatable
{
    [SerializeField] private Transform plataform; //armazena o transform da plataforma
    [SerializeField] private Transform[] wayPoints; // armazena o pontos da plataforma em array
    [SerializeField] private float movementSpeed; // armazena a velocidade de movimento da plataforma
    [SerializeField] private bool isActived; // armazena boleano de ativacao da plataforma


    private int currentIndex; // armazena a posicao atual da plataforma
    private bool isReversing; // armazena validacao bolena se a plataforma esta indo ou voltando

    private Transform target;

    [SerializeField] private GameObject cutSceneCam;

    void Start()
    {
        plataform.position = wayPoints[0].position; // atribui a posicao 1 a plataforma ao iniciar
        currentIndex = 0;
    }

    void Update()
    {
        if (wayPoints.Length < 2 || plataform == null) { return; } // validacao se quantida de pontos for menor que 2 ou plataforma for nula retorne

        if (isActived == false) { return; }

        target = wayPoints[currentIndex]; // variavel receve constimetno ponto atual por onde  plataforma esta passando
        plataform.position = Vector3.MoveTowards(plataform.position, target.position, movementSpeed * Time.deltaTime); // movimentacao da plataforma

        if (Vector3.Distance(plataform.position, target.position) < 0.01f) // se posicao da platafor e distancia do ponto destino for menor que 0.01f entao
        {
            if (isReversing == false) // estou indo, entao soma
            {
                currentIndex++;
                if (currentIndex >= wayPoints.Length) // se currentIndex for maior ou igual ao tamanho total dos pontos entao currentinIndex recebe pontos -2 para voltar a posicao anterior como um looping
                {
                    currentIndex = wayPoints.Length - 2;
                    isReversing = true;
                }
            }
            else if (isReversing == true) // caso reverse seja falso
            {
                currentIndex--;
                if (currentIndex < 0) // se currentIndex for menor ou igual a 0. currentIndex recebe posicao 1 e reverse recebe falso
                {
                    currentIndex = 1;
                    isReversing = false;
                }
            }
        }

    }
    IEnumerator IEcutSceneCorroutine() // Corroutine de evento abertura da perade de pedra
    {
        if (cutSceneCam != null) // validacao para evitar erro
        {
            cutSceneCam.SetActive(true); // camera recebe verdadeiro
        }
        yield return new WaitForSeconds (3.5f); // aguarde ate o tempo acabar

        if (cutSceneCam != null)// validacao para evitar erro
        {
            cutSceneCam.SetActive(false); // camere recebe falto
        }
        Core.Instance.GameStateManager.SetGameState(GameState.GAMEPLAY); // stade retorna para gameplay
    }

    public void Activate() // metodo ativar do IActivatable
    {
        isActived = true;
        if(cutSceneCam == null) { return; }
        Core.Instance.GameStateManager.SetGameState(GameState.CUTSCENE);
        StartCoroutine(nameof(IEcutSceneCorroutine));
    }

    public bool IsGetActivated()
    {
        return isActived;
    }
}
