using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class CongratulatoryRigSetup : MonoBehaviour
{
    public Transform playerStartPosition;
    public InputActionReference moveAction; 
    public InputActionReference turnAction; 
    public InputActionReference snapTurnAction; 

    void Start()
    {
        GameObject cameraOffset = GameObject.Find("Camera Offset");
        if (cameraOffset != null)
        {
            cameraOffset.transform.position = playerStartPosition.position;
            cameraOffset.transform.rotation = playerStartPosition.rotation;
        }
        else
        {
            Debug.LogError("Camera Offset not found in PersistentCore scene!");
        }

        DisablePlayerMovement();

        // Get XR Ray Interactors
        XRRayInteractor leftInteractor = GameObject.Find("LeftHand Controller").GetComponent<XRRayInteractor>();
        XRRayInteractor rightInteractor = GameObject.Find("RightHand Controller").GetComponent<XRRayInteractor>();

        // Increase Raycast Distance
        if (leftInteractor != null)
        {
            leftInteractor.maxRaycastDistance = 5f; 
        }
        if (rightInteractor != null)
        {
            rightInteractor.maxRaycastDistance = 5f; 
        }
    }

    private void DisablePlayerMovement()
    {
        GameObject cameraOffset = GameObject.Find("Camera Offset");
        if (cameraOffset != null)
        {
            CharacterController cc = cameraOffset.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
            }
        }
        //Disable the input actions so player cannot turn or move.
        moveAction.action.Disable();
        turnAction.action.Disable();
        snapTurnAction.action.Disable();
    }
}