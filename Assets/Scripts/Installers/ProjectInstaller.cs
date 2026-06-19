using Zenject;

public class ProjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<SoundController>().AsSingle().NonLazy();
        Container.Bind<InputService>().AsSingle().NonLazy();
        Container.Bind<SaveSystem>().AsSingle().NonLazy();
    }
}