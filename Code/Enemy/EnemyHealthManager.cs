using UnityEngine;

public class EnemyHealthManager : MonoBehaviour, IDamageable
{
    [SerializeField] private GameObject rootObject;

    [Header("Health")]
    [SerializeField] private int maxHP;
    [SerializeField] private int currentHP;

    private void Start()
    {
        ResetHP();
    }

    public void takeDamage(int value)
    {
        currentHP -= value;

        if(currentHP <= 0)
        {
            die();
            return;
        }
        Core.Instance.AudioManager.PlaySFX(SFXType.TAKEDAMAGE);
    }
    public void ResetHP()
    {
        currentHP = maxHP;
    }

    void die()
    {
        Core.Instance.AudioManager.PlaySFX(SFXType.ENEMYDEATH);
        rootObject.SetActive(false);
    }

}
