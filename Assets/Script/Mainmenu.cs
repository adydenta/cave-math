using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Mainmenu : MonoBehaviour {
	public GameObject panelmenu;
	public GameObject panelabout;
	public GameObject panelklar;
    public GameObject panelmusik;
    public AudioSource laguawal,lagu1,lagu2,soundsentuh;
    public Slider volume_musik, volume_efek;
    
        void Awake()
        {
        /*
            GameObject[] objs = GameObject.FindGameObjectsWithTag("musik");

            if (objs.Length > 1)
            {
                Destroy(this.gameObject);
            }
            DontDestroyOnLoad(this.gameObject);
        */
        
    }
        


    void Start () {
		panelabout.SetActive (false);
		panelklar.SetActive (false);
        panelmusik.SetActive(false);
        if (!laguawal.isPlaying)
        {

            laguawal.Play();
        }

    }
	
	
	void Update () {

    }

	public void game(){
		SceneManager.LoadScene ("levelsoal");
	}
	public void keluar(){

		Application.Quit();
	}

	public void about(){
		panelabout.SetActive (true);
		panelmenu.SetActive (false);
	}
	public void kmbli(){
		panelabout.SetActive (false);
        panelmusik.SetActive(false);
		panelmenu.SetActive (true);
	}
	public void musik(){
        panelmusik.SetActive(true);
        panelmenu.SetActive(false);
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
        //Destroy(GameObject.Find("Lagu"));
        GameObject.Find("lagu 1").SetActive(false);

    }
    

}
