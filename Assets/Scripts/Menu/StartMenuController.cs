using UnityEngine;

public class StartMenuController : MonoBehaviour
{
   
    public void StartGame()
    {
        // Load the main game scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }


}
