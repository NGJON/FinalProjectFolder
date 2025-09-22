using UnityEngine;

public class UnlockChest : MonoBehaviour
{
    public GameObject chestLid; // Reference to the chest lid to open it
    public GameObject lockObject; // Reference to the lock to make it fall
    public float unlockAngle = -45f; // Angle to rotate the lid when unlocked
    public float fallSpeed = 5f; // Speed at which the lock falls
    public AudioClip unlockSound; // The sound to play when the chest unlocks

    private AudioSource audioSource; // AudioSource for playing sounds
    private bool isUnlocked = false;

    private void Start()
    {
        // Add or get an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is the key
        if (other.CompareTag("Key") && !isUnlocked)
        {
            isUnlocked = true;

            // Play the unlock sound
            if (unlockSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(unlockSound);
            }

            // Open the chest lid
            if (chestLid != null)
            {
                chestLid.transform.Rotate(Vector3.right, unlockAngle);
            }

            // Make the lock fall
            if (lockObject != null)
            {
                Rigidbody rb = lockObject.AddComponent<Rigidbody>();
                rb.useGravity = true;
                rb.AddForce(Vector3.down * fallSpeed, ForceMode.Impulse);
            }
        }
    }
}
