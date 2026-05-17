using UnityEngine;
using System; // necessario ara fazer chamadas de evento

public interface IGameManager
{
    int getLives(); // metodo que armazena as vidas
    void setLives(int value); // metodo para ganhar e perder vidas
    void addGem(); // metodo para add gemas
    void SetDoubleJump(); // puxando o metodo do GameManager pois o PlayerController n tem acesso direto ao GameManager
    bool GetIsDoubleJumpReady(); // puxando o metodo do GameManager pois o PlayerController n tem acesso direto ao GameManager
    void SetStartPosition(Vector3 pos); // Metodo para Armazenando a posicao inicial do player para ser o respaw caso n tenha pego um checkPoint
    void setCheckPoint(GameObject checkPoint); // metodo que vai armazenar as posicoes dos checkPoints
    
    event Action<GameObject> OnCheckPointChanged; // evento para chamar o check Point
   
    Vector3 getLastCheckPoint(); // variavel armazena o ultimo checkPoint
    void upDateUI(); // metodo para atualizar a interface
    void RegisterPlayer(Transform player);
    Vector3 GetPlayerPosition();

}
