using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Platform : MonoBehaviour
{
    public PlatformPuzzle puzzle;

    // Called when another collider enters the platform's trigger collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if the item has an XR Grab Interactable Component
        if (other.GetComponent<XRGrabInteractable>() != null)
        {
            // Call the ItemPlaced function in the PlatformPuzzle script, passing the item and the platform
            puzzle.ItemPlaced(other.gameObject, gameObject);
        }
    }

    // Called when another collider exits the platform's trigger collider
    private void OnTriggerExit(Collider other)
    {
        // Check if the exiting collider has an XR Grab Interactable component
        if (other.GetComponent<XRGrabInteractable>() != null)
        {
            // Call the ItemRemoved function in the PlatformPuzzle script, passing the item and the platform
            puzzle.ItemRemoved(other.gameObject, gameObject);
        }
    }
}