using UnityEngine;
using System;
public class FXManager : MonoBehaviour, IFXManager
{
    [SerializeField] private FXConfig[] fxList;
    private GameObject currentFX;

    public void PlayFX(FXType fXType, Vector3 pos)
    {
        currentFX = GetFX(fXType);
        currentFX.transform.position = pos;
        currentFX.SetActive(true);
    }

    private GameObject GetFX(FXType fxType) // metodo vai percorrer a lista se encontrar vai retorar o fx
    {
        foreach (var list in fxList) // Para cada ( list dentro de fxList) 
        {
            if(list.fxType == fxType) // se  list.fxType == fxType
            {
                return list.fx; // retorne list.fx
            }
        }

        return null; // se n achar nao retorne nada
    }
}

[Serializable]
public struct FXConfig
{
    public FXType fxType;
    public GameObject fx;
}