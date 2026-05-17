using UnityEngine;

public class CrankManager : MonoBehaviour, IActivatable
{
    [SerializeField] private GameObject target;
    [SerializeField] private Sprite activatedSprite;
    private SpriteRenderer spriteRenderer;
    private bool isActivated;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Activate()
    {
        if (isActivated == true) { return; }
        isActivated = true;
        spriteRenderer.sprite = activatedSprite;

        if (target.TryGetComponent<IActivatable>(out IActivatable activatable))
        {
            activatable.Activate();
        }
    }
    public bool IsGetActivated()
    {
        return isActivated;
    }
}
