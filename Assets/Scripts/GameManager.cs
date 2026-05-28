using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindFirstObjectByType<GameManager>();
            return _instance;
        }
    }
    private static GameManager _instance;

    [Header("NetWork References")]
    [SerializeField] UnityTransport netcodeTransport;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton == null) return;

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
    }

    public async void StartHostRelay()
    {
        await UnityServices.InitializeAsync();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();

        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(3);
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        Debug.Log("Join Code: " + joinCode);

        var serverData = new RelayServerData(
            allocation.RelayServer.IpV4,
            (ushort)allocation.RelayServer.Port,
            allocation.AllocationIdBytes,
            allocation.ConnectionData,
            allocation.ConnectionData,
            allocation.Key,
            true // isSecure (DTLS)
        );

        netcodeTransport.SetRelayServerData(serverData);

        NetworkManager.Singleton.StartHost();
    }
    public async void StartClientRelay(string joinCode)
    {
        Debug.Log(joinCode + " was entered");
        await UnityServices.InitializeAsync();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();

        JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

        var serverData = new RelayServerData(
            joinAllocation.RelayServer.IpV4,
            (ushort)joinAllocation.RelayServer.Port,
            joinAllocation.AllocationIdBytes,
            joinAllocation.ConnectionData,
            joinAllocation.HostConnectionData,
            joinAllocation.Key,
            true
        );

        netcodeTransport.SetRelayServerData(serverData);

        NetworkManager.Singleton.StartClient();
    }

    //public async void StartHostRelay()
    //{
    //    await UnityServices.InitializeAsync();

    //    if (!AuthenticationService.Instance.IsSignedIn)
    //        await AuthenticationService.Instance.SignInAnonymouslyAsync();

    //    Allocation allocation = await RelayService.Instance.CreateAllocationAsync(3);
    //    string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

    //    Debug.Log("Join Code: " + joinCode);

    //    netcodeTransport.SetRelayServerData(new RelayServerData(allocation, "dtls"));

    //    NetworkManager.Singleton.StartHost();
    //}

    //public async void StartClientRelay(string joinCode)
    //{
    //    await UnityServices.InitializeAsync();

    //    if (!AuthenticationService.Instance.IsSignedIn)
    //        await AuthenticationService.Instance.SignInAnonymouslyAsync();

    //    JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

    //    netcodeTransport.SetRelayServerData(new RelayServerData(joinAllocation, "dtls"));

    //    NetworkManager.Singleton.StartClient();
    //}

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"Client connected: {clientId}");

        if (NetworkManager.Singleton.IsServer)
        {
            Debug.Log("Client joined to host session");
        }
    }

    private void OnClientDisconnected(ulong clientId)
    {
        Debug.Log($"Client disconnected: {clientId}");
    }
}
