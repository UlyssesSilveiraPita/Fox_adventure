using System.Collections;
using UnityEngine;

public class PlayerHealthManger : MonoBehaviour
{
    [SerializeField] private int maxHP; // armazena a vida maxima do player
    [SerializeField] private int currentHP; // armazena a vida atual do player

    private SpriteRenderer spriteRenderer; // armazena o spriteRenderer do player
    private bool isInvunerable; // armazena o boleano se o player esta o ou n invuneravel
    private bool isDie;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>(); // instancia o SpriteRenderer do player
        StartCoroutine(nameof(WaitForCoreThenResetHP)); // startando a corroutine para aguardar a inicializacao dos cores e ResetHP

        Core.Instance.GameManager.SetStartPosition(transform.position); // ao iniciar armazena o local como sendo o ponto de partida
    }

    public void resetHP()
    {
        currentHP = maxHP; // vida inicial recebe vida maxima
        if (Core.Instance.UIManager != null)
        {
            Core.Instance.UIManager.updateHP(currentHP); // atualizando o Hp na interface atracez do core puxando os metodos
        }

    }

    public void takeDamege(int value, bool isDead = false) // metodo para tomar dano ( retona inteiro e boleano )
    {
        if (isDead == true) { return; } // validacao para n tomar dano quando estiver morto
        if (isInvunerable == true) { return; } // validacao para nao tomar dano quando estiver invuneravel

        currentHP -= value; // currenteHP recebe currentHP - Value (valor do dano)
        
        Core.Instance.UIManager.updateHP(currentHP); // atualizando o Hp na interface atracez do core puxando os metodos

        if(currentHP <= 0)
        {
            die();
        }
        else
        {
            Core.Instance.AudioManager.PlaySFX(SFXType.TAKEDAMAGE);
            StartCoroutine(nameof(IEDamageFeedBackCoroutine));
        }
    }

    public void die()
    {
        if(isDie == true) { return; }
        isDie = true;
        Core.Instance.GameManager.setLives(-1); // chama o metodo de perder vida la do GameManager
        spriteRenderer.enabled = false;
        Core.Instance.AudioManager.PlaySFX(SFXType.ENEMYDEATH);


        if (Core.Instance.GameManager.getLives() >= 0)
        {
            // respaw
            StartCoroutine(nameof(dieCorroutine));
        }
        else
        {
            // game over
            //resetHP();
            Core.Instance.GameManager.setLives(4);
            Core.Instance.SceneController.LoadScene("Title");
        }

    }
    IEnumerator dieCorroutine()
    {
        Core.Instance.fadeSysteme.fade(); // manda esurecer a tela
        Core.Instance.GameStateManager.SetGameState(GameState.FADE); // troca o stado do game
        yield return new WaitUntil(() => Core.Instance.fadeSysteme.getFadeComplete() == true);
        spriteRenderer.enabled = true;
        isDie = false;
        resetHP();
        transform.position = Core.Instance.GameManager.getLastCheckPoint(); // manda o player para o ultimo checkPoint dele
        Core.Instance.EnemyManager.EnemyReset(); // chamando o metodo para resetar os inimigos caso o player tenha morrido
        yield return new WaitForSeconds(1f);
        Core.Instance.fadeSysteme.fade(); // manda esurecer a tela
        Core.Instance.GameStateManager.SetGameState(GameState.GAMEPLAY); // troca o stado do game

    }

    IEnumerator IEDamageFeedBackCoroutine()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;

        StartCoroutine(nameof(IEInvunerabilityCoroutine));
    }

    IEnumerator IEInvunerabilityCoroutine()
    {
        isInvunerable = true;

        for (int i = 0; i < 8; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.15f);

        }
        spriteRenderer.enabled = true;
        isInvunerable = false;  
    }

    IEnumerator WaitForCoreThenResetHP() // Metodo IEnumerator para aguartar  carregar os cores
    {
        yield return new WaitUntil(() => Core.Instance != null && Core.Instance.UIManager != null); // aguardar ate que Core.instance seja diferente de nullo e core.instance.Uimanger seja diferente de nulo entao  resetHP
        resetHP();
    }
}
