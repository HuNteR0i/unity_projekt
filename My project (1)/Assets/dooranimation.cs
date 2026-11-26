using UnityEngine;

public class dooranimation : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;
    void start()
    {
        doorAnimator = GetComponentInChildren<Animator>();
    }

    public void OpenDoor()
    {
        doorAnimator.SetBool("isOpen", true);
    }
    public void CloseDoor()
    {
        doorAnimator.SetBool("isOpen", false);
    }

}
