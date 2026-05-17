using UnityEngine;

public enum SFXType
{
    JUMP,TAKEDAMAGE,ENEMYDEATH,TAKEITEM
}

public interface IAudioManager
{
    void PlaySFX(SFXType sfxType);
}
