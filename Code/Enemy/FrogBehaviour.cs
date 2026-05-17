using UnityEngine;
using System.Collections;

public class FrogBehaviour : MonoBehaviour, IEnemy
{
    [SerializeField] private Transform frog; // armazena a posicao do sapo
    [SerializeField] private Transform pointA; // armazena o ponto A
    [SerializeField] private Transform pointB; // armazena o ponto B
    [SerializeField] private float jumpDuration; // armazen a duracao do pulo
    [SerializeField] private float arcHeight; // armazena altura do pulo
    [SerializeField] private float delayJumps; // armazena a duracao do tempo entre um pulo e outro

    [SerializeField] private bool isLookLeft; // armazena se esta olhando para direita
    private bool goingB; // armazena se esta indo para o ponto B ( validacao boleana)

    private FrogController frogController; // armazena o script do saco controler a esse script

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyReset(true);
        frogController = GetComponentInChildren<FrogController>(); // atribuindo script do sapo controller
        Invoke(nameof(EnemyRegisterToList), 0.1f);

    }

    IEnumerator IEJumpCorroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayJumps);

            Vector3 start = goingB == true ? pointA.position : pointB.position; // variaveis das posicao para incrementar elas na corroutine abaixo recebendo validacao ternaria
            Vector3 end = goingB == true ? pointB.position : pointA.position; // variaveis das posicao para incrementar elas na corroutine abaixo recebendo validacao ternaria

            yield return IEJumpArcCorroutine(start, end); // quando no yield return se declada uma outra corroutine ele entende que tem que esperar o final dela para executar o priximo comando

            goingB = !goingB;
        }
    }

    IEnumerator IEJumpArcCorroutine(Vector3 start, Vector3 end) // metodo do pulo do sapo em parabola
    {
        if(end.x < frog.position.x && isLookLeft == false)
        {
            Flip();
        }
        else if( end.x > frog.position.x && isLookLeft == true) 
        {
            Flip();
        }

        float t = 0; // variavel para calcular o tempo para saber o intervalo t para percentual do tempo
        while (t < 1)
        {
            t += Time.deltaTime / jumpDuration; // tempo detaTime dividido pela duracao do pul
            float height = Mathf.Sin(Mathf.PI * t) *  arcHeight; // variavel de altura receve valor matematico do PI * t duracao do tempo * alturMaxima
            frog.position = Vector3.Lerp(start, end, t) + Vector3.up * height; // posicao do sapo do star ao final e o tempo + vector3.up * variavel da altura

            frogController.SetSpeedY(t < 0.5f ? 1 : -1); // validacao ternaria para arrmar o problema por ele n ter rigdbody e esta usando valocidade em Y para alterar a animacao do sapo na subida e na descida

            yield return null;
        }
        
        frog.position = end;
    }

    public void EnemyReset(bool isResetPosition)
    {
        frog.gameObject.GetComponent<IDamageable>().ResetHP(); // gameObjecto do sapo pega o componente IDamageable que e o Script Interface de Dano e execura o metodo ResetHp
        if(isResetPosition == false) { return; } // ser o reset da morte por falso ele so vai resetar a vida que esta em cima e vai retornar caso eles tenham morridos e o player morrer ai sim ele reseta a vida e a posicao
      
        StopAllCoroutines();
        StartCoroutine(nameof(IEJumpCorroutine));

        goingB = true;
        frog.position = pointA.position; // sapo receve posicao inical 
        if(isLookLeft == false )
        {
            Flip();
        }
    }

    void Flip () // metodo de flip
    {
        isLookLeft = !isLookLeft; // olhando para esquerda receve diferente de olhar para direita
        Vector2 scale = frog.localScale; // vector 2 scala = a escala local do sapo
        scale.x *= -1; // escala fica negativa
        frog.localScale = scale; // escala do sapo receve escala negativa.
    }

    private void OnDrawGizmosSelected() // metodo de desenho do gizmo
    {
        if(pointA == null || pointB == null) { return; } // se ponto a ou b for nulo retorne
        Gizmos.color = Color.yellow; // pintando linha de amarelo
        const int resolution = 20; // crinado 20 linhas

        for(int i = 0; i < resolution; i++) // looping for indice i recebe 0; indice i for menor que resolucao; i++
        {
            float t1 = i / (float) resolution; // Calculo da posicao em tempo posi 1 para atribuir ao Lerp em float
            float t2 = (i + 1) / (float) resolution; // Calculo da posicao em tempo posi 2 para atribuir ao Lerp em float

            Vector3 pos1 = Vector3.Lerp(pointA.position, pointB.position, t1) + Vector3.up * Mathf.Sin(Mathf.PI * t1) * arcHeight;
            Vector3 pos2 = Vector3.Lerp(pointA.position, pointB.position, t2) + Vector3.up * Mathf.Sin(Mathf.PI * t2) * arcHeight;

            Gizmos.DrawLine(pos1, pos2); // DrawLine precisa de uma posicao A e um posicao B
        }
    }

    public void EnemyRegisterToList() // fazendo o registro do sapo a lista de registro de enimigos no script Interface IEnemy
    {
        Core.Instance.EnemyManager.EnemyRegister(this.gameObject); // passando esse script para ser registrado a lista de inimigos
    }
}
