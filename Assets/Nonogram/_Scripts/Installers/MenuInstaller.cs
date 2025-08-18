using UnityEngine;
using UnityEngine.Audio;
using Zenject;

public class MenuInstaller : MonoInstaller
{
    [Header("Settings Manager")]
    [SerializeField] private AudioMixer _audioMixer;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<SettingsManager>()
            .AsSingle()
            .WithArguments(_audioMixer);
    }
}