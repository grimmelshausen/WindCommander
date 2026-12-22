using UnityEngine;
using System.Collections;

public class WaterFrictionForce : MonoBehaviour {

	public float waterFriction = 1;

	Rigidbody r;

	// Use this for initialization
	void Start () {
		r = this.GetComponent<Rigidbody>();
	}
	
	// Update is called once per frame
	void FixedUpdate () {			
		/*
		 * This force is the backward drag of the water displacement. The faster the ship the F=~v^2 the drag.
		 * 
		 */ 
		
		
		//Drag
		float velocityMagnitude = r.linearVelocity.sqrMagnitude;
		r.AddForce(-r.linearVelocity.normalized*velocityMagnitude*waterFriction);
	}
}
