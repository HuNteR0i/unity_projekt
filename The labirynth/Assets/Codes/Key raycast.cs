using UnityEngine;
using UnityEngine.UI;

namespace KeySystem
{
    public class Keyraycast : MonoBehaviour
    {
        // Maximum distance at which an interaction is possible.
        [SerializeField] private int rayLength = 5;
        // Object currently detected by the ray.
        private KeyItemController raycastedObject;
        // The camera determines the player's viewing direction.
        private Camera raycastCamera;
        // The movement script provides the mouse click state.
        private P2_PlayerMovement playerMovement;

        // The crosshair changes color when an interactable object is detected.
        [SerializeField] private Image crosshair = null;
        private void Awake()
        {
            // Gets the camera and movement script from the player object.
            raycastCamera = GetComponentInChildren<Camera>();
            playerMovement = GetComponentInParent<P2_PlayerMovement>();
        }

        private void Update()
        {
            // Sends a ray from the center of the camera view.
            Transform rayOrigin = raycastCamera != null ? raycastCamera.transform : transform;
            RaycastHit[] hits = Physics.RaycastAll(
                rayOrigin.position,
                rayOrigin.forward,
                rayLength,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            KeyItemController target = null;
            float closestDistance = float.MaxValue;

            foreach (RaycastHit hit in hits)
            {
                // Looks for the interaction component on the hit object or its parent.
                KeyItemController item = hit.collider.GetComponentInParent<KeyItemController>();

                if (item != null && hit.distance < closestDistance)
                {
                    target = item;
                    closestDistance = hit.distance;
                }
            }

            if (target != null)
            {
                // Stores the closest object and allows it to be clicked.
                raycastedObject = target;
                CrosshairChange(true);

                if (playerMovement != null && playerMovement.ClickPressedThisFrame)
                {
                    raycastedObject.ObjectInteraction();
                }
            }
            else
            {
                // Clears the target when the player is not looking at an interactable object.
                raycastedObject = null;
                CrosshairChange(false);
            }
        }

        void CrosshairChange(bool on)
        {
            // Red indicates that interaction is possible.
            if (crosshair != null)
            {
                crosshair.color = on ? Color.red : Color.white;
            }

        }
    }
}
