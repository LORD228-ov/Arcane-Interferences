using System.Collections;
using Unity.Netcode.Components;
using UnityEngine;

namespace Unity.Multiplayer.Center.NetcodeForGameObjectsExample
{
    /// <summary>
    /// Used for syncing a transform with client side changes. This includes host. Pure server as owner isn't supported by this. Please use NetworkTransform
    /// for transforms that'll always be owned by the server.
    ///
    /// If you want to modify this Script please copy it into your own project and add it to your Player Prefab.
    /// </summary>
    [DisallowMultipleComponent]
    public class ClientNetworkTransform : NetworkTransform
    {
        /// <summary>
        /// Used to determine who can write to this transform. Owner client only.
        /// This imposes state to the server. This is putting trust on your clients.
        /// Make sure no security-sensitive features use this transform.
        /// </summary>
        /// <returns>True if server-authoritative, False otherwise.</returns>
        protected override bool OnIsServerAuthoritative()
        {
            return false;
        }
        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                return;

            //Debug.LogWarning(CameraManager.Instance);
            StartCoroutine(WaitForCamera());

        }
        
        private IEnumerator WaitForCamera()
        {
            while (CameraManager.Instance == null)
            {
                Debug.Log("Searching camera...");
                Debug.Log("Found objects: " + FindObjectsByType<CameraManager>(FindObjectsSortMode.None).Length);

                yield return null;
            }

            Debug.Log("Camera found!");
            CameraManager.Instance.SetTarget(transform);
        }
    }
}
