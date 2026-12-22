using UnityEngine;
using System.Collections;

public class PlayerWindParticle : MonoBehaviour {

    private WindController wind;
    public Rigidbody playerShip; 


    public Vector3 debugOutShipVel;
    public Vector3 debugOutParticleVec;


    void Start()
    {
        this.wind = GameObject.FindGameObjectWithTag("Wind").GetComponent<WindController>();
        ParticleSystem.MainModule main = this.GetComponent<ParticleSystem>().main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = wind.Wind().magnitude;
    }
	
	// Update is called once per frame
	void Update () {

        // the particles seen from the boat is WIND-BOAT.VEL
        Vector3 particlesVec = wind.Wind() - playerShip.linearVelocity;



		ParticleSystem.MainModule main = this.GetComponent<ParticleSystem>().main;
		main.startSpeed = wind.Wind().magnitude;
        this.transform.rotation = Quaternion.FromToRotation(Vector3.forward, wind.Wind());


        debugOutShipVel = playerShip.linearVelocity;
        debugOutParticleVec = particlesVec;
	}
}
