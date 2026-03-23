using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.ThirdPerson;

public class controljoystik : MonoBehaviour {
	public FixedJoystick LeftJoystick;
	//public FixedJoystick RightJoystick;
	public FixedTouchField touchField;
	public FixedButton Button;
	protected ThirdPersonUserControl Control;

	protected float cameraanggle;
	protected float cameraangglespeed=0.2f;

	// Use this for initialization
	void Start () {
		Control = GetComponent < ThirdPersonUserControl >();
	}
	
	// Update is called once per frame
	void Update () {
		Control.m_Jump = Button.Pressed;
		Control.Minput = LeftJoystick.inputVector.y;
		Control.Vinput = LeftJoystick.inputVector.x;

		cameraanggle += touchField.TouchDist.x * cameraangglespeed;
		Camera.main.transform.position = transform.position +Quaternion.AngleAxis(cameraanggle,Vector3.up)* new Vector3(1.5f, 0.5f, -1);
		Camera.main.transform.rotation = Quaternion.LookRotation(transform.position+Vector3.up*1f-Camera.main.transform.position, Vector3.up);


	}
}
