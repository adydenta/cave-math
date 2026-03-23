using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Acaksoal : MonoBehaviour
{
    int sudah_terjawab = 0;

    void Start()
    {
        acak_objek();
    }


    public void acak_objek()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        int rnd = Random.Range(1,2); //bisa diganti sesuai jumlah random yang diinginkan
        transform.GetChild(0).gameObject.SetActive(true);

        if (transform.GetChild(rnd).name != ("sudah_terjawab"))
        {
            sudah_terjawab++;
            transform.GetChild(rnd).gameObject.SetActive(true);
            transform.GetChild(rnd).name = "sudah_terjawab";
        }
        else
        {
            if (sudah_terjawab < transform.childCount) //bisa diganti sesuai jumlah random yang diinginkan
            {
                acak_objek();
            }
            else
            {
                print("selesai");
            }
        }


    }
    }
