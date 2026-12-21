using UnityEngine;
using UnityEngine.SceneManagement;

// Saves are read synchronously by the game, so the platform has to be initialized before the menu loads.
public class Bootstrap : MonoBehaviour
{
    private const string MENU_SCENE = "Menu";

    private void Start()
    {
        PlatformBridge.Service.Initialize(() =>
            SceneManager.LoadSceneAsync(MENU_SCENE).completed += _ => PlatformBridge.Service.GameReady());
    }
}
