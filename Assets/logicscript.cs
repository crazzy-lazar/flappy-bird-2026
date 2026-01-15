using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class logicscript : MonoBehaviour
{
    public int score;
    public TMP_Text scoretext;
    public GameObject GameoverScreen;
    public GameObject GamestartScene;
    


    public void addScore()
    {
        score = score + 1;
        scoretext.text = score.ToString();

    }
    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void exit()
    { Application.Quit(); }
    public void Gameover()
    {
        GameoverScreen.SetActive(true);
    }

    public void Gamestart()
    {
        GamestartScene.SetActive(true);
        
    }

    
}
