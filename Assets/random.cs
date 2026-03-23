using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class random : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       
    }
    int sudah_terjawab = 0;
    public void acak_objek()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        int rnd = Random.Range(0,transform.childCount); //bisa diganti sesuai jumlah random yang diinginkan

        if(transform.GetChild(rnd).name != ("sudah_terjawab"))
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

    // Update is called once per frame
    void Update()
    {
        
    }


    public void random_posisi()
    {
        Vector3[] posisi = new Vector3[transform.childCount];
        bool[] sudah_terpasang = new bool[transform.childCount];

        for(int i = 0; i < posisi.Length; i++)
        {
            posisi[i] = transform.GetChild(i).transform.position;
            sudah_terpasang[i] = false;
        }

        for(int i = 0; i < posisi.Length; i++)
        {
            bool mengulang = true;
            while (mengulang)
            {
                int posisi_random = Random.Range(0, transform.childCount);
                if (!sudah_terpasang[posisi_random])
                {
                    transform.GetChild(i).transform.position = posisi[posisi_random];
                    sudah_terpasang[posisi_random] = true;
                    mengulang = false;
                }
                else
                {
                    mengulang = true;
                }
            }
        }
    }


}
