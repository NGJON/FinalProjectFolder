using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class RestartGame : MonoBehaviour
{
    public InputActionReference moveAction;
    public InputActionReference turnAction;
    public InputActionReference snapTurnAction;

    public void Restart()
    {
        Debug.Log("Restart button clicked");
        Debug.Log("Loading scene 0");

        try
        {
            SceneManager.LoadScene(0);
            Debug.Log("Scene 0 loaded successfully");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error loading scene 0: " + ex.Message);
        }

        moveAction.action.Enable();
        turnAction.action.Enable();
        snapTurnAction.action.Enable();

        Debug.Log("Move action enabled");
        Debug.Log("Turn action enabled");
        Debug.Log("Snap turn action enabled");
    }
}