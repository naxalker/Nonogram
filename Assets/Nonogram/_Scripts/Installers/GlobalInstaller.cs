using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class GlobalInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        List<LevelConfig> allLevelConfigs = new List<LevelConfig>();

        allLevelConfigs
            .AddRange(
            Resources.LoadAll<LevelConfig>(
                "Configs/Level Configs/Easy")
            .OrderBy(config => config.LevelId));
        allLevelConfigs
            .AddRange(
            Resources.LoadAll<LevelConfig>(
                "Configs/Level Configs/Medium")
            .OrderBy(config => config.LevelId));
        allLevelConfigs
            .AddRange(
            Resources.LoadAll<LevelConfig>(
                "Configs/Level Configs/Hard")
            .OrderBy(config => config.LevelId));

#if UNITY_EDITOR
        Debug.Log($"Found {allLevelConfigs.Count} level configs");
#endif
        Container.BindInstance(allLevelConfigs.ToArray())
                 .AsSingle();
        Container.Bind<GameSceneLoader>().AsSingle();
        Container.BindInterfacesAndSelfTo<SavesManager>()
                 .AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<StatisticsManager>()
                 .AsSingle().NonLazy();

        SignalBusInstaller.Install(Container);
        Container.DeclareSignal<LevelVictorySignal>();
        Container.DeclareSignal<AttemptSpentSignal>();
        Container.DeclareSignal<ProgressResetSignal>();
    }
}