using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soliderr : MonoBehaviour {
	public GameObject kubus;
	public GameObject kubus1;
	public GameObject kubus2;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	
	/*	void OnCollisionEnter(Collision collision)
    {
		Debug.Log("enter");
		kubus.SetActive(false);
	}

	void OnCollisionStay(Collision collision)
	{
		Debug.Log("stay");
		kubus2.SetActive(false);
	}*/

		void OnCollisionExit(Collision collision)
		{
			Debug.Log("enter");
			kubus1.SetActive(false);
			kubus.SetActive(false);
			kubus2.SetActive(false);
		

		}


	
}
