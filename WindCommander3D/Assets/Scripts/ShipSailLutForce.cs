using UnityEngine;
using System.Collections;

public class ShipSailLutForce : MonoBehaviour {

	public Transform sailHinge; //sail angle
	public Transform wind; //wind angle
    public SailRopeControllerThree sailRopeController;

	public int relWindAngle;
	public int sailAngle;

	public float strength = 1;
	public float sailDrive;

    public bool sailsFurled = false;

 

	// Use this for initialization
	void Start () {
	
	}

	/**
	 * Currently the wind strengh is ignored. We just need the rel wind angle and the sail angle
	 */
    void FixedUpdate()
	{
        if (!sailRopeController.isInIrons && !sailsFurled)
        {
            //Calculate and add sail drive
    		relWindAngle = Mathf.Abs(Mathf.RoundToInt(Quaternion.FromToRotation(wind.forward, this.transform.forward).eulerAngles.y) - 180); //angle from wind forward to the boat forward
    		sailAngle = Mathf.RoundToInt(Mathhelp.AbsAngleY(-this.transform.forward, this.sailHinge.transform.forward)); //angle from the boat back to the sail direction
    		sailDrive = SpeedLUT.Instance.Speed(relWindAngle, sailAngle);
    		this.GetComponent<Rigidbody>().AddForce(sailDrive * this.transform.forward * strength);
            //Debug.DrawLine(this.transform.position + new Vector3(0,  3.5f, 0), this.transform.position + new Vector3(0, 3.5f, 0) + sailDrive * this.transform.forward * strength);
           

        }
        else
        {
            sailDrive = 0;
        }
	}
}
