using UnityEngine;

public class ChainArm : MonoBehaviour
{
    [Header("사슬팔 기본 설정")]
    [SerializeField] float maxChainDistance = 12f; // 사슬 최대 사거리
    [SerializeField] LayerMask wallLayer;          // 사슬이 꽂힐 벽/천장 레이어

    [Header("스윙 부스트 & 끌려가기 수치")]
    [SerializeField] float swingBoostForce = 15f;  // Shift + 방향키 순간 가속 힘
    [SerializeField] float pullSpeed = 22f;        // Space 눌렀을 때 꽂힌 지점으로 날아가는 속도

    DistanceJoint2D joint;
    LineRenderer line;
    Rigidbody2D rigid2D;
    Camera mainCam;

    public bool isGrappling = false; // PlayerController에서 감속 끄기 위해 public 선언
    bool canSwingBoost = false;      // 사슬 한 번 잡을 때마다 1회 충전되는 스윙 부스트
    Vector2 grapplePoint;

    void Start()
    {
        joint = GetComponent<DistanceJoint2D>();
        line = GetComponent<LineRenderer>();
        rigid2D = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;

        joint.enabled = false;
        line.enabled = false;
    }

    void Update()
    {
        // 1. 마우스 좌클릭: 사슬 발사 & 잡기
        if (Input.GetMouseButtonDown(0))
        {
            ShootChain();
        }

        // 2. 마우스 좌클릭 뗌: 사슬 해제 (관성 유지)
        if (Input.GetMouseButtonUp(0))
        {
            ReleaseChain();
        }

        // 3. 사슬을 잡고 있는 동안의 액션
        if (isGrappling)
        {
            // 사슬 선 위치 실시간 갱신
            line.SetPosition(0, transform.position);
            line.SetPosition(1, grapplePoint);

            // Shift + 방향키(A/D)로 스윙 포스 추가 (잡기당 1회 제한)
            if (canSwingBoost && Input.GetKey(KeyCode.LeftShift))
            {
                float boostDir = 0f;
                if (Input.GetKey(KeyCode.D))
                {
                    boostDir = 1f;
                }
                else if (Input.GetKey(KeyCode.A))
                {
                    boostDir = -1f;
                }

                if (boostDir != 0f)
                {
                    rigid2D.AddForce(new Vector2(boostDir * swingBoostForce, 0f), ForceMode2D.Impulse);
                    canSwingBoost = false; // 사용 완료 새로 사슬 잡기 전까지 잠금
                }
            }

            // Space 누르면 사슬 끊으면서 꽂힌 지점으로 강하게 끌려가기
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Vector2 pullDirection = (grapplePoint - (Vector2)transform.position).normalized;
                ReleaseChain();
                rigid2D.linearVelocity = pullDirection * pullSpeed;
            }
        }
    }

    void ShootChain()
    {
        Vector2 mouseWorldPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouseWorldPos - (Vector2)transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, maxChainDistance, wallLayer);

        if (hit.collider != null)
        {
            isGrappling = true;
            canSwingBoost = true; // 새로 사슬을 잡았으니 스윙 부스트 1회 충전!
            grapplePoint = hit.point;

            joint.connectedAnchor = grapplePoint;
            joint.distance = Vector2.Distance(transform.position, grapplePoint);
            joint.enabled = true;

            line.enabled = true;
            line.SetPosition(0, transform.position);
            line.SetPosition(1, grapplePoint);
        }
    }

    void ReleaseChain()
    {
        isGrappling = false;
        joint.enabled = false;
        line.enabled = false;
    }
}
