using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine;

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

    private Lobby hostLobby;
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
    public async void CreateLobby(bool privacyOption)
    {
        try
        {
            string name = "Lobikus";
            CreateLobbyOptions lobbyOptions = new CreateLobbyOptions();
            lobbyOptions.IsPrivate = privacyOption;
            lobbyOptions.Player = new Player
            {
                Data = new Dictionary<string, PlayerDataObject>
                {
                    {"PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, UIHandler.Instance.GetNickname()) }
                }
            };
            lobbyOptions.Data = new Dictionary<string, DataObject>
            {
                {"GameDifficulty", new DataObject(DataObject.VisibilityOptions.Public, "Normal")},
                {"Discription", new DataObject(DataObject.VisibilityOptions.Public, "Open to everyone!")}
            };

        Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(name, KeyHolder.MAX_PLAYERS, lobbyOptions);
        hostLobby = lobby;
            ViewPlayers(hostLobby);
            StartCoroutine(LobbyHeartbeatCoroutine());
#if UNITY_EDITOR 
            Debug.Log($"{lobby.Name} Lobby was created! [id = {lobby.Id}; Joincode = {lobby.LobbyCode}]");
#endif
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
                Debug.Log($"{lobby.Name} {lobby.MaxPlayers}");
            }
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    private IEnumerator LobbyHeartbeatCoroutine()
    {
        if (hostLobby != null)
        {
            while (true)
            {
                HandleLobbyHeartbeat();
                yield return new WaitForSecondsRealtime(15f);
            }
        }
        }
    private async void HandleLobbyHeartbeat()
    {
        await LobbyService.Instance.SendHeartbeatPingAsync(hostLobby.Id);
    }
    public async void JoinLobbyByCode(string code)
    {
        try
        {
            JoinLobbyByCodeOptions options = new JoinLobbyByCodeOptions()
            {
                Player = new Player()
                {
                    Data = new Dictionary<string, PlayerDataObject>
                {
                    {"PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, UIHandler.Instance.GetNickname()) }
                }
                }
            };
            await LobbyService.Instance.JoinLobbyByCodeAsync(code, options);
            Debug.Log($"JoinLobbyByCode");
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
            //QueryResponse response = await LobbyService.Instance.QueryLobbiesAsync();
            await LobbyService.Instance.QuickJoinLobbyAsync();
            Debug.Log($"JoinLobbyQuick");
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    private void ViewPlayers(Lobby lobby)
    {
        Debug.Log("Players in Lobby" + lobby.Name);
        foreach (Player player in lobby.Players)
        {
            Debug.Log(player.Id);
        }
    }
}
