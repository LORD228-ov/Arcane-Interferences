using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ShaderManager : MonoBehaviour
{
    public static ShaderManager Instance {
        get
        {
            if (subinstance == null)
            {
                subinstance = FindFirstObjectByType<ShaderManager>();
                return subinstance;
            }
            return subinstance;
        }
    }
    private static ShaderManager subinstance;
    [SerializeField] UniversalRendererData universalRendererData;

    private void Awake()
    {
        if (subinstance != null || subinstance == this)
        {
            Destroy(this);
            return;
        } else
        {
            subinstance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void SetFullScreenFeach(bool status)
    {
        FullScreenPassRendererFeature feature = universalRendererData.rendererFeatures.OfType<FullScreenPassRendererFeature>().FirstOrDefault();

        if (feature != null) feature.SetActive(status);
    }
}
