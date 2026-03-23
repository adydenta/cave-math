using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class sound : MonoBehaviour
{
    public AudioSource lagu1, lagu2, sentuh;
    public Slider volume_musik, volume_efek;
   
    void Start()
    {
    }


    void OnMouseDown()
    {
        sentuh.Play();
        sentuh.volume = volume_efek.value;
    }

    void Update()
    {
    }

    public void tombollagu1()
    {
        lagu1.Play();
        lagu2.Stop();
        lagu1.volume = volume_musik.value;
    }

    public void tombollagu2()
    {
        lagu1.Stop();
        lagu2.Play();
        lagu2.volume = volume_musik.value;
    }

    public void pindahkemenu()
    {
        SceneManager.LoadScene("Menu");
        //Destroy(GameObject.FindWithTag("musik")); //mematikan gameobject/musik
        //Destroy(GameObject.FindWithTag("musik")); //mematikan gameobject/musik
    }
}
