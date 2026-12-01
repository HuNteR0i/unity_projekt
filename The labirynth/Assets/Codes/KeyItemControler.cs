using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KeySystem
{

    public class KeyItemController : MonoBehaviour
    {
        // Determines whether the object is a door or a collectible key.
        [SerializeField] private bool door = false;
        [SerializeField] private bool key = false;

        // Shared storage for the key ownership state.
        [SerializeField] private KeyInventory keyInventory = null;

        private KeyDoorController doorObject;

        private void Start()
        {
            // Gets the door controller when this object represents a door.
            if (door)
            {
                doorObject = GetComponent<KeyDoorController>();
            }
        }

        public void ObjectInteraction()
        {
            // Performs the appropriate action when the object is clicked.
            if (door)
            {
                // Passes the opening logic to the door controller.
                if (doorObject != null)
                {
                    doorObject.PlayAnimation();
                }
            }
            if (key)
            {
                // Saves the key as collected and hides the object in the scene.
                if (keyInventory != null)
                {
                    keyInventory.hasKey = true;
                }

                gameObject.SetActive(false);
            }
        }
    }
}