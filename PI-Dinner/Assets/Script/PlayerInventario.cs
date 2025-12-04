using UnityEngine;

public class PlayerInventario : MonoBehaviour
{
    public Joystick movementJoystick;
    public Joystick rotationJoystick;
    public static PlayerInventario Instance { get; private set; }
   public bool HasKey { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void PickKey()
    {
        HasKey = true;
       
    }
    public void PickMoney()
    {
       
    }

    public void RemoveKey()
    {
        HasKey = false;
    }
}
