using UnityEngine;
using TMPro;

public class GoalFlag : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    public static int score = 0;

    //깃발이 생성될 위치
    private Vector2[] spawnPositions = new Vector2[]
    {
        new Vector2(6f,-3.2f),
        new Vector2(3f,-2.2f),
        new Vector2(0f,-1.2f),
        new Vector2(-3f,-0.2f),
        new Vector2(-6f,0.8f),
        new Vector2(0f,2.8f),
        new Vector2(3f,3.8f)
    };
    
    int currentIndex = -1;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //스코어 초기화
        score = 0;
        if (scoreText != null)
        {
            scoreText.text = "Score : " + score;
        }
        
        //시작시 랜덤 위치 깃발 생성
        MoveRandomPosition();
    }

    //플레이어의 콜라이더가 깃발 콜라이더와 닿았을때
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) //플레이어 태그가 달린것
        {
            //점수를 추가하고
            score += 100;

            if (scoreText != null)
            {
                scoreText.text = "Score : " + score;
            }
            
            //깃발 위치를 이동시킴
            MoveRandomPosition();
        }
    }

    //깃발 랜덤 위치로 이동
    void MoveRandomPosition()
    {
        //랜덤으로 다음 깃발 위치 정하기
        int nextIndex = Random.Range(0, spawnPositions.Length);
        
        //중복방지
        if (spawnPositions.Length > 1)
        {
            //새로정한 위치가 지금 위치랑 같으면
            while (nextIndex == currentIndex)
            {
                //다시 정하기
                nextIndex = Random.Range(0, spawnPositions.Length);
            }
        }
        
        //새 깃발 위치 받아오고
        currentIndex = nextIndex;
        //깃발 위치 옮기기
        transform.position = spawnPositions[currentIndex];
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
