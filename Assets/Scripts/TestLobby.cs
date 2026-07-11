using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using static UnityEngine.LowLevelPhysics2D.PhysicsLayers;

public class TestLobby : MonoBehaviour
{
    //Lazy singleton
    public static TestLobby Instance{
        
        get {
            if (subsidiaryInstance == null) subsidiaryInstance = FindAnyObjectByType<TestLobby>(); 
            return subsidiaryInstance;
            
        } 
    }
    private static TestLobby subsidiaryInstance;

    private void Awake()
    {
        if(subsidiaryInstance == null)
        {
            subsidiaryInstance = this;
            DontDestroyOnLoad(gameObject);
        } else
        {
            Destroy(this);
        }
    }
    [Header("Logic")]
    private float pullUpdateRate = 1.1f;
    private float lobbyHeartbeatRate = 15f;
    [Header("Lobbies")]
    private Lobby hostLobby;
    private Lobby joinedLobby;
    private async void Start()
    {
      await UnityServices.InitializeAsync();

        AuthenticationService.Instance.SignedIn += () =>
        {
            Debug.Log("Player is signed, id = " + AuthenticationService.Instance.PlayerId);
        };
            
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        //CreateLobby();
    }
    public async void CreateLobby(bool privacyOption, string lobbyName)
    {
        try
        {
            CreateLobbyOptions lobbyOptions = new CreateLobbyOptions();
            lobbyOptions.IsPrivate = privacyOption;
            lobbyOptions.Player = GetPlayer();
            lobbyOptions.Data = new Dictionary<string, DataObject>
            {
                {"GameDifficulty", new DataObject(DataObject.VisibilityOptions.Public, "Normal")},
                {"Discription", new DataObject(DataObject.VisibilityOptions.Public, "Open to everyone!")}
            };

            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, KeyHolder.MAX_PLAYERS, lobbyOptions);
            hostLobby = lobby;
            joinedLobby = hostLobby;
            ViewPlayers(hostLobby);
            StartCoroutine(LobbyHeartbeatCoroutine());
#if UNITY_EDITOR 
            Debug.Log($"{lobby.Name} Lobby was created! [id = {lobby.Id}; Joincode = {lobby.LobbyCode}]");
#endif
            UIHandler.Instance.SetLobbyInfo(lobbyName, lobby.LobbyCode);
        } catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void SearchLobbies()
    {
        try
        {
            //filters
            QueryLobbiesOptions options = new QueryLobbiesOptions
            {
                Count = 25,
                Filters = new List<QueryFilter>
                {
                   new QueryFilter(QueryFilter.FieldOptions.AvailableSlots,"0", QueryFilter.OpOptions.GT)
                },
                Order = new List<QueryOrder>
                {
                    new QueryOrder(false, QueryOrder.FieldOptions.Created)
                }
            };
            // search
            QueryResponse queryResponse = await LobbyService.Instance.QueryLobbiesAsync(options);
            Debug.Log($"Lobbies found: {queryResponse.Results.Count}");
            foreach (Lobby lobby in queryResponse.Results)
            {
                Debug.Log($"Name: {lobby.Name} | Players: {lobby.Players.Count}/{lobby.MaxPlayers}");
            }
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    private async void HandleLobbyPullForUpdates()
    {
        joinedLobby = await LobbyService.Instance.GetLobbyAsync(joinedLobby.Id);
    }

    private IEnumerator LobbyPullForUpdatesCoroutine()
    {
        if (joinedLobby != null)
        {
            while (true)
            {
                HandleLobbyPullForUpdates();
                yield return new WaitForSecondsRealtime(pullUpdateRate);
            }
        }
    }

    private IEnumerator LobbyHeartbeatCoroutine()
    {
        if (hostLobby != null)
        {
            while (true)
            {
                HandleLobbyHeartbeat();
                yield return new WaitForSecondsRealtime(lobbyHeartbeatRate);
            }
        }
        }
    private async void HandleLobbyHeartbeat()
    {
        await LobbyService.Instance.SendHeartbeatPingAsync(hostLobby.Id);
    }

    private Player GetPlayer()
    {
        return new Player()
        {
            Data = new Dictionary<string, PlayerDataObject>
                {
                    {"PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, UserManager.Instance.GetPlayerInfo().UserName) }
                }
        };
    }
    public async void JoinLobbyByCode(string code)
    {
        try
        {
            JoinLobbyByCodeOptions options = new JoinLobbyByCodeOptions()
            {
                Player = GetPlayer()
            };
            Lobby lobby = await LobbyService.Instance.JoinLobbyByCodeAsync(code, options);
            joinedLobby = lobby;
            Debug.Log($"JoinLobbyByCode");
            StartCoroutine(LobbyPullForUpdatesCoroutine());
            ViewPlayers(joinedLobby);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }
    public async void JoinLobbyQuick()
    {
        try
        {
            QuickJoinLobbyOptions options = new QuickJoinLobbyOptions()
            {
                Player = GetPlayer()
            };
            Lobby lobby = await LobbyService.Instance.QuickJoinLobbyAsync(options);
            joinedLobby = lobby;
            Debug.Log($"JoinLobbyQuick");
            StartCoroutine(LobbyPullForUpdatesCoroutine());
            ViewPlayers(joinedLobby);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void UpdateLobbyDescription(string description)
    {
        try
        {
            hostLobby = await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    {"Discription", new DataObject(DataObject.VisibilityOptions.Public, description) }
                }
            });
            joinedLobby = hostLobby;
            ViewPlayers(joinedLobby);
        }
        catch (LobbyServiceException e) { Debug.LogWarning(e); }
    }

    public async void LeaveLobby()
    {
        try
        {

       await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, AuthenticationService.Instance.PlayerId);
        } catch (LobbyServiceException e)
        {
            Debug.LogWarning(e);
        }
    }

    private void ViewPlayers(Lobby lobby)
    {
        Debug.Log("Players in Lobby " + lobby.Name);
        foreach (Player player in lobby.Players)
        {
            Debug.Log(player.Data["PlayerName"].Value);
        }
    }
}
