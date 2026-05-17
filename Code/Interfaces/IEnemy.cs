using UnityEngine;

public interface IEnemy
{
    void EnemyReset(bool isResetPosition); // Metodo EnemyReset do script interface com assinatura boleana

    void EnemyRegisterToList(); // metodo da interface do IEnemy que e o registro do Enimigos em uma Lista
}
