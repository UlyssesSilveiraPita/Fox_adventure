using UnityEngine;

public class AudioManager : MonoBehaviour, IAudioManager
{
    [Header("Component")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip item;
    [SerializeField] private AudioClip damage;
    [SerializeField] private AudioClip enemyDeath;

    void Start()
    {
        Core.Instance.AudioRegister(this); // inicializando o registro do script no core
    }

    public void PlaySFX(SFXType sfxType) // metodo para tocar somente um vez os efeitos sonoros utilizando o outro metodo onde estao organizados pelo switch
    {
        sfxSource.PlayOneShot(takeSFX(sfxType)); 
    }

    AudioClip takeSFX(SFXType sfxType) // metodo dos efeitos sonoros
    {
        AudioClip clip = null;

        switch (sfxType)
        {
            case SFXType.JUMP:
                clip = jump;
                break;

            case SFXType.ENEMYDEATH:
                clip = enemyDeath;
                break;

            case SFXType.TAKEDAMAGE:
                clip = damage;
                break;

            case SFXType.TAKEITEM:
                clip = item;
                break;

        }
        return clip;
    }
}
