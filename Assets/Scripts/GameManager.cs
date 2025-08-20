using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text ringText;
    private static int rings = 0;
    private static int currentLevel = 0;
    public bool isNext = false;
    public GameObject finishScreen;


    void Start()
    {

    }

    private void Update()
    {
        int totalRings = CheckRings();

        if (isNext)
        {
            Debug.Log("Total rings: " + totalRings);
            if (totalRings == 0)
            {
                currentLevel++;
                Debug.Log("Current level: " + currentLevel);
                NextLevel(currentLevel);
            }
            else
            {
                RestartLevel();
            }
        }

    }
    public void AddRing()
    {
        rings++;
        ringText.text = "Rings: " + rings;
        Debug.Log("All rings: " + rings);
    }

    int CheckRings()
    {
        GameObject[] ringsArray = GameObject.FindGameObjectsWithTag("Ring");
        Debug.Log("Array length: " + ringsArray.Length);
        return ringsArray.Length;
    }
    void NextLevel(int level)
    {
        SceneManager.LoadScene(level);
    }
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Victory()
    {
        finishScreen.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
}
