using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField codeTV;
    public void JoinLobbyCodeTool(string code)
    {
        if (string.IsNullOrEmpty(code)) return;
        TestLobby.Instance.JoinLobbyByCode(code);
    }
}
