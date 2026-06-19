public class SaveSystem
{
    public void Save(string key, int value)
    {
        UnityEngine.PlayerPrefs.SetInt(key, value);
        UnityEngine.Debug.Log("Saved: " + key + " = " + value);
    }

    public int Load(string key)
    {
        return UnityEngine.PlayerPrefs.GetInt(key, 0);
    }
}