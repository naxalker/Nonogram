using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Saves are read synchronously by the game, so the platform has to be initialized before the first scene loads.
public class Bootstrap : MonoBehaviour
{
    private const string MENU_SCENE = "Menu";
    // Without a level binding the gameplay scene opens the first level, where the tutorial runs.
    private const string GAMEPLAY_SCENE = "Gameplay";

    private const int TWEENERS_CAPACITY = 2000;
    private const int SEQUENCES_CAPACITY = 500;

    private void Start()
    {
        // Big levels animate every cell at once.
        DOTween.SetTweensCapacity(TWEENERS_CAPACITY, SEQUENCES_CAPACITY);

        PlatformBridge.Service.Initialize(() =>
        {
            bool isNewPlayer = !PlatformBridge.Service.HasKey(SavesManager.GAME_DATA_KEY);
            string scene = isNewPlayer ? GAMEPLAY_SCENE : MENU_SCENE;

            SceneManager.LoadSceneAsync(scene).completed += _ => PlatformBridge.Service.GameReady();
        });
    }
}
