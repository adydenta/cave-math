using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class collider_hati : MonoBehaviour
{
    public GameObject hati1, hati2, hati3,hati4,hati5;
    public GameObject[] nyawa;

    void Start()
    {
        hati1.SetActive(true);
        hati2.SetActive(true);
        hati3.SetActive(true);
        hati4.SetActive(true);
        hati5.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "collider_salah")
        {

            if (!hati2.activeSelf)
            {
                hati1.SetActive(false);
                SceneManager.LoadScene("gagal");
            }
            if (!hati3.activeSelf)
            {
                hati2.SetActive(false);
            }
            if (!hati4.activeSelf)
            {
                hati3.SetActive(false);
            }
            if (!hati5.activeSelf)
            {
                hati4.SetActive(false);
            }
            Destroy(collision.gameObject);
            hati5.SetActive(false);
           
            Debug.Log("kena");
        }

    }
}
