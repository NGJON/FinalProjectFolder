using System.Collections;
using UnityEngine;

public class CoffinRise : MonoBehaviour
{
    // The position the coffin should rise to
    public Transform targetPosition;
    // Speed at which the coffin rises
    public float riseSpeed = 2f; 
    public GameObject lid;

    public ObjectVisibility objectVisibility;
    // A small delay before the object appears and is affected by physics
    public float delay = 3.5f;

    private void Start()
    {

        // Ensure the lid's Rigidbody starts as kinematic
        if (lid != null)
        {
            Rigidbody lidRb = lid.GetComponent<Rigidbody>();
            if (lidRb != null)
            {
                // Prevent it from falling prematurely
                lidRb.isKinematic = true; 
                Debug.Log("Lid Rigidbody set to kinematic at start.");
            }
            else
            {
                Debug.LogError("No Rigidbody found on the lid!");
            }
        }
        else
        {
            Debug.LogError("No lid assigned in CoffinRise script!");
        }
    }

    public void StartRising()
    {
        Debug.Log("Coffin is starting to rise.");
        StartCoroutine(Rise());
    }

    private IEnumerator Rise()
    {
        while (Vector3.Distance(transform.position, targetPosition.position) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition.position, riseSpeed * Time.deltaTime);
            yield return null;
        }
        // Snap to the final position
        transform.position = targetPosition.position; 
        Debug.Log("Coffin reached the target position.");

        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Call MakeVisible() on the ObjectVisibility script
        objectVisibility.MakeVisible();

        // Enable gravity and disable kinematic on the lid
        if (lid != null)
        {
            Rigidbody lidRb = lid.GetComponent<Rigidbody>();
            if (lidRb != null)
            {
                // Enable gravity and allow physics to act on the lid
                Debug.Log($"Lid Rigidbody state before non-kinematic: Kinematic={lidRb.isKinematic}, Gravity={lidRb.useGravity}");
                lidRb.isKinematic = false; 
                lidRb.useGravity = true;   
                Debug.Log($"Lid Rigidbody state after non-kinematic: Kinematic={lidRb.isKinematic}, Gravity={lidRb.useGravity}");
            }
        }
    }
}
