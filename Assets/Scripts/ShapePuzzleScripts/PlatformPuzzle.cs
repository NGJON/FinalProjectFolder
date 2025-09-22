using UnityEngine;
using System.Collections;

public class PlatformPuzzle : MonoBehaviour
{
    // Variables to assign the platform GameObjects in the Inspector
    public GameObject platform1;
    public GameObject platform2;
    public GameObject platform3;
    public GameObject platform4;

    // Variables to store the required item names for each platform
    public string requiredItem1 = "ItemA";
    public string requiredItem2 = "ItemB";
    public string requiredItem3 = "ItemC";
    public string requiredItem4 = "ItemD";

    // Variables to track the placed items on each platform
    private GameObject placedItem1;
    private GameObject placedItem2;
    private GameObject placedItem3;
    private GameObject placedItem4;

    public GameObject door;
    public Animator doorAnimator;

    // Variables for pressure plate movement and sound, Similiar to The movement i used in PressuePlate.cs
    // Distance the plates move down
    public float moveDistance = 0.2f;
    // Speed at which the plates move
    public float moveSpeed = 2f;

    // Sound to of the pressure plate moving when puzzle is complete
    public AudioClip activationSound;

    // Sound to play after the pressure plates move to signify the puzzle is complete
    public AudioClip completionSound;

    // Audio sources for each platform so that the sound plays each time a platform drops
    private AudioSource audioSource1;
    private AudioSource audioSource2;
    private AudioSource audioSource3;
    private AudioSource audioSource4;

    // Door opening trigger
    public string openDoorTrigger = "Open"; 

    private void Start()
    {
        if (door != null)
        {
            doorAnimator = door.GetComponent<Animator>();
        }

        // Add AudioSource components to each platform
        audioSource1 = platform1.AddComponent<AudioSource>();
        audioSource2 = platform2.AddComponent<AudioSource>();
        audioSource3 = platform3.AddComponent<AudioSource>();
        audioSource4 = platform4.AddComponent<AudioSource>();
    }

    // This happens when an item is put on one of the platforms
    public void ItemPlaced(GameObject item, GameObject platform)
    {
        // Check which platform the item was placed on and update the corresponding placedItem variable
        if (platform == platform1)
        {
            placedItem1 = item;
        }
        else if (platform == platform2)
        {
            placedItem2 = item;
        }
        else if (platform == platform3)
        {
            placedItem3 = item;
        }
        else if (platform == platform4)
        {
            placedItem4 = item;
        }

        // Check if all required items are placed on the correct platforms
        CheckPuzzleCompletion();
    }

    // This happens when an item is removed from a platform
    public void ItemRemoved(GameObject item, GameObject platform)
    {
        // Check which platform the item was removed from and clear the corresponding placedItem variable
        if (platform == platform1 && placedItem1 == item)
        {
            placedItem1 = null;
        }
        else if (platform == platform2 && placedItem2 == item)
        {
            placedItem2 = null;
        }
        else if (platform == platform3 && placedItem3 == item)
        {
            placedItem3 = null;
        }
        else if (platform == platform4 && placedItem4 == item)
        {
            placedItem4 = null;
        }
    }

    // Checks if the puzzle is completed by verifying if all required items are placed correctly
    private void CheckPuzzleCompletion()
    {
        // Check if all platforms have items placed on them
        if (placedItem1 != null && placedItem2 != null && placedItem3 != null && placedItem4 != null)
        {
            // Check if the placed items match the required items for each platform
            if (placedItem1.name == requiredItem1 && placedItem2.name == requiredItem2 && placedItem3.name == requiredItem3 && placedItem4.name == requiredItem4)
            {
                // Debug log to confirm puzzle completion and if so open the EscapeDoor
                Debug.Log("Puzzle Completed!");
                //Start the puzzle complete sequence (the movement and sounds and door opening)
                StartCoroutine(CompletePuzzleSequence());
            }
        }
    }

    private IEnumerator CompletePuzzleSequence()
    {
        // Move the platforms down and play sounds individually
        yield return StartCoroutine(MovePlatformDown(platform1, audioSource1));
        yield return StartCoroutine(MovePlatformDown(platform2, audioSource2));
        yield return StartCoroutine(MovePlatformDown(platform3, audioSource3));
        yield return StartCoroutine(MovePlatformDown(platform4, audioSource4));

        // Wait for a short delay before playing the completion sound
        yield return new WaitForSeconds(1f);

        // Play the completion sound.
        PlaySound(completionSound);

        // Open the door
        OpenDoor();
    }

    private IEnumerator MovePlatformDown(GameObject platform, AudioSource audioSource)
    {
        Vector3 initialPosition = platform.transform.position;
        Vector3 targetPosition = initialPosition - new Vector3(0, moveDistance, 0);

        // Play the activation sound on the platform's AudioSource
        audioSource.clip = activationSound;
        audioSource.loop = true; 
        audioSource.Play();

        while (Vector3.Distance(platform.transform.position, targetPosition) > 0.01f)
        {
            platform.transform.position = Vector3.Lerp(platform.transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
        // Ensure it snaps to the exact position
        platform.transform.position = targetPosition; 

        // Stop the sound when the platform is fully lowered
        audioSource.Stop();
    }

    // This will be used to play the completion sound after all 4 platforms has descened (after the delay of 1 second that i put in the previous function)
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource1 != null)
        {
            audioSource1.PlayOneShot(clip);
        }
    }

    // Opens the door by triggering the door opening animation
    private void OpenDoor()
    {
        // This checks if the animator exists and if so activates the animation associated (in this case "EscapeDoorOpen" ) which opens the door -90 degrees 
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openDoorTrigger);
        }
    }
}

