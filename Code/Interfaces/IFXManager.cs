
using UnityEngine;
public enum FXType
{ 
    DEATH,ITEM
}
public interface IFXManager
{
    void PlayFX(FXType fXType, Vector3 pos);
}
