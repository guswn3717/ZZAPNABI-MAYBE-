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
    
    [Header("벽타기 & 벽점프")]
    [SerializeField] float climbSpeed; //벽에 붙어서 이동하는 속도
    [SerializeField] float ceilingMoveSpeed; //천장에 매달려서 이동하는 속도
    Vector2 wallJumpVelocity =  new Vector2(10f, 14f); //위쪽 대각선으로 튀게 할거임
    
    bool isGrounded = false;
    bool isTouchingWall = false;
    bool isTouchingCeiling = false;
    
    bool isHoldingWall = false;    //벽 홀드 고정 상태
    bool isHoldingCeiling = false; //천장 홀드 고정 상태

    float wallNormalX = 0f;
    float defaultGravity;
    float wallJumpLockTimer = 0f; //점프하자마자 다시 벽에 달라붙는거 방지
    
    [Header("스프라이트 애니메이션")]
    public Sprite[] walkSprites;
    public Sprite jumpSprites;
    
    float time = 0;
    int idx = 0;
    SpriteRenderer spriteRenderer;
    ChainArm chainArm;
    
    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.spriteRenderer = GetComponent<SpriteRenderer>();
        this.chainArm = GetComponent<ChainArm>();
        
        this.defaultGravity = this.rigid2D.gravityScale; //중력값 저장
        
        // 마찰력 없애기(인터넷 찾아봄)
        PhysicsMaterial2D noFriction = new PhysicsMaterial2D("NoFriction"); //물리엔진 변수 무마찰을 선언하고 새로 무마찰이라는 이름의 물리 객체를 만들어라
        noFriction.friction = 0f; //무마찰 객체의 마찰은 0으로 지정
        noFriction.bounciness = 0f; //무마찰 객체의 튀어오름도 0으로 지정
        
        GetComponent<Collider2D>().sharedMaterial = noFriction; //해당 오브젝트에 붙은 2D콜라이더의 형식은 아까 만든 무마찰로 해라
    }

    void Update()
    {
        //바로 벽에 안붙게
        if (wallJumpLockTimer > 0f)
        {
            wallJumpLockTimer -= Time.deltaTime;
        }

        if (!isGrounded && wallJumpLockTimer <= 0f && !chainArm.isGrappling)
        {
            //천장에 닿아있을 때 W를 누르면 천장 홀드 고정
            if (isTouchingCeiling && Input.GetKey(KeyCode.W))
            {
                isHoldingCeiling = true;
                isHoldingWall = false;
            }

            //벽에 닿아있을 때 벽 방향 키(A 또는 D)를 누르면 벽 홀드 고정
            bool pushingLeftWall = (wallNormalX > 0 && Input.GetKey(KeyCode.A));
            bool pushingRightWall = (wallNormalX < 0 && Input.GetKey(KeyCode.D));
            if (isTouchingWall && (pushingLeftWall || pushingRightWall))
            {
                isHoldingWall = true;
                isHoldingCeiling = false;
            }
        }

        //콜라이더 접촉이 끊어지거나 바닥에 닿으면 홀드 해제
        if (!isTouchingCeiling || isGrounded) isHoldingCeiling = false;
        if (!isTouchingWall || isGrounded) isHoldingWall = false;
        
        //천장에 붙으면
        if (isHoldingCeiling)
        {
            //중력 없애기
            this.rigid2D.gravityScale = 0f;

            //초기화
            float moveX = 0f;
            //천장에서 좌 우 이동
            if (Input.GetKey(KeyCode.D))
            {
                moveX = 1f;
                this.spriteRenderer.flipX = false;
            }
            else if (Input.GetKey(KeyCode.A))
            {
                moveX = -1f;
                this.spriteRenderer.flipX = true;
            }

            this.rigid2D.linearVelocity = new Vector2(moveX * ceilingMoveSpeed, 0f);

            //space 누르면 중력 복구
            if (Input.GetKeyDown(KeyCode.Space))
            {
                this.rigid2D.gravityScale = defaultGravity;
                this.rigid2D.linearVelocity = new Vector2(0, -2f); //아래로 살짝 떨구기
                isHoldingCeiling = false;
                isTouchingCeiling = false;
                wallJumpLockTimer = 0.15f; //천장에 바로 붙는 현상 방지
            }

            return;
        }

        //벽에 붙으면
        if (isHoldingWall)
        {
            //중력끄기
            this.rigid2D.gravityScale = 0f;

            //벽타기 속도
            float climbInput = 0f;

            //위
            if (Input.GetKey(KeyCode.W))
            {
                climbInput = 1f;
            }
            //아래
            else if (Input.GetKey(KeyCode.S))
            {
                climbInput = -1f;
            }

            this.rigid2D.linearVelocity = new Vector2(0f, climbInput * climbSpeed);

            //점프를 누르면 반대편 대각선 위쪽 방향으로 튕김
            if (Input.GetKeyDown(KeyCode.Space))
            {
                this.rigid2D.gravityScale = defaultGravity;
                this.rigid2D.linearVelocity = new Vector2(wallNormalX * wallJumpVelocity.x, wallJumpVelocity.y);
                this.spriteRenderer.flipX = (wallNormalX < 0);

                isHoldingWall = false;
                isTouchingWall = false;
                wallJumpLockTimer = 0.15f;
            }

            return;
        }

        //벽이나 천장이 아니면 중력 복구
        this.rigid2D.gravityScale = defaultGravity;

        //점프 가속
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            this.rigid2D.AddForce(Vector2.up * jumpForce);
            isGrounded = false;
        }
        
        if(wallJumpLockTimer <= 0f && !chainArm.isGrappling)
        {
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
        isTouchingCeiling = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
            }
            else if (contact.normal.y < -0.5f)
            {
                isTouchingCeiling = true;
            }
            else if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                isTouchingWall = true;
                wallNormalX = contact.normal.x;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
        isTouchingWall = false;
        isTouchingCeiling = false;
        wallNormalX = 0f;
    }

}
