using UnityEngine;
using System.Collections;
using JetBrains.Annotations;

public class Simpledoor : MonoBehaviour
{
    [SerializeField] private float openHeight = 3f;
    [SerializeField] private float animationDuration = 1f;
    [SerializeField] private bool isOpen = false;
    public void open()
    { 
        if (!isOpen)
        {
            transform.localPosition += new Vector3(0, openHeight, 0);
            isOpen = true;
        }
        else
        {
            transform.localPosition -= new Vector3(0, openHeight, 0);
            isOpen = false;
        }
    }

    public void check()
    {         if (!isOpen)
        {
            transform.localPosition += new Vector3(0, openHeight, 0);
            isOpen = true;
        }
    }

}