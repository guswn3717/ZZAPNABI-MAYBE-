//주석 하나 하나 달기 귀찮으니까 그냥 위에 뭐하는 스크립트인지 씀
//할당된 버튼을 누르면 해당 씬으로 넘어가거나 게임을 종료 해주는 스크립트
//끝

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void GoToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
    public void GoToInGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("InGame");
    }
    public void QuitGame()
    {
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
