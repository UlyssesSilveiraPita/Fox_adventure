using UnityEngine;

public class EnemyBehaviuouMoveAtoB : MonoBehaviour, IEnemy
{
    [SerializeField] private Transform enemyTransform; // armazena o Transform do inimigo
    [SerializeField] private Transform pointA; // armazena o ponto A do inimigo
    [SerializeField] private Transform pointB; // armazena o ponto B do inimigo
    [SerializeField] private float movementSpeed; // armazena a velociade do inimigo

    [SerializeField] private bool isLookLeft; // armazena validacao boleana de olhando para esqueda para fazer o flip

    private Transform target; // armazena o ponto destino do inimigo 

    void Start()
    {
        resetEnemy();
        Invoke(nameof(EnemyRegisterToList), 0.1f); // invoke do metodo com espera de 0.1 segundo para dar tempo do mesmo se regitrar
    }

    private void Update()
    {
        enemyTransform.position = Vector2.MoveTowards(enemyTransform.position, target.position, movementSpeed * Time.deltaTime); // transform do inimigo recebe vector2 movetowards com horigem e destino a percorrer

        if(Vector2.Distance(enemyTransform.position, target.position) < 0.05f) // se distancia do inimigo ao chegar no destido for menor que 0.05f entao
        {
            //validacao ternaria
            target =  target == pointA ? pointB : pointA; //condicao ? valor se sim : valor se nao
        }

        // Flip
        if (target.position.x > enemyTransform.position.x && isLookLeft == true) // se destino for maior que posicao atual do inimigo e inimigo estiver olhando para a esqueda entao flip
        {
            flip();
        }
        else if (target.position.x < enemyTransform.position.x && isLookLeft == false) // se destino for menor que posicao atual do inimigo e inimigo estiver olhando para a direita entao flip
        {
            flip();
        }

    }

    void flip()
    {
        isLookLeft = !isLookLeft; // boleano recebe alor ao ontrario
        Vector3 scale = enemyTransform.localScale; // variavel Vector3 scale recebe local da escalad o inimigo
        scale.x *= -1; // scala recebe  multiplicador negativo para virar o sinal
        enemyTransform.localScale = scale; // variavel do local scale recebe valor novamente agora com o valor negativo 
    }
    void resetEnemy() // metodo para resetar a posicao do inimigo
    {
        enemyTransform.position = pointA.position; // posicao do personagem recebe o ponto A inicial
        target = pointB; // Destino do inimigo recebe ponto B
        if (isLookLeft) 
        {
            flip();
        }
    }

    public void EnemyReset(bool isResetPosition)
    {
        enemyTransform.gameObject.GetComponent<IDamageable>().ResetHP();
        if(isResetPosition == false) { return; }

        enemyTransform.position = pointA.position;
        target = pointB;
    }

    public void EnemyRegisterToList()
    {
        Core.Instance.EnemyManager.EnemyRegister(this.gameObject);
    }
}

