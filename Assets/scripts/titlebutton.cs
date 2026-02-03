using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenButton : MonoBehaviour
{
    // Name of the scene to load
    public string sceneToLoad = "Game"; // replace with your main game scene name

    // This function should be linked to the Button's OnClick
    public void OnButtonClick()
    {   
        
        SceneManager.LoadScene(sceneToLoad);
    }
}
