using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField codeTV;
    [SerializeField] private TMP_Dropdown privacyDropDown;
    public void JoinLobbyCodeTool()
    {
        if (string.IsNullOrEmpty(codeTV.text)) return;
        TestLobby.Instance.JoinLobbyByCode(codeTV.text);
    }
    public void CreateLobbyPrivacy()
    {
        bool priv;
        Debug.Log(privacyDropDown.options[privacyDropDown.value].text);
        if (privacyDropDown.options[privacyDropDown.value].text == "Private") priv = true;
        else priv = false;
        TestLobby.Instance.CreateLobby(priv);
    }
}
