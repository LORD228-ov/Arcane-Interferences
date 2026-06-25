using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField codeEV;
    [SerializeField] private TMP_InputField nicknameEV;
    [SerializeField] private TMP_Dropdown privacyDropDown;
    public static UIHandler Instance;
    private string nickname;

    private void Start()
    {
        Instance = this;
    }
    public void JoinLobbyCodeTool()
    {
        if (string.IsNullOrEmpty(codeEV.text)) return;
        if (string.IsNullOrEmpty(nicknameEV.text)) return;
        TestLobby.Instance.JoinLobbyByCode(codeEV.text);
    }
    public void CreateLobbyPrivacy()
    {
        //if (string.IsNullOrEmpty(nicknameEV.text)) return;
        bool priv;
        Debug.Log(privacyDropDown.options[privacyDropDown.value].text);
        if (privacyDropDown.options[privacyDropDown.value].text == "Private") priv = true;
        else priv = false;
        TestLobby.Instance.CreateLobby(priv);
    }

    public string GetNickname()
    {
        //return nicknameEV.text;
        return "hostName";
    }
}
