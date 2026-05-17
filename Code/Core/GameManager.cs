using UnityEngine;
using System;
using System.Diagnostics.CodeAnalysis; // necessario por causa do evento do checkPoint

public class GameManager : MonoBehaviour, IGameManager
{
    public event Action<GameObject> OnCheckPointChanged; //puxando o evento de checkPoint do IGameManager

    [SerializeField] private int livesLeft;
    [SerializeField] private int gems;
    private Vector3 checkPoint; // armazena a posicao do player em um vector 3
    private bool isDoubleJumoReady; // armazera boleana se pode pular 2 vezes

    [Header("Player")]
    [SerializeField] private Transform playerTransform;

    public void addGem()
    {
        gems++;
        Core.Instance.UIManager.updateGems(gems);
        Core.Instance.AudioManager.PlaySFX(SFXType.TAKEITEM);

    }

    public Vector3 getLastCheckPoint()
    {
        return checkPoint;
    }

    public int getLives()
    {
        return livesLeft;
    }

    public void SetStartPosition(Vector3 pos) // metodo para chamar a posicao inicial do player caso n tenha pego nenhum checkPoint
    {
        checkPoint = pos;
    }

    public void setCheckPoint(GameObject checkPoint)
    {
        if (checkPoint.transform.position != this.checkPoint)
        {
            Core.Instance.AudioManager.PlaySFX(SFXType.TAKEITEM);

        }
        this.checkPoint = checkPoint.transform.position;   // atibui o checkpoint a variavel checkpoint desse script ( por isso usado o this )
        OnCheckPointChanged?.Invoke(checkPoint); // se tiver alguem inscrito atribuir
    }

    public void setLives(int value)
    {
        livesLeft += value;
        Core.Instance.UIManager.updateLives(livesLeft);
    }

    public void SetDoubleJump()
    {
        Core.Instance.AudioManager.PlaySFX(SFXType.TAKEITEM);
        isDoubleJumoReady = true;
    }

    public bool GetIsDoubleJumpReady()
    {
        return isDoubleJumoReady;
    }

    public void upDateUI()
    {
        if(Core.Instance.UIManager == null) { return; } 
        Core.Instance.UIManager.updateGems(gems);
        Core.Instance.UIManager.updateLives(livesLeft);
    }

    public void RegisterPlayer(Transform player) // metodo para registrar o player no gamemanager
    {
        playerTransform = player;
    }
    public Vector3 GetPlayerPosition() // metodo para saber a posicao do player
    {
        return playerTransform.position;    
    }

}
