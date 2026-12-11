//주석 하나 하나 달기 귀찮으니까 그냥 위에 뭐하는 스크립트인지 씀
//플레이어가 Y좌표 -20보나 아래로 내려갈때 게임오버 씬으로 넘어가는 스크립트
//끝

using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    private float deathY = -40f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y <= deathY)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish")) //플레이어 태그가 달린것
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
