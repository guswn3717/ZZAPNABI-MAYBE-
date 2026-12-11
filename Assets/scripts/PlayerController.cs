// 일단 만들고 생각하자
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    [SerializeField] float jumpForce = 600.0f;
    [SerializeField] float runForce = 30.0f;
    [SerializeField] float maxRunSpeed = 2.0f;
    
    void Start()
    {
        Application.targetFrameRate = 60;
        rigid2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(Input.GetButtonDown(""))
    }
}
