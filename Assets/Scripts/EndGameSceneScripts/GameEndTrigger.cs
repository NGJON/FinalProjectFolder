using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndTrigger : MonoBehaviour
{
    // This script show allow the player to interact with the end game screen without being affected by physics
    public string EndGameSceneName = "GameEnd";
    public string currentGameSceneName = "GameScene";
    public string persistentCoreSceneName = "CoreScene";
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered the game end area!");
            SceneManager.LoadScene(persistentCoreSceneName, LoadSceneMode.Additive);
            SceneManager.LoadScene(EndGameSceneName, LoadSceneMode.Additive);
            SceneManager.UnloadSceneAsync(currentGameSceneName);
        }
    }
}