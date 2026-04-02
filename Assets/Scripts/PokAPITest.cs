using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PokAPITest : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Image image;

    private void Update()
    {
        if(Keyboard.current.enterKey.wasPressedThisFrame && inputField.text.Length > 0)
        {
            StartCoroutine(CheckAPI());
        }
    }
    private IEnumerator CheckAPI()
    {
        using(UnityWebRequest request = UnityWebRequest.Get("https://pokeapi.co/api/v2/pokemon/" + inputField.text))
        {
            yield return request.SendWebRequest();
            if(request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.result);
                yield break;
            }
            PokeData data = JsonUtility.FromJson<PokeData>(request.downloadHandler.text);
            Debug.Log(data.name);
        }
    }

    public class PokeData
    {
        public string name;
    }
}
