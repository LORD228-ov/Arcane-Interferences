using Unity.Cinemachine;
using UnityEngine;
public class CameraManager : MonoBehaviour
{
    [Header("SingleTon Fields")]
    public static CameraManager Instance
    {
        // getting instance before Awake()
        //avoiding NullReferenceExpetion if you are trying to use this script in another Awake() method
        get
        {
            if (subsidiaryInstance == null)
            {
                subsidiaryInstance = FindFirstObjectByType<CameraManager>();
            }
            return subsidiaryInstance;
        }
    }
    private static CameraManager subsidiaryInstance;

    [Header("Cams")]
    [SerializeField] private CinemachineCamera cinemachineCam;

    //Setting single instance for Camera Manager
    private void Awake()
    {
        if (subsidiaryInstance != null && subsidiaryInstance != this)
        {
            Destroy(this);
            return;
        }
        subsidiaryInstance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetTarget(Transform target)
    {
        cinemachineCam.LookAt = target;
        cinemachineCam.Target.TrackingTarget = target;
    }
}
