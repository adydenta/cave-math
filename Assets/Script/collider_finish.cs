using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
//using UnityEngine.RuntimePlatfom;

public class collider_finish : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		if (Application.platform == RuntimePlatform.Android) { 
		if(Input.GetKey(KeyCode.Escape))
            {
				SceneManager.LoadScene("levelsoal");
			}
		}
	}
    

	void OnCollisionEnter(Collision collision) {
		if (collision.gameObject.name == "Cubef")
        {
            Destroy(collision.gameObject);
            /*
            int selesailvl = SceneManager.GetActiveScene().buildIndex;
            if (selesailvl >= PlayerPrefs.GetInt("bukalevell"))
            {
                //PlayerPrefs.SetInt("bukalevell", selesailvl + 1);
                
                
            }
            Debug.Log("level " + PlayerPrefs.GetInt("bukalevell") + " telah dibuka");
            PlayerPrefs.SetInt("test", PlayerPrefs.GetInt("test")+1);
            Debug.Log("nilai playerprefs= "+PlayerPrefs.GetInt("test"));
            //PlayerPrefs.DeleteKey("test");
            SceneManager.LoadScene("levelsoal");
            */

            
            if (SceneManager.GetActiveScene().name == "level1")
            {
                PlayerPrefs.SetInt("bukalevell", 3);
                SceneManager.LoadScene("levelsoal");
            }
            if (SceneManager.GetActiveScene().name == "level2")
            {
                PlayerPrefs.SetInt("bukalevell", 4);
                SceneManager.LoadScene("levelsoal");
            }
            if (SceneManager.GetActiveScene().name == "level3")
            {
                PlayerPrefs.SetInt("bukalevell", 5);
                SceneManager.LoadScene("levelsoal");
            }
            if (SceneManager.GetActiveScene().name == "level4")
            {
                PlayerPrefs.SetInt("bukalevell", 6);
                SceneManager.LoadScene("levelsoal");
            }
            if (SceneManager.GetActiveScene().name == "level5")
            {
                PlayerPrefs.SetInt("bukalevell", 7);
                SceneManager.LoadScene("levelsoal");
            }

        }

	}

	public void waktuhabis()
    {
		SceneManager.LoadScene("gagal");
	}
}
