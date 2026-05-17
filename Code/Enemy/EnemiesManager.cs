using UnityEngine;
using System.Collections.Generic;
public class EnemiesManager : MonoBehaviour, IEnemiesManager
{
    [SerializeField] private List<GameObject> enemiesList = new List<GameObject>(); // lista que vai armazenar os inimigos

    void Start()
    {
        Core.Instance.EnemyManagerRegister(this); // Instanciando EnemyManagerRegister a esse script ai iniciar esse metodo esta vindo do Core
    }

    public void EnemyRegister(GameObject enemy)  // metodo EnemyRegister
    {
        if(enemiesList.Contains(enemy) == false) // se enemiesList.Contains(enemy) for falso entao add enemy
        {
            enemiesList.Add(enemy);
        }
    }

    public void EnemyReset() // metodo para resetar o inimigo
    {
        foreach(GameObject enemy in enemiesList) // para cada enimigo dentro de enemieList
        {
           bool isResetPosition = !enemy.activeSelf; // resetPosition recebe  resetposition ao contrario se for falso recebe verdadeiro
           enemy.SetActive(true); // liga o inimigo
           enemy.GetComponent<IEnemy>().EnemyReset(isResetPosition);   // enemy pega o componete IEnemy e o metodo EnemyReset( com a assinatura boleana isResetPosition
          
        }
    }

}
