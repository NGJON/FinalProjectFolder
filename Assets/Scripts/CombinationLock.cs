using UnityEngine;

public class CombinationLock : MonoBehaviour
{
    // Sound for incorrect combinations
    public AudioClip wrongCodeSound;
    // Sound for unlocking the chest
    public AudioClip unlockSound; 
    private AudioSource audioSource;

    // The lock to remove or make fall
    public GameObject lockObject; 

    public GameObject chestLid; 
    public float unlockLidAngle = -45f;

    // The correct combination in the game is 6987
    public string correctCombination = "1234"; 
    private string enteredCombination = ""; 

    private bool isUnlocked = false;

    private void Start()
    {
        // Get or add an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource not found, adding a new one.");
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void OnButtonPress(string input)
    {


        if (isUnlocked)
        {
            return;
        }

        // Append the button input to the entered combination
        enteredCombination += input;

        // Check if the combination is complete
        if (enteredCombination.Length >= correctCombination.Length)
        {
            if (enteredCombination == correctCombination)
            {
                UnlockChest();
            }
            else
            {
                ResetCombination();
            }
        }
    }

    public void UnlockChest()
    {
        if (isUnlocked) return;

        isUnlocked = true;

        // Play the unlock sound
        if (unlockSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(unlockSound);
        }

        if (lockObject != null)
        {
            Rigidbody rb = lockObject.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = lockObject.AddComponent<Rigidbody>();
            }

            rb.useGravity = true;
            rb.isKinematic = false;

            // Ensure physics does not break grabbing mechanics, i found a bug where player can no longer pick items up
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        // Ensure XR Grab system remains active
        var grabbables = FindObjectsOfType<UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable>();
        foreach (var grab in grabbables)
        {
            grab.enabled = true; // Re-enable grab interactions if they break for some reason
        }

        // Open the chest lid
        if (chestLid != null)
        {
            chestLid.transform.Rotate(Vector3.right, unlockLidAngle);
        }

        Debug.Log("Chest Unlocked!");
    }

    public void ResetCombination()
    {
        Debug.Log("ResetCombination called!");

        // Play the wrong code sound
        if (wrongCodeSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(wrongCodeSound);
        }

        // Clear the entered combination
        enteredCombination = "";

        Debug.Log("Incorrect Combination. Try again.");
    }
}
