using UnityEngine;

public interface IPegavel:IInteragivel
{
    void SetHeld(bool held);
    Rigidbody GetRigidbody();
}
