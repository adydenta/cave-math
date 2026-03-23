using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coliderkubus : MonoBehaviour
{
	public GameObject objek1;
	public GameObject objek2;
	public GameObject objek3;
	public GameObject objek4;
	public GameObject objek5;

	// Use this for initialization
	void Start()
	{
		objek1.SetActive(false);
		objek2.SetActive(false);
		objek3.SetActive(false);
		objek4.SetActive(true);
		objek5.SetActive(false);
	}

	// Update is called once per frame
	void Update()
	{

	}

	void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.name == "Cube1")
		{
			//Destroy(collision.gameObject);
			objek1.SetActive(true);
		}

		if (collision.gameObject.name == "Cube2")
		{
			//Destroy(collision.gameObject);
			objek2.SetActive(true);
			objek1.SetActive(false);
		}

		if (collision.gameObject.name == "Cube3")
		{
			//Destroy(collision.gameObject);
			objek3.SetActive(true);
			objek2.SetActive(false);
		}

		if (collision.gameObject.name == "Cube4")
		{
			objek4.SetActive(true);
			objek3.SetActive(false);
		}
		
		if (collision.gameObject.name == "Cube5")
		{
			objek5.SetActive(true);
			objek4.SetActive(false);
		}

	}


}
