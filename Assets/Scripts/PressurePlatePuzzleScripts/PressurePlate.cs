using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    // Variables for the two correct object i will use for the puzzle
    public GameObject correctObject1;
    public GameObject correctObject2;

    // Variables for pressure plate movement and sound, Similiar to The movement i used in PressuePlate.cs
    // Distance the plates move down
    public float moveDistance = 0.2f;
    // Speed at which the plates move
    public float moveSpeed = 2f;

    // Sound to of the pressure plate moving when puzzle is complete
    public AudioClip activationSound;

    private AudioSource audioSource;

    // Starting position of the plate
    private Vector3 initialPosition;
    // Whether the plate is fully activated
    private bool isActivated = false;
    // Whether the plate has already moved down
    private bool hasMovedDown = false;

    // List to track objects on the plate
    private List<GameObject> objectsOnPlate = new List<GameObject>();

    // Reference to the CoffinRise script for when we make it rise
    public CoffinRise coffin;

    private void Start()
    {
        // Record the initial position of the plate
        initialPosition = transform.position;

        // Get or add an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Add the object to the list if it's not already there
        if (!objectsOnPlate.Contains(other.gameObject))
        {
            objectsOnPlate.Add(other.gameObject);
            Debug.Log($"Object added to plate: {other.gameObject.name}");
        }

        // Check if the plate should activate
        CheckPlateState();
    }

    private void OnTriggerExit(Collider other)
    {
        // Remove the object from the list if it's on the plate
        if (objectsOnPlate.Contains(other.gameObject))
        {
            objectsOnPlate.Remove(other.gameObject);
            Debug.Log($"Object removed from plate: {other.gameObject.name}");
        }

        // Check if the plate should deactivate
        CheckPlateState();
    }

    private void CheckPlateState()
    {
        // Check if there are exactly two objects on the plate and they match the correct objects
        if (objectsOnPlate.Count == 2 &&
            objectsOnPlate.Contains(correctObject1) &&
            objectsOnPlate.Contains(correctObject2))
        {
            // Check if the plate is not already activated
            if (!isActivated)
            {
                Debug.Log("Both correct objects are on the plate! Activating...");
                isActivated = true;

                // Start the coroutine to move the plate down
                StartCoroutine(MovePlateDown());

                // Play the activation sound (plate sliding noise)
                PlaySound(activationSound);

                // Trigger the coffin to rise
                coffin.StartRising();
            }
        }
    }

    private IEnumerator MovePlateDown()
    {
        // Mark that the plate has moved down
        hasMovedDown = true;
        // Calculate the target position for the plate to move down to
        Vector3 targetPosition = initialPosition - new Vector3(0, moveDistance, 0);

        // Smoothly move the plate down over time
        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        // Ensure the plate snaps to the exact target position
        transform.position = targetPosition;
    }

    private void PlaySound(AudioClip clip)
    {
        // Checking for the audio source 
        if (clip != null && audioSource != null)
        {
            // Play the audio clip once
            audioSource.PlayOneShot(clip);
        }
    }
}