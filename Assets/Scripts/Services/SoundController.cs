public class SoundController : ISoundController
{
    public void PlaySound(string soundName)
    {
        UnityEngine.Debug.Log("Playing sound: " + soundName);
    }

    public void StopSound()
    {
        UnityEngine.Debug.Log("Sound stopped");
    }
}