using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class VRController : MonoBehaviour
{
    public GameObject hand;
    private VRHand vrHand;
    public GameObject grabbedObject;
    public Quaternion handRotation;
    public Vector3 handPosition;

    void Start()
    {
        vrHand = hand.GetComponent<VRHand>();
    }

    void Update()
    {
        // Obtener posición y rotación de la mano derecha (aún válido en Unity moderno)
        handPosition = InputTracking.GetLocalPosition(XRNode.RightHand);
        handRotation = InputTracking.GetLocalRotation(XRNode.RightHand);

        hand.transform.position = handPosition;
        hand.transform.rotation = handRotation;

        // Ejemplo básico de detección (deberías actualizar a XRInput)
        if (Input.GetButton("XRI_Right_GripButton"))
        {
            Debug.Log("Grab");
            if (vrHand._triggered)
            {
                grabbedObject = vrHand._triggeredObject;
                grabbedObject.transform.position = handPosition;
                grabbedObject.transform.rotation = handRotation;
                grabbedObject.GetComponent<Rigidbody>().useGravity = false;
            }
        }
        else
        {
            if (grabbedObject != null)
                grabbedObject.GetComponent<Rigidbody>().useGravity = true;
        }
    }
}
