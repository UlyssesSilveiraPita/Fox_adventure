using UnityEngine;
using UnityEngine.InputSystem;


public class InputManager : MonoBehaviour
{
    public static InputManager Input;

    public InputActionAsset InputActions;

    public InputAction movement;
    [HideInInspector] public InputAction buttonStart;
    [HideInInspector] public InputAction OnJump;
    [HideInInspector] public InputAction OnInteract;
    [HideInInspector] public InputAction OnDash;

   
    private void OnEnable()
    {
        InputActions.FindActionMap("GamePlay").Enable();
    }
    public void Awake()
    {
        if(Input != null && Input != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Input = this;
             
        movement = InputActions.FindAction("Moviment");
        buttonStart = InputActions.FindAction("Start");
        OnJump = InputActions.FindAction("Jump");
        OnInteract = InputActions.FindAction("Interact");
        OnDash = InputActions.FindAction("Dash");

        DontDestroyOnLoad(this.gameObject);

    }



    private void OnDisable()
    {
        InputActions.FindActionMap("GamePlay").Disable();

    }

    public Vector2 GetAxis()
    {
        return movement.ReadValue<Vector2>();  
    }

}
