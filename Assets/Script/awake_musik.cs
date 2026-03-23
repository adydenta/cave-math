using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class awake_musik : MonoBehaviour
{

    public GameObject music;

    void Awake()
    {
        DontDestroyOnLoad(music);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if ((scene.buildIndex != 1) && (scene.buildIndex != 2))
        {
            Destroy(music);
        }
    }


}
