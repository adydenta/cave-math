using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class level_manager : MonoBehaviour
{
    //disesuaikan dengan "build scene"
    int bukalevel;

    public Button[] tombol;

    void Start()
    {
        bukalevel = PlayerPrefs.GetInt("bukalevell", 1);

        for (int i = 0; i < tombol.Length; i++)
        {
            tombol[i].interactable = false;
        }

        for (int i=0;i<bukalevel;i++) {
            tombol[i].interactable = true;
        }
    }

    public void levelload(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex+4);
    }

    public void Resetlevel()
    {
        PlayerPrefs.DeleteKey("bukalevell");
        Scene scene = SceneManager.GetActiveScene(); SceneManager.LoadScene(scene.name);
    }





}
