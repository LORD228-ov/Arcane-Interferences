using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    [Header("UI Fields")]

    [Header("Server & Lobby Handle")]
    [SerializeField] private TMP_InputField lobbyCodeEV;
    [SerializeField] private TMP_InputField lobbynameEV;
    [SerializeField] private TMP_InputField usernameEV;
    [SerializeField] private TMP_InputField userloginEV;
    [SerializeField] private TMP_Dropdown privacyDropDown;
    [SerializeField] private TextMeshProUGUI activeLobbyMembers;
    [SerializeField] private TextMeshProUGUI activeLobbyName;
    [SerializeField] private TextMeshProUGUI activeLobbyCode;

    [Header("Additional Tools")]
    [SerializeField] private TMP_InputField relayCodeEV;

    [Header("Canvas")]
    [SerializeField] private GameObject authentificationCanvas;
    [SerializeField] private GameObject lobbyCanvas;
    [SerializeField] private GameObject activeLobby;

    [Header("Logic")]
    public static UIHandler Instance { get; private set; }
    [SerializeField] private Animator animator;

    [Header("Triggers")]
    private string toBase = "ToBase";
    private string toLobbyCreation = "ToLobbyConfig";

    private void Awake()
    {
        Instance = this;
    }

    public void JoinLobbyCodeTool()
    {
        if (string.IsNullOrEmpty(lobbyCodeEV.text)) return;
        TestLobby.Instance.JoinLobbyByCode(lobbyCodeEV.text);
    }
    public void CreateLobbyPrivacy()
    {
        if (string.IsNullOrEmpty(lobbynameEV.text)) return;
        bool priv;
        Debug.Log(privacyDropDown.options[privacyDropDown.value].text);
        if (privacyDropDown.options[privacyDropDown.value].text == "Private") priv = true;
        else priv = false;
        TestLobby.Instance.CreateLobby(priv, lobbynameEV.text);
    }

    public void UpdateActiveLobbyPlayers(int amountLobbyPlayers, string lobbyName)
    {
        activeLobbyMembers.text = amountLobbyPlayers.ToString();
        activeLobbyName.text = lobbyName.ToString();
    }

    public void SetLobbyCode(string code)
    {
        activeLobbyCode.text = code;
    }

    //public async Task HostRelayServer()
    //{
    //   await RelayServerManager.Instance.CreateRelay();
    //}

    public void HostRelayServer()
    {
        TestLobby.Instance.StartGame();
    }

    public void ConnectRelayServer()
    {
        if (string.IsNullOrEmpty(relayCodeEV.text)) return;
        RelayServerManager.Instance.JoinRelay(relayCodeEV.text);
    }

    public void PushAuthenticatePlayerData()
    {
        authentificationCanvas.SetActive(true);
        lobbyCanvas.SetActive(false);
    }

    public void CompleteAuthenticatePlayerData()
    {
        authentificationCanvas.SetActive(false);
        lobbyCanvas.SetActive(true);
    }

    public void UserLogin()
    {
        if (string.IsNullOrEmpty(userloginEV.text)) return;
        if (string.IsNullOrEmpty(usernameEV.text)) return;
        PlayerData player = new PlayerData() {Login = userloginEV.text, UserName = usernameEV.text};
        UserManager.Instance.CreateNewUserInstance(player);
        CompleteAuthenticatePlayerData();
    }
    //Lobby Animations
    public void ToLobbyCreation()
    {
        animator.SetTrigger(toLobbyCreation);
    }

    public void ToBase()
    {
        animator.SetTrigger(toBase);
    }

    public void ToActiveLobby()
    {
        lobbyCanvas.SetActive(false);
        activeLobby.SetActive(true);
    }
}
