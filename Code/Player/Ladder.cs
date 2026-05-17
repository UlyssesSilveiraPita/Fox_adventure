using UnityEngine;

public class Ladder : MonoBehaviour
{
    [SerializeField] private GameObject topLadder;

    public void ActiveToLadder(bool value)
    {
        topLadder.SetActive(value);
    }
}
