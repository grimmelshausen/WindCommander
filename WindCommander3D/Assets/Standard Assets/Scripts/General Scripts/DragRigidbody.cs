using System.Collections;
using UnityEngine;

public class DragRigidbody : MonoBehaviour
{
	public float spring = 50.0f;
	public float damper = 5.0f;
	public float drag = 10.0f;
	public float angularDrag = 5.0f;
	public float distance = 0.2f;
	public bool attachToCenterOfMass = false;

	private SpringJoint springJoint;

	void Update ()
	{
		// Make sure the user pressed the mouse down
		if (!Input.GetMouseButtonDown (0))
			return;

		Camera mainCamera = FindCamera();

		// We need to actually hit an object
		RaycastHit hit;
		if (!Physics.Raycast(mainCamera.ScreenPointToRay(Input.mousePosition), out hit, 100))
			return;
		// We need to hit a rigidbody that is not kinematic
		if (!hit.rigidbody || hit.rigidbody.isKinematic)
			return;

		if (!springJoint)
		{
			GameObject go = new GameObject("Rigidbody dragger");
			Rigidbody body = go.AddComponent<Rigidbody>();
			springJoint = go.AddComponent<SpringJoint>();
			body.isKinematic = true;
		}

		springJoint.transform.position = hit.point;
		if (attachToCenterOfMass)
		{
			Vector3 anchor = transform.TransformDirection(hit.rigidbody.centerOfMass) + hit.rigidbody.transform.position;
			anchor = springJoint.transform.InverseTransformPoint(anchor);
			springJoint.anchor = anchor;
		}
		else
		{
			springJoint.anchor = Vector3.zero;
		}

		springJoint.spring = spring;
		springJoint.damper = damper;
		springJoint.maxDistance = distance;
		springJoint.connectedBody = hit.rigidbody;

		StartCoroutine (DragObject (hit.distance));
	}

	IEnumerator DragObject (float distance)
	{
		float oldDrag = springJoint.connectedBody.linearDamping;
		float oldAngularDrag = springJoint.connectedBody.angularDamping;
		springJoint.connectedBody.linearDamping = drag;
		springJoint.connectedBody.angularDamping = angularDrag;
		Camera mainCamera = FindCamera();
		while (Input.GetMouseButton (0))
		{
			Ray ray = mainCamera.ScreenPointToRay (Input.mousePosition);
			springJoint.transform.position = ray.GetPoint(distance);
			yield return null;
		}
		if (springJoint.connectedBody)
		{
			springJoint.connectedBody.linearDamping = oldDrag;
			springJoint.connectedBody.angularDamping = oldAngularDrag;
			springJoint.connectedBody = null;
		}
	}

	Camera FindCamera ()
	{
		Camera ownCamera = GetComponent<Camera>();
		if (ownCamera)
			return ownCamera;
		else
			return Camera.main;
	}
}
