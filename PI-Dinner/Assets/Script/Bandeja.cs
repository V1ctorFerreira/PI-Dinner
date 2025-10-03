using UnityEngine;

public class Bandeja : MonoBehaviour, IInteragivel
{
    [SerializeField] private Transform[] slots;
    private bool[] slotOcupado;
    private GameObject[] itensNaBandeja;

    private void Awake()
    {
        slotOcupado = new bool[slots.Length];
        itensNaBandeja = new GameObject[slots.Length];
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Hamburguer>(out var h))
            PlaceOnTray(other.gameObject);
        else if (other.TryGetComponent<Bebidas>(out var b))
            PlaceOnTray(other.gameObject);
    }

    public void PlaceOnTray(GameObject item)
    {
      
        InTray oldTray = item.GetComponent<InTray>();
        if (oldTray != null)
        {
            oldTray.bandeja.LiberarSlot(oldTray.slotIndex);
        }

       
        foreach (Transform child in item.transform)
        {
            if (child.TryGetComponent<Faca>(out var f))
            {
                child.SetParent(null);
                f.SetHeld(false);
            }
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (!slotOcupado[i])
            {
                Rigidbody rb = item.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }

                item.transform.position = slots[i].position;
                item.transform.rotation = slots[i].rotation;

                if (item.TryGetComponent<Hamburguer>(out var h))
                    item.transform.rotation *= Quaternion.Euler(0f, 90f, -87.093f);

                slotOcupado[i] = true;
                itensNaBandeja[i] = item;

               
                InTray inTray = item.GetComponent<InTray>();
                if (inTray == null) inTray = item.AddComponent<InTray>();
                inTray.slotIndex = i;
                inTray.bandeja = this;

                return;
            }
        }
    }


    public void ClearTray()
    {
        for (int i = 0; i < itensNaBandeja.Length; i++)
        {
            if (itensNaBandeja[i] != null)
                Destroy(itensNaBandeja[i]);

            slotOcupado[i] = false;
            itensNaBandeja[i] = null;
        }
    }

    public void LiberarSlot(int index)
    {
        if (index >= 0 && index < slotOcupado.Length)
        {
            slotOcupado[index] = false;
            itensNaBandeja[index] = null;
        }
    }

    public void Interact() { }

    public string GetInteractionText() => "Bandeja";
}
