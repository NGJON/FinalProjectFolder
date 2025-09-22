using UnityEngine;
using System.Collections;

public class LionInteract : MonoBehaviour
{
    // Prevents multiple rotations at the same time from the user 
    private bool isRotating = false;
    // Amount to rotate each time
    private float rotationAngle = 90f;
    // Speed of rotation
    private float rotationSpeed = 2f;
    // Statue Moving audio 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); 
    }

    public void RotateLion()
    {
        if (!isRotating)
        {  
            //  Play the sound before rotation
            if (audioSource != null) 
            {
                audioSource.Play();
            }
            StartCoroutine(RotateOverTime(rotationAngle));
        }
    }

    private IEnumerator RotateOverTime(float angle)
    {
        isRotating = true;
        // Calculate new rotation target based on the current loaction + the angle ammount
        float targetRotation = transform.eulerAngles.y + angle; 
        float startRotation = transform.eulerAngles.y;
        float elapsedTime = 0f;

        // Gradually rotate over 1 second
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime * rotationSpeed;
            float currentYRotation = Mathf.Lerp(startRotation, targetRotation, elapsedTime);
            transform.rotation = Quaternion.Euler(0, currentYRotation, 0);
            yield return null;
        }

        // Snap to exact rotation
        transform.rotation = Quaternion.Euler(0, targetRotation, 0); 
        isRotating = false; 
    }
}
