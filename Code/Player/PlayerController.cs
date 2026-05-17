using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    [Header("Components")]
    private Transform playerTransform; // armazena o transform do personagem
    private Rigidbody2D rb_Player; // armazena o rigidbody do personagem
    private Animator rb_PlayerAnimator; // armasena o componente Animator do Player
    private PlayerHealthManger playerHealthManger; // armazena o script do PlayerHealthManager
   
    [Header("Movimentos do Player")]
    //[SerializeField] private float playerPosition; // armazena a posicao do player no eixo x
    [SerializeField] private float movementSpeed; // armazena a velocidade do player
    [SerializeField] private float jumpForce; // armazena a forca do Pulo do player
    [SerializeField] private bool isLookLeft; // boleano de verificacao olhando para esquerda
    private bool isWalk; // armazena boloeno se o Player esta andando
    private GameState currentGameState;


    [Header("Extra Jump")]
    [SerializeField] private int extraJump;
    [SerializeField] private float minHeightForExtraJump;
    [SerializeField] private float groundCheckMaxDistance;
    private int jumpsLeft;
    [SerializeField] private bool isHasJumped; // armazena boleno se o plauyer ja pulando

    [Header("Coyote Time")]
    [SerializeField] private float coyoteTime;
    private float coyoteTimerCounter;

    [Header("Jump Buffering")]
    [SerializeField] private float jumpBufferTime;
    private float jumpBufferCounter;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer; // armazena a layer do chao
    [SerializeField] private float groundLayerRadius; // armazena o diametro do raio  que vai detectar o chao
    [SerializeField] private bool isGrounded; // bool para detectar se o player esta no chao 

    [Header("Wall Slide / Wall Jump")]
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private float wallSlideSpeed;
    [SerializeField] private LayerMask wallLayer;
   
    private bool isTouchingWall;
    private int wallDirection;

    [Header("Wall Jump")]
    [SerializeField] private float wallJumpLockTime; // armazena o tempo que o jogador vai ficar impedido de pular novamente
    [SerializeField] private Vector2 wallJumpForce;
    private float wallJumpLockCounter; // arazena a contagem em si

    [Header("Dash")]
    [SerializeField] private float dashSpeed;
    [SerializeField] private float dashTime;
    private float dashCounter;
    private int dashDirection;

    [Header("Stomp")]
    [SerializeField] private LayerMask stopmLayer;
    [SerializeField] private Vector2 stompBoxSize;
    [SerializeField] private Vector2 stompBoxOffSet;

    [Header("Ladder")]
    [SerializeField] private bool isNearLadder; // infica que o player pode pegar a escada
    [SerializeField] private bool isNearLadderButton; // infica que estamos no final da escada ( inferior da escada )
    [SerializeField] private bool isNearLadderTop; // indica que estamos no topo da escada
    [SerializeField] private bool isClimbingLadder; // estamo pegando a escada
    [SerializeField] private bool isClimbing; // infica se estamos subindo ou descendo a escada
    [SerializeField] private Transform ladder; // objeto escada para posicionar
    [SerializeField] private Ladder ladderScript; // script que gerencia a escada
    [SerializeField] private float ladderReentryCooldown; // contador do tempo para acessar a escada novamente
    private float ladderReentryTimer; // tempo para acessar a escada novamente

    private float gravityScale;

    private GameObject interactable;

    float horizontal;
    float vertical;

    private InputManager Input;

    void Start()
    {
        rb_Player = GetComponent<Rigidbody2D>(); // atribuindo o rigidbody ao Startar
        gravityScale = rb_Player.gravityScale;
        rb_PlayerAnimator = GetComponent<Animator>(); // atribuindo o Animator ao startar
        playerHealthManger = GetComponent<PlayerHealthManger>();  // atribui o Script do PlayerHealthManager
        rb_Player.interpolation = RigidbodyInterpolation2D.Interpolate;

        Core.Instance.GameManager.RegisterPlayer(this.transform); // registrando a posicao do player no GameManager
        Core.Instance.GameStateManager.OnGameStateChanged += OnGameStateChange; // ao iniciar se inscreve no evento atravez do scriot do Core 

        Input = InputManager.Input; // tendo acesso ao ImputManager depois de atribuir o assemblins ao assemblin do Player
       
    }
    private void OnDisable()
    {
        Core.Instance.GameStateManager.OnGameStateChanged -= OnGameStateChange; // ao desligar se desinscreve no evento atravez do scriot do Core 

    }

    void Update()
    {
        InputsUpdade();
        AnimacaoUpdate();
        coyoteTimeUpadate();
        hundleJumpBuffer();
        wallSlideAtualizacao(); 

        if(ladderReentryTimer > 0)
        {
            ladderReentryTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        GroundCheck();
        StompUpdate();
        WallCheck();
    }

    private void OnTriggerEnter2D(Collider2D collision) // metodo de contato on com Trigger 
    {
        switch (collision.gameObject.tag)
        {
            case "Danger":

                int defaultDamage = 1;
                playerHealthManger.takeDamege(defaultDamage); // chamando o metodo de dano do playerHealthManager
                break;

            case "Item":
                Core.Instance.GameManager.addGem();
                collision.gameObject.SetActive(false);
                break;

            case "Interactable": 
                interactable = collision.gameObject;
                bool isActivated = interactable.GetComponent<IActivatable>().IsGetActivated();
                Core.Instance.UIManager.ShowActionButton(!isActivated);
                break;

            case "CheckPoint":
                Core.Instance.GameManager.setCheckPoint(collision.gameObject);
                break;

            case "Death":
                playerHealthManger.die(); // chamando metodo de morte direto
                //playerHealthManger.takeDamege(0, true);
                break;

            case "DubleJump":
                collision.gameObject.SetActive(false);
                Core.Instance.GameManager.SetDoubleJump();
              //  Core.Instance.AudioManager.PlaySFX(SFXType.TAKEITEM);
                break;

            case "Ladder":
                isNearLadder = true;
                ladder = collision.transform;
                ladderScript = ladder.GetComponent<Ladder>();
                break;

            case "BottonLadder":
                isNearLadderButton = true;
                break;
        }
    }

    private void OnTriggerExit2D(Collider2D collision) // metodo ao sair de contato com o Trigger
    {
        switch (collision.gameObject.tag)
        {
            case "Interactable":
                interactable = null;
                Core.Instance.UIManager.ShowActionButton(false);
                break;

            case "Ladder":
                isNearLadder = false;
                ladder = null;
                StopClimbingLadder();

                break;

            case "BottonLadder":
                isNearLadderButton = false;
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) // metodo ao entrar em colisao
    {
        switch (collision.gameObject.tag)
        {
            case "movingPlataforme":
                transform.parent = collision.transform;
                rb_Player.interpolation = RigidbodyInterpolation2D.Extrapolate;
                jumpBufferCounter = 0;
                break;

            case "TopLadder":
                isNearLadderTop = true;
                ladder = collision.transform.parent;
                break;

        }
    }
    private void OnCollisionExit2D(Collision2D collision) // metodo ao sair da colisao
    {
        switch (collision.gameObject.tag)
        {
            case "movingPlataforme":
                transform.parent = null;
                rb_Player.interpolation = RigidbodyInterpolation2D.Interpolate;
                break;

            case "TopLadder":
                isNearLadderTop = false;
                break;

        }
    }

    void InputsUpdade() // metodo dos Inputs do player
    {
        if(currentGameState != GameState.GAMEPLAY) // validacao para se o gameState for diferende de GamePlay o player n se move
        {
            isWalk = false;
            rb_Player.linearVelocity = Vector2.zero;
            return; 
        }

        //playerPosition = transform.position.x; // atribui a variavel a posicao x do player

        // Movimentacao esquerda / direita / cima
        horizontal = Input.GetAxis().x;
        vertical = Input.GetAxis().y;

        if(isNearLadder == true && vertical != 0 && horizontal == 0 && isClimbingLadder == false && ladderReentryTimer <= 0)
        {
            EnterLadder();
        }
        else if(isNearLadderTop == true && vertical < 0)
        {
            EnterLadder();
        }

        if(isClimbingLadder == true)
        {
            if(horizontal != 0)
            {
                StopClimbingLadder();
            }

            if(vertical < 0 && isGrounded == true && isNearLadderButton == true)
            {
                StopClimbingLadder();
            }

            isClimbing = vertical != 0;

            rb_Player.linearVelocityY = movementSpeed * vertical;

        }

        //float horizontal = Input.GetAxisRaw("Horizontal"); // armazena o Input de movimento do Player

        isWalk = horizontal != 0; // variavel bolena é true quando valor horizontal é difernte de 0

        // flip do personagem
        if (horizontal > 0 && isLookLeft == true)
        {
            flip();
        }
        else if (horizontal < 0 && isLookLeft == false)
        {
            flip();
        }

        // pulo do player
        if (Input.OnJump.WasPressedThisFrame())
        {
            jumpBufferCounter = jumpBufferTime; // ao apertar o pulo jumpbuffercounter recebe o jumpbufferTime
            isHasJumped = true;

            
            // Pulo na parede
            if (isTouchingWall == true && rb_Player.linearVelocityY < 0 ) // validacao para pular da parede
            {
                WallJump();
            }
            //pulando da Escada
            if(isClimbingLadder == true)
            {
                StopClimbingLadder();
                ladderReentryTimer = ladderReentryCooldown;
                playerJump();
            }

            // pulo CoyoteTime 
            else if((isGrounded == false && coyoteTimerCounter > 0 && rb_Player.linearVelocityY < 0) && isHasJumped == true)
            {
                playerJump();

            }
            // pulo extra
            else if(isFarEnoughFromGround() == true && jumpsLeft > 0 && isHasJumped == true  && Core.Instance.GameManager.GetIsDoubleJumpReady() == true && isGrounded == false)
            {
                playerJump();
                jumpsLeft--;
            }

        }
        // tecla de Interacao
        if(Input.OnInteract.WasPressedThisFrame() && interactable != null)
        {
            if(interactable.TryGetComponent<IActivatable>(out IActivatable interact)) // tenta pegar sua interface e faca a saida dela atravex da assinatura dada a ela
            {
                interact.Activate();
                Core.Instance.UIManager.ShowActionButton(false);
            }
                
        }
        
        // Dash
        if (Input.OnDash.WasPressedThisFrame() && isGrounded == true && dashCounter <= 0)
        {
            dashCounter = dashTime;
            dashDirection = isLookLeft == true ? -1 : 1;

        }

        //pulo estando na parede
        if (wallJumpLockCounter > 0) // se tempo proibido de pular depois de sair da parece for maior que zero continue diminuindo o tempo
        {
            wallJumpLockCounter -= Time.deltaTime;
        }
        else if(dashCounter > 0)
        {
            dashCounter -= Time.deltaTime;
            rb_Player.linearVelocityX = dashSpeed * dashDirection;
        }
        else
        {
            rb_Player.linearVelocityX = movementSpeed * horizontal; // aplicando velocidade de movimento
        }

        // ao soltar botao de pulo
        if (Input.OnJump.WasPressedThisFrame())
        {
            isHasJumped = false;
        }


    }

    void EnterLadder()
    {
        isClimbingLadder = true;
        transform.position = new Vector2(ladder.position.x, transform.position.y); // centralizar o personagem na escada
        ladderScript = ladder.GetComponent<Ladder>();
        if (ladderScript != null)
        {
            ladderScript.ActiveToLadder(false);
        }
        rb_Player.gravityScale = 0;
        rb_Player.linearVelocity = Vector2.zero;
    }

    void AnimacaoUpdate() // metodo de Atualizacao das Animacoes
    {
        rb_PlayerAnimator.SetBool("isWalk", isWalk); // variavel Player Animator recebe setBool isWalk
        rb_PlayerAnimator.SetBool("isGrounded", isGrounded); // variavel boleana de animcao recebe isGrounded
        rb_PlayerAnimator.SetFloat("speedY", rb_Player.linearVelocityY); // variaval float de animacao recebe variavel linear do eixo Y do Player
        rb_PlayerAnimator.SetFloat("isWall", isTouchingWall == true ? 1 : 0); //validacao ternaria, se estiver na parece e o isTouchiwall for veradeiro sendo 1  ou false 0
        rb_PlayerAnimator.SetBool("isDash", dashCounter > 0);
        rb_PlayerAnimator.SetBool("isClimbingLadder", isClimbingLadder);
        rb_PlayerAnimator.SetBool("isClimbing", isClimbing);


    }

    void StompUpdate() // Metodo de Atualizacaod o Stomp
    {
        if(isGrounded == false && rb_Player.linearVelocityY < 0) // estou pisando no chao e estou caindo?
        {
            Collider2D col = Physics2D.OverlapBox((Vector2)transform.position + stompBoxOffSet, stompBoxSize, 0, stopmLayer); // variavel colider 2d recebe ( local + stompbox, tamanho do stomp, angulo 0, e layer ) verificacao contante com a o colider
            if(col != null ) // se colicao for diferente de nulo chamar metodo de pulo
            {
                if(col.TryGetComponent<IDamageable>(out IDamageable script)) // validacao para no caso tentar pegar o Script "TryGetComponent" se coseguir pegar o script EnemyHealthManager deve atribuir a variavel criada ( script )
                {
                    Core.Instance.FXManager.PlayFX(FXType.DEATH, transform.position);
                    script.takeDamage(1); // acesse o metodo takeDamage(1) de dentro do script EnemyHealthManager
                }

                playerJump();
                isHasJumped = false;
            }
        }
    }

    void GroundCheck() // metodo de verificacao de colisao com o chao
    {
        bool wasGrounded = isGrounded;

        Collider2D col = Physics2D.OverlapCircle(transform.position, groundLayerRadius, groundLayer); // variavel de colisao e true quando a overlapcircle nascer na posicao do piver so jogador do diametro escolhos e na mascaralayer escolhida

        if (col != null) // validacao para caso colida com uma plataforma para evitar o bug do micro pulo
        {
            if(rb_Player.linearVelocityY > 0) // se velocidade em y for maior que zero
            {
                if(col.GetComponent<PlatformEffector2D>() != null) // e hove contato com o componente de plataforma efect
                {
                    isGrounded = false;  // chao recebe falso
                }
                else
                {
                    isGrounded = true; // se nao chao recebe verdadeiro
                }
            }
            else
            {
                isGrounded = true ;  // se velicidade em y for menor que zero entao chao e verdadeiro
            }
        }
        else // se nao tem colicao com plataforma efecto entao chao e veradeiro
        {
            isGrounded = false;
        }

        if(isGrounded == true && wasGrounded == false)
        {
            jumpsLeft = extraJump;
            //isHasJumped = false;
        }

    }

    void WallCheck() // metodo de verificao de colisao com a parede
    {
        RaycastHit2D hitLeft = Physics2D.Raycast(transform.position, Vector2.left, wallCheckDistance, wallLayer); // crinado raycast  a esquerda, metodo de fisica assim como o groumdCheck ele e um auto boleano
        RaycastHit2D hitRight = Physics2D.Raycast(transform.position, Vector2.right, wallCheckDistance, wallLayer); // crinado raycast  a direita, metodo de fisica assim como o groumdCheck ele e um auto boleano

        if(hitLeft.collider != null && isGrounded == false)
        {
            isTouchingWall = true;
            wallDirection = -1;
        }
        else if(hitRight.collider != null && isGrounded == false) 
        {
            isTouchingWall = true;
            wallDirection = 1;
        }
        else
        {
            isTouchingWall= false;
            wallDirection = 0;
        }

        /*if (hitLeft.collider != null || hitRight.collider != null && isGrounded == false) // se pelo menos um dos 2 lados tiver colisao entao isTouchingWall recebe true
        {
            isTouchingWall = true;
        }
        else // se nao recebe false
        {
            isTouchingWall = false;
        }*/
    }

    void playerJump() //metodo de pulo do player
    {
        /*if(rb_Player.linearVelocityY <= 0)
        {
        }*/
         rb_Player.linearVelocityY = 0;
         rb_Player.AddForceY(jumpForce, ForceMode2D.Impulse);
         isHasJumped = true;
         Core.Instance.AudioManager.PlaySFX(SFXType.JUMP);
    }

    void WallJump()
    {
        wallJumpLockCounter = wallJumpLockTime;
        rb_Player.linearVelocity = new Vector2(-wallDirection * wallJumpForce.x, wallJumpForce.y);
        flip();
        Core.Instance.AudioManager.PlaySFX(SFXType.JUMP);
    }

    void hundleJumpBuffer() // metodo de pulo no susto
    {
        jumpBufferCounter -= Time.deltaTime; // jumpBufferCounter vai estar constantemente diminuindo

        if(jumpBufferCounter > 0 && isGrounded == true) // se jumpBufferCounter for maior que zero && isGround for igual a true, entao pule e zera o buffercounter
        {
            playerJump();
            jumpBufferCounter = 0;
        }
    }

    void wallSlideAtualizacao() // metodo de atualizado da coliscao com a parece que altera a velocidade da descida
    {
        if(isTouchingWall == true && isGrounded == false && rb_Player.linearVelocityY < 0)
        {
            rb_Player.linearVelocity = new Vector2(rb_Player.linearVelocityX, Mathf.Max(rb_Player.linearVelocityY, - wallSlideSpeed));
        
        }
    }


    void coyoteTimeUpadate()  // metodo do breve pulo em queda
    {
        if (isGrounded == true) // se estiver pisando no chao coyoteTimerCounter receve o CoyoteTime
        {
            coyoteTimerCounter = coyoteTime;
        }
        else
        {
            coyoteTimerCounter -= Time.deltaTime; // se nao coyoteTime receve Time.Delata time para fazer uma contagem regressiva livre de interferencias de frames
        }
    } 

    bool isFarEnoughFromGround() // metodo boleano se esta distante do chao
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckMaxDistance, groundLayer); // rayCast nasce no pe do player com a distancia max setada no inspector e com a layer setada
        
        if(hit.collider != null) // se a colisao for diferente de nula 
        {
            return hit.distance >= minHeightForExtraJump;
        }

        return true;
    }

    void flip() // metodo de flip
    {
        isLookLeft = !isLookLeft; // boleano recebe valor invertido
        Vector3 scale = transform.localScale; // variavel armazena o valor do localScale
        scale.x *= -1; // variavel recebe multiplicacao -1 para trocar o sinal do eixo x
        transform.localScale = scale; // devolvendo o valor trocado para o localScale
    }
    void StopClimbingLadder()
    {
        if(ladderScript != null) // se for diferente de nulo
        {
            ladderScript.ActiveToLadder(true); 
        }
        isClimbingLadder = false;
        ladderScript = null;
        rb_Player.gravityScale = gravityScale;

    }

    void OnGameStateChange(GameState gameState)
    {
        currentGameState = gameState;
    }
  
    void OnDrawGizmosSelected() // metodo de desenho de gizmo
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, groundLayerRadius); // desenhando um gizmo de espera vazia no pe do personagem para identifica o chao

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + stompBoxOffSet, stompBoxSize); // desenho da caixa de Stomp pelo gizmo
    }

     
}
