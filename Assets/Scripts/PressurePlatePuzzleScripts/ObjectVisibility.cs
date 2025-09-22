// This script controls the visibility of a GameObject, specifically one of the shape puzzle objects used to solve the shape puzzle in the stonemaze room, as well as its Rigidbody and Collider components.
// The aim is to have the object to appear in the coffin after it's asscent through the ground

using UnityEngine;

public class ObjectVisibility : MonoBehaviour
{
    public GameObject objectToAppear;
    public bool isVisible = false;

    // Private variables to store references to the Rigidbody and Collider.
    private Rigidbody objectRigidbody;
    private Collider objectCollider;

    void Start()
    {
        // Set the initial visibility of the object.
        objectToAppear.SetActive(isVisible);

        // References to the Rigidbody and Collider components.
        objectRigidbody = objectToAppear.GetComponent<Rigidbody>();
        objectCollider = objectToAppear.GetComponent<Collider>();

        // Disable the Rigidbody and Collider initially.
        if (objectRigidbody != null)
        {
            objectRigidbody.isKinematic = true; 
            objectRigidbody.useGravity = false; 
        }
        if (objectCollider != null)
        {
            objectCollider.enabled = false; 
        }
    }

    // Function to make the object visible and enable its Rigidbody and Collider.
    public void MakeVisible()
    {
        isVisible = true;
        objectToAppear.SetActive(isVisible);

        // Enable the Rigidbody and Collider when the object appears.
        if (objectRigidbody != null)
        {
            objectRigidbody.isKinematic = false; 
            objectRigidbody.useGravity = true;
        }
        if (objectCollider != null)
        {
            objectCollider.enabled = true; 
        }
    }
}