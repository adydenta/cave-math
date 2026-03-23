using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class menu : MonoBehaviour
{
    public GameObject scrollbar;
    float scroll_pos = 0;
    float[] pos;

    void Start()
    {
    }


    void Update()
    {
        pos = new float[transform.childCount];
        float jarak = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = jarak * 1;
        }
        if (Input.GetMouseButton(0))
        {
            scroll_pos = scrollbar.GetComponent<Scrollbar>().value;
        }
        else
        {
            for (int i = 0; i < pos.Length; i++)
            {
                if (scroll_pos < pos[i] + (jarak / 2) && scroll_pos > pos[i] - (jarak / 2))
                {
                    scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[i], 0.1f);
                }
            }
        }

        /*      for (int i = 0; i < pos.Length; i++)
              {
              if (scroll_pos < pos[i] + (jarak / 2) && scroll_pos > pos[i] - (jarak / 2))
              {
                  transform.GetChild(i).localScale = Vector3.Lerp(transform.GetChild(i).localScale, new Vector3(1f, 1f,1f), 0.1f);
                  for(int a = 0; a < pos.Length; a++)
                  {
                      if (a != i)
                      {
                          transform.GetChild(a).localScale = Vector3.Lerp(transform.GetChild(a).localScale, new Vector3(0.8f, 0.8f,0.8f), 0.1f);
                      }
                  }
              }
                  }  */

        for (int i = 0; i < pos.Length; i++)
        {
            if (scroll_pos < pos[i] + (jarak / 2) && scroll_pos > pos[i] - (jarak / 2))
            {
                Debug.LogWarning("Current Selected Level" + i);
                transform.GetChild(i).localScale = Vector2.Lerp(transform.GetChild(i).localScale, new Vector2(1.2f, 1.2f), 0.1f);
                for (int j = 0; j < pos.Length; j++)
                {
                    if (j != i)
                    {
                        transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.8f, 0.8f), 0.1f);
                    }
                }
            }
        }




    }
}

