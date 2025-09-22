using UnityEngine;
using TMPro;
using System.Collections;


public class StatuePuzzleManager : MonoBehaviour 
{
    // Statue numbers that i will assign in the inspector
    public Transform statue1;
    public Transform statue2;
    public Transform statue3;
    public Transform statue4;
    public AudioSource puzzleSolvedSound;

    // Door in the house to be opened
    public Transform door; 
    public float doorOpenAngle = 90f;
    public float doorSpeed = 2f;
    //Success messages
    public TMP_Text messageText;

    // Stop the possibility of multiple triggers
    private bool puzzleSolved = false;

    void Update()
    {
        CheckPuzzleCompletion();
    }

    private void CheckPuzzleCompletion()
    {
        // Define correct solution rotations
        float correctRot1 = 180f;
        float correctRot2 = 270f;
        float correctRot3 = 0f;
        float correctRot4 = 90f;

        // Get current Y rotations
        float currentRot1 = Mathf.Round(statue1.eulerAngles.y);
        float currentRot2 = Mathf.Round(statue2.eulerAngles.y);
        float currentRot3 = Mathf.Round(statue3.eulerAngles.y);
        float currentRot4 = Mathf.Round(statue4.eulerAngles.y);

        // Check current vs correct
        if (!puzzleSolved &&
            currentRot1 == correctRot1 &&
            currentRot2 == correctRot2 &&
            currentRot3 == correctRot3 &&
            currentRot4 == correctRot4)
        {
            PuzzleCompleted();
        }
    }

    private void PuzzleCompleted()
    {
        // Puzzle can only be solved once
        puzzleSolved = true;
        Debug.Log("Statue Puzzle Solved!");

        if (puzzleSolvedSound != null)
        {
            puzzleSolvedSound.Play();
        }
        //  Open the door
        if (door != null)
        {
            StartCoroutine(OpenDoor());
        }

        //  Show message to the player
        if (messageText != null)
        {
            StartCoroutine(ShowMessage("A door has been opened somewhere", 6f));
        }
    }
    private IEnumerator OpenDoor()
    {
        float startRotation = door.eulerAngles.y;
        float targetRotation = startRotation + doorOpenAngle; 
        float elapsedTime = 0f;

        //Opens the door over 1 second
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime * doorSpeed;
            float currentYRotation = Mathf.Lerp(startRotation, targetRotation, elapsedTime);
            door.rotation = Quaternion.Euler(0, currentYRotation, 0);
            yield return null;
        }

        door.rotation = Quaternion.Euler(0, targetRotation, 0); 
    }

    private IEnumerator ShowMessage(string message, float duration)
    {
        messageText.text = message;


 
            messageText.text = message;
            messageText.gameObject.SetActive(true); 

            Debug.Log("Text should now be visible!");

            yield return new WaitForSeconds(duration);

            messageText.gameObject.SetActive(false); //  Hide after duration
            Debug.Log("Text is now hidden!");
       
    }
}
