using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class levelsoal : MonoBehaviour {

    int bukalevell;
    public Button[] tombol;
    public GameObject panelaturan;
	// Use this for initialization
	void Start () {
        /*
        panelaturan.SetActive(false);
        bukalevell = PlayerPrefs.GetInt("bukalevell", 1);

        for (int i = 0; i < tombol.Length; i++)
        {
            tombol[i].interactable = false;
        }

        for (int i = 0; i < bukalevell; i++)
        {
            tombol[i].interactable = true;
        }
        */
    }
	
	// Update is called once per frame
	void Update () {
	
	}
    public void levelload(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }












    /*
	public void introo(){
		SceneManager.LoadScene ("testttt");
	}

	public void level1(){
		SceneManager.LoadScene ("level1");
	}
	public void level2(){
		SceneManager.LoadScene ("level2");
	}
	public void level3(){
		SceneManager.LoadScene ("level3");
	}
	public void level4(){
		SceneManager.LoadScene ("level4");
	}	
	public void level5(){
		SceneManager.LoadScene ("level5");
	}
    */
    public void kembalimenu(){
		SceneManager.LoadScene ("main menu");
	}
	public void kembalikesoal()
	{
		panelaturan.SetActive(false);
	}
	public void aturan()
	{
		panelaturan.SetActive(true);
	}


}
