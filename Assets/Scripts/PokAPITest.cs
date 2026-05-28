using System;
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
    private AudioSource audioSource;

    private void Update()
    {
        if(Keyboard.current.enterKey.wasPressedThisFrame && inputField.text.Length > 0)
        {
            StartCoroutine(CheckAPI());
        }
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private IEnumerator CheckAPI()
    {
        PokeData data;
        using(UnityWebRequest request = UnityWebRequest.Get("https://pokeapi.co/api/v2/pokemon/" + inputField.text))
        {
            yield return request.SendWebRequest();
            if(request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.result);
                yield break;
            }
            data = JsonUtility.FromJson<PokeData>(request.downloadHandler.text);
            Debug.Log(data.sprites.front_default);
            Debug.Log(data.name);
        }
        if (data == null) yield break;
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(data.sprites.front_default))
        {
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.result);
                yield break;
            }
            Texture2D prev = DownloadHandlerTexture.GetContent(request);
            image.sprite = Sprite.Create(prev, new Rect(0, 0, prev.width, prev.height), new Vector2(0.5f, 0.5f));
        }
        using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(data.cries.latest, AudioType.OGGVORBIS))
        {
            yield return request.SendWebRequest();
            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            audioSource.clip = clip;
            Debug.Log("played");
            audioSource.Play();
        }
    }

    [Serializable]
    public class PokeData
    {
        public string name;
        public PokeSprite sprites;
        public PokeCry cries;
    }

    [Serializable] 
    public class PokeSprite
    {
        public string front_default;
    }
    [Serializable]

    public class PokeCry
    {
        public string latest;
    }
}

