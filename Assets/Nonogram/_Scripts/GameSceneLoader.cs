using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Zenject;

public class GameSceneLoader
{
    private readonly ZenjectSceneLoader _zenjectSceneLoader;

    public GameSceneLoader(
        ZenjectSceneLoader zenjectSceneLoader)
    {
        _zenjectSceneLoader = zenjectSceneLoader;
    }

    public void LoadLevel(int levelId)
        => LoadLevelAsync(levelId).Forget();

    public void LoadMainMenu()
        => LoadMainMenuAsync().Forget();

    private async UniTask LoadLevelAsync(int levelId)
    {
        if (PlatformBridge.Service.IsInterstitialReady)
        {
            PlatformBridge.Service.ShowInterstitial();
        }
        else
        {
            FadeImage fadeImage
                = UnityEngine.Object.FindFirstObjectByType<FadeImage>();
            await fadeImage.Show();
        }

        await _zenjectSceneLoader.LoadSceneAsync(
            "Gameplay",
            LoadSceneMode.Single,
            extraBindings:
                container =>
                    container.Bind<int>()
                             .FromInstance(levelId)
                             .AsSingle()
        ).ToUniTask();
    }

    private async UniTask LoadMainMenuAsync()
    {
        if (PlatformBridge.Service.IsInterstitialReady)
        {
            PlatformBridge.Service.ShowInterstitial();
        }
        else
        {
            FadeImage fadeImage
                = UnityEngine.Object.FindFirstObjectByType<FadeImage>();
            await fadeImage.Show();
        }

        await _zenjectSceneLoader
            .LoadSceneAsync("Menu", LoadSceneMode.Single).ToUniTask();
    }
}
