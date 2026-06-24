using UnityEngine;
using Zenject;

public class GameBootstrapper : MonoBehaviour
{
    [Inject] private ISoundController _soundController;
    [Inject] private IInputService _inputService;
    [Inject] private ISaveSystem _saveSystem;

    void Start()
    {
        if (_soundController != null)
        {
            Debug.Log("Zenject работает! Сервисы получены через DI");
            _soundController.PlaySound("theme");
            _saveSystem.Save("lastSession", 1);
        }
        else
        {
            Debug.LogWarning("Сервисы не инжектированы!");
        }
    }
}