using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class UserManager : MonoBehaviour
{

    //lazy singleton
    public static UserManager Instance
    {
        get
        {
            if (subinstance == null)
            {
                subinstance = FindFirstObjectByType<UserManager>();
                return subinstance;
            }
            return subinstance;
        }
    }
    private static UserManager subinstance;

    [Header("User Data")]
    private string currentPath => Application.persistentDataPath + "/playerScoreData.json";
    [SerializeField] private PlayerData currentPlayerData;
    private UIHandler handler;

    private void Awake()
    {
        if (subinstance != null || subinstance == this)
        {
            Destroy(this);
            return;
        }
        else
        {
            subinstance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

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
            currentPlayerData = JsonUtility.FromJson<PlayerData>(loadedData);
            Debug.Log("playerData data loaded: " + "userName - " + currentPlayerData.UserName + " login - " + currentPlayerData.Login);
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
                handler.PushAuthenticatePlayerData();
            }
            catch { Debug.LogWarning("Setter cannot be found in this scene"); }
        }
        else handler.PushAuthenticatePlayerData();
    }

    public void CreateNewUserInstance(PlayerData playerData)
    {
        currentPlayerData.Login = KeyHolder.DataHasher(playerData.Login);
        currentPlayerData.UserName = playerData.UserName;
        SaveCurrentData();
    }
    //returns user Data
    public PlayerData GetPlayerInfo()
    {
        if (currentPlayerData.Login != null) return currentPlayerData;
        else return new PlayerData() { 
        Login = "Exeption",
        UserName = null
        };
    }
}
