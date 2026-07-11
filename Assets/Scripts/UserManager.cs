using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class UserManager : MonoBehaviour
{
    private string currentPath => Application.persistentDataPath + "/playerScoreData.json";
    [SerializeField] private PlayerData currentPlayerData;
    private UIHandler handler;

    void Start()
    {
        LoadCurrentData();
    }

    /// <summary>
    /// Writing Data about curent player data for leafer board into disk 
    /// </summary>
    public void SaveCurrentData()
    {
        if (string.IsNullOrEmpty(currentPlayerData.Login))
        {
            return;
        }
        // Saving single current player Data
        string jsonData = JsonUtility.ToJson(currentPlayerData);
        File.WriteAllText(currentPath, jsonData);
        Debug.Log("playerData data saved");
    }
    /// <summary>
    /// Loading player data from disk, otherwise creating new one
    /// </summary>
    private void LoadCurrentData()
    {
        try
        {
            //Load data with path
            string loadedData = File.ReadAllText(currentPath);
            currentPlayerData = new PlayerData();
            JsonUtility.FromJsonOverwrite(loadedData, currentPlayerData);
            Debug.Log("playerData data loaded");
        }
        catch
        {
            // creating new instance of player data
            PushUsernameSettingRequest();
        }
    }
    // Enable Input Field
    private void PushUsernameSettingRequest()
    {
        if (handler == null)
        {
            try
            {
                handler = FindFirstObjectByType<UIHandler>();
                handler.AuthenticatePlayerData();
            }
            catch { Debug.LogWarning("Setter cannot be found in this scene"); }
        }
        else handler.AuthenticatePlayerData();
    }
    public PlayerData GetPlayerInfo()
    {
        if (currentPlayerData.Login != null) return currentPlayerData;
        else return new PlayerData() { 
        Login = "Exeption",
        UserName = null
        };
    }
}
