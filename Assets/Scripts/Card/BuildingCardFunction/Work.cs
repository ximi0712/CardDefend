using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Work : MonoBehaviour
{
    public abstract void OnMouseEnter();
    public abstract void OnMouseExit();
    public abstract void DoWork();
    public abstract void StopWork();
}
