using UnityEngine;

public interface IEnemiesManager
{
    void EnemyRegister(GameObject enemy); // metodo EnemyRegister com assinatura de GameObject dos enimigos ( interface IEnemiesManager o controlador dos enimigos )
    void EnemyReset(); // metodo EnemyReset do IEnemiesManager

}
