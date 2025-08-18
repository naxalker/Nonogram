using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [Header("Grid Manager References")]
    [SerializeField] private GridRenderer _gridRenderer;

    [Header("Interaction Handler References")]
    [SerializeField] private InteractionTypeButton _interactionTypeButton;

    [Header("Level Manager References")]
    [SerializeField] private GameOverPanel _gameOverPanel;
    [SerializeField] private PausePanel _pausePanel;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<InputManager>().AsSingle();

        Container.BindInterfacesAndSelfTo<LevelManager>().AsSingle().WithArguments(_gameOverPanel, _pausePanel).NonLazy();
        Container.BindInterfacesAndSelfTo<GridManager>().AsSingle().WithArguments(_gridRenderer);
        Container.BindInterfacesAndSelfTo<CluesManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<AttemptsManager>().AsSingle();
        Container.BindInterfacesAndSelfTo<InteractionHandler>().AsSingle().WithArguments(_interactionTypeButton);

        Container.BindExecutionOrder<LevelManager>(100);
    }
}