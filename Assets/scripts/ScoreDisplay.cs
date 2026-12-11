//귀찮으니까 대충 설명
//GoalFlag.cs에서 score를 받아와서 출력
//끝
using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<TextMeshProUGUI>().text = "Final Score : " + GoalFlag.score;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
