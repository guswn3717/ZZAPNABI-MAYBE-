// 일단 만들고 생각하자
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    
    [Header("이동 & 점프 수치")]
    [SerializeField] float jumpForce;
    [SerializeField] float runForce;
    [SerializeField] float maxRunSpeed;
    [SerializeField] float stopSpeed;
    
    bool isGrounded = false;
    bool isTouchingWall = false;
    
    [Header("스프라이트 애니메이션")]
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
        
        // 마찰력 없애기(인터넷 찾아봄)
        PhysicsMaterial2D noFriction = new PhysicsMaterial2D("NoFriction"); //물리엔진 변수 무마찰을 선언하고 새로 무마찰이라는 이름의 물리 객체를 만들어라
        noFriction.friction = 0f; //무마찰 객체의 마찰은 0으로 지정
        noFriction.bounciness = 0f; //무마찰 객체의 튀어오름도 0으로 지정
        
        GetComponent<Collider2D>().sharedMaterial = noFriction; //해당 오브젝트에 붙은 2D콜라이더의 형식은 아까 만든 무마찰로 해라
    }

    void Update()
    {
        //점프 가속
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            this.rigid2D.AddForce(Vector2.up * jumpForce);
            isGrounded = false;            
        }
        
        // 오른쪽 가속
        if (Input.GetKey(KeyCode.D))
        {
            // 플레이어 방향 전환
            this.spriteRenderer.flipX = false;
            
            if (this.rigid2D.linearVelocityX < 0)
            {
                this.rigid2D.linearVelocityX *= stopSpeed;
            }

            if (this.rigid2D.linearVelocity.x < this.maxRunSpeed)
            {
                this.rigid2D.AddForce(Vector2.right * runForce);
            }
            
        }
        
        // 왼쪽 가속
        if (Input.GetKey(KeyCode.A))
        {
            //플레이어 방향 전환
            this.spriteRenderer.flipX = true;
            
            if (this.rigid2D.linearVelocityX > 0)
            {
                this.rigid2D.linearVelocityX *= stopSpeed;
            }

            if (this.rigid2D.linearVelocity.x > -this.maxRunSpeed)
            {
                this.rigid2D.AddForce(Vector2.left * runForce);
            }
            
        }
        
        // 마찰력이 없어져서 직접 속도를 줄여줘야함
        if (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
        {
            this.rigid2D.linearVelocityX *= stopSpeed;
        }
        
        // 애니메이션
        if (this.rigid2D.linearVelocityY != 0)
        {
            this.spriteRenderer.sprite = this.jumpSprites;
        }
        else if (Mathf.Abs(this.rigid2D.linearVelocity.x) < 0.1f && !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
        {
            this.time = 0;
            this.idx = 0;
            this.spriteRenderer.sprite = this.walkSprites[0];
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
    
    //콜라이더 충돌 감지 후 점프
    void OnCollisionStay2D(Collision2D collision)
    {
        isGrounded = false;
        isTouchingWall = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
            }
            else if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                isTouchingWall = true;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
        isTouchingWall = false;
    }

}
