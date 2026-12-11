// 일단 만들고 생각하자
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    [SerializeField] float jumpForce;
    [SerializeField] float runForce;
    [SerializeField] float maxRunSpeed;
    
    public Sprite[] walkSprites;
    public Sprite jumpSprites;
    float time = 0;
    int idx = 0;
    SpriteRenderer spriteRenderer;
    
    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        //점프 가속
        if (Input.GetKeyDown(KeyCode.Space))
        {
            this.rigid2D.AddForce(Vector2.up * jumpForce);
        }
        
        // 오른쪽 가속
        if (Input.GetKey(KeyCode.D) && this.rigid2D.linearVelocity.x < this.maxRunSpeed)
        {
            this.rigid2D.AddForce(Vector2.right * runForce);
        }
        
        // 왼쪽 가속
        if (Input.GetKey(KeyCode.A) && this.rigid2D.linearVelocity.x > -this.maxRunSpeed)
        {
            this.rigid2D.AddForce(Vector2.left * runForce);
        }
        
        // 애니메이션
        if (this.rigid2D.linearVelocityY != 0)
        {
            this.spriteRenderer.sprite = this.jumpSprites;
        }
        else
        {
            this.time += Time.deltaTime;
            if (this.time > 0.1f)
            {
                this.time = 0;
                this.spriteRenderer.sprite = this.walkSprites[idx];
                this.idx = 1 - this.idx;
            }
        }
    }
}
