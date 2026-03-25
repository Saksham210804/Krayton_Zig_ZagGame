// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Exit Games GmbH"/>
// <summary>Demo code for Photon Chat in Unity.</summary>
// <author>developer@exitgames.com</author>
// --------------------------------------------------------------------------------------------------------------------


using UnityEngine;


namespace Photon.Chat.Demo
{
    public class IgnoreUiRaycastWhenInactive : MonoBehaviour
    {
        public bool IsRaycastLocationValid(Vector2 screenPoint, CameraFollow eventCamera)
        {
            return this.gameObject.activeInHierarchy;
        }
    }
}