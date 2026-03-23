using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soalll : MonoBehaviour {
	public GameObject shape;

	void Start()
    {
		shape.SetActive(false);
	}
	void OnCollisionExit(Collision collision)
	{
        if (collision.gameObject.name == "cekpoint1")
        {
			shape.SetActive(true);
			
		}

		if (collision.gameObject.name == "slsaipoint1")
		{
			shape.SetActive(false);

		}



	}
}



/*void OnTriggerEnter(Collider other)
{
	Debug.Log("aktif1");
	if (other.gameObject.tag == "soal")
	{
		shape.SetActive(false);
		Debug.Log("aktif");

	}
}*/

/*void OnCollisionEnter(Collision collision)
{
	Debug.Log("enter");
	shape.SetActive(false);

}*/
