//카메라 최대거리 설정하기 싫었는데... 카메라가 늦게 따라가서 그냥 넣음...
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform target; // 플레이어(Player) 연결
    [SerializeField] float followSpeed; // 따라가는 속도X
    [SerializeField] float maxDistance; // 카메라 최대 거리

    void LateUpdate()
    {
        //목표(플레이어 오브젝트의) 위치 설정
        Vector3 targetPos = new Vector3(target.position.x, target.position.y, transform.position.z);
        //목표 위치에서 카메라가 멀어질수록 빨라지게
        Vector3 nextPos = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
        
        //플레이어와의 거리 계산
        Vector2 offset = new Vector2(nextPos.x - target.position.x, nextPos.y - target.position.y);

        //플레이어와의 최대 거리를 빠져나가면
        if (offset.magnitude > maxDistance)
        {
            //최대거리 제한
            offset =  offset.normalized * maxDistance;
            //카메라 최종위치 확정
            nextPos = new Vector3(target.position.x +  offset.x, target.position.y + offset.y, transform.position.z);
        }
        
        //카메라 위치 반영
        transform.position = nextPos;
    }
}