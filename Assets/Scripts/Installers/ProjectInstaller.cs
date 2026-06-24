using Zenject;

public class ProjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<ISoundController>().To<SoundController>().AsSingle().NonLazy();
        Container.Bind<IInputService>().To<InputService>().AsSingle().NonLazy();
        Container.Bind<ISaveSystem>().To<SaveSystem>().AsSingle().NonLazy();
    }
}