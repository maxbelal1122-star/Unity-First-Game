using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameM : MonoBehaviour
{
  public float restartDelay = 0.5f;
  public GameObject completeLevelUI;
  public void CompleteLevel()
  {
    completeLevelUI.SetActive(true);
  }
  public void Restart()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
  }
  bool gameHasEnded = false;
  public void EndGame()
  {
    if (gameHasEnded == false)
    {
      gameHasEnded = true;
      Debug.Log("Game Over");
      Invoke("Restart", 2f);

    }
  }



}


