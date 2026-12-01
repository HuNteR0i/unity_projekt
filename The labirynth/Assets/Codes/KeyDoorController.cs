using System.Collections;
using UnityEngine;

namespace KeySystem
{

    public class KeyDoorController : MonoBehaviour
    {
        // Stores the door state and values required for the animation.
        private bool doorOpen = false;
        private Vector3 closedPosition;
        private Vector3 closedScale;
        private Coroutine doorAnimation;
        private Animator doorAnimator;
        private Collider[] parentColliders;

        // Settings for lifting, shrinking, and animating the door.
        [Header("Door Animation")]
        [SerializeField] private float openHeight = 3f;
        [SerializeField] private float openScale = 1f;
        [SerializeField] private float animationDuration = 0.75f;

        // References to the locked-door message and shared inventory.
        [SerializeField] private int timetoshowUI = 1;
        [SerializeField] private GameObject showDoorLockedUI = null;

        [SerializeField] private KeyInventory keyInventory = null;

        // Prevents additional clicks during the door animation.
        [SerializeField] private int waitTimer = 1;
        [SerializeField] private bool pauseInteraction = false;

        private void Awake()
        {
            // Stores the initial door position and scale.
            closedPosition = transform.localPosition;
            closedScale = transform.localScale;
            doorAnimator = GetComponent<Animator>();
            parentColliders = GetComponentsInParent<Collider>();

            if (doorAnimator != null)
            {
                // Disables the Animator so it does not override this script's animation.
                doorAnimator.enabled = false;
            }
        }

        private IEnumerator PauseDoorInteraction()
        {
            // Briefly prevents another interaction with the door.
            pauseInteraction = true;
            yield return new WaitForSeconds(waitTimer);
            pauseInteraction = false;
        }

        public void PlayAnimation()
        {
            // The door opens only when the player has the key.
            if (keyInventory == null || !keyInventory.hasKey)
            {
                StartCoroutine(ShowDoorLocked());
                return;
            }

            if (pauseInteraction)
            {
                // Ignores the click while the previous animation is still running.
                return;
            }

            if (doorAnimation != null)
            {
                StopCoroutine(doorAnimation);
            }

            doorAnimation = StartCoroutine(AnimateDoor(!doorOpen));
        }

        private IEnumerator AnimateDoor(bool shouldOpen)
        {
            // Smoothly lifts or lowers the door and changes its scale.
            pauseInteraction = true;

            Vector3 startPosition = transform.localPosition;
            Vector3 startScale = transform.localScale;
            Vector3 targetPosition = shouldOpen
                ? closedPosition + Vector3.up * openHeight
                : closedPosition;
            Vector3 targetScale = shouldOpen
                ? closedScale * openScale
                : closedScale;

            float elapsed = 0f;

            while (elapsed < animationDuration)
            {
                // Smooths the movement so the animation starts and ends gradually.
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / animationDuration);
                progress = progress * progress * (3f - 2f * progress);
                transform.localPosition = Vector3.Lerp(startPosition, targetPosition, progress);
                transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
                yield return null;
            }

            transform.localPosition = targetPosition;
            transform.localScale = targetScale;
            doorOpen = shouldOpen;

            foreach (Collider doorCollider in parentColliders)
            {
                // Disables the collider blocking the passage after opening.
                if (doorCollider.gameObject != gameObject)
                {
                    doorCollider.enabled = !shouldOpen;
                }
            }

            yield return new WaitForSeconds(waitTimer);
            pauseInteraction = false;
            doorAnimation = null;
        }

        private IEnumerator ShowDoorLocked()
        {
            // Shows a message when the player tries to open the door without the key.
            if (showDoorLockedUI == null)
            {
                yield break;
            }

            showDoorLockedUI.SetActive(true);
            yield return new WaitForSeconds(timetoshowUI);
            showDoorLockedUI.SetActive(false);
        }
    }
}