using UnityEngine;

public class FrogController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private bool isGrounded;
    [SerializeField] private LayerMask groundLayer;
    private float speedY; // armazena eixo y do sapo

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();   
    }

    public void SetSpeedY(float value )
    {
        this.speedY = value;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(transform.position, 0.15f, groundLayer);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetFloat("speedY", speedY);
    }
}
