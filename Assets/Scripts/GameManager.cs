using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject winTxt;
    public Button restartBtn;
    int score = 0;

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ScoreUp()
    {
        score++;

        if (score >= 4)
        {
            Win();
        }
    }

    void Win()
    {
        winTxt.SetActive(true);
        restartBtn.gameObject.SetActive(true);
    } 

    public void Restart()
    {
        SceneManager.LoadScene("Game");
    }  
}
