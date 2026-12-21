using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Zenject;

public class GameSceneLoader
{
    private readonly ZenjectSceneLoader _zenjectSceneLoader;

    private bool _skipNextInterstitial;

    public GameSceneLoader(
        ZenjectSceneLoader zenjectSceneLoader)
    {
        _zenjectSceneLoader = zenjectSceneLoader;
    }

    public void LoadLevel(int levelId)
        => LoadLevelAsync(levelId).Forget();

    public void LoadMainMenu()
        => LoadMainMenuAsync().Forget();

    // Used after the tutorial, so a new player's first transition is not an ad.
    public void SkipNextInterstitial()
        => _skipNextInterstitial = true;

    private bool ShouldShowInterstitial()
    {
        bool skip = _skipNextInterstitial;
        _skipNextInterstitial = false;

        return !skip && PlatformBridge.Service.IsInterstitialReady;
    }

    private async UniTask LoadLevelAsync(int levelId)
    {
        if (ShouldShowInterstitial())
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
        if (ShouldShowInterstitial())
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
