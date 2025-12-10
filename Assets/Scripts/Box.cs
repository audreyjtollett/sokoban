using UnityEngine;

public class Box : MonoBehaviour
{
    public delegate void BoxMoved();
    public static event BoxMoved OnAnyBoxMoved;

    public void NotifyMoved()
    {
        OnAnyBoxMoved?.Invoke();
    }
}
