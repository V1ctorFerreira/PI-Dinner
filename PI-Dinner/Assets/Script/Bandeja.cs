using UnityEngine;

public class Bandeja : MonoBehaviour, IInteragivel
{
    [SerializeField] private Transform[] slots;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Hamburguer>(out var h))
        {
            PlaceOnTray(other.gameObject);
        }
        else if (other.TryGetComponent<Bebidas>(out var b))
        {
            PlaceOnTray(other.gameObject);
        }
    }

    private void PlaceOnTray(GameObject item)
    {
       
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
            if (slots[i].childCount == 0)
            {
                item.transform.SetParent(slots[i]);
                item.transform.localPosition = Vector3.zero;

                if (item.TryGetComponent<Hamburguer>(out var h))
                    item.transform.localRotation = Quaternion.Euler(0f, 90f, -87.093f);
                else
                    item.transform.localRotation = Quaternion.identity;

                Rigidbody rb = item.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }

               
                if (item.GetComponent<InTray>() == null)
                    item.AddComponent<InTray>();

                return;
            }
        }
    }

    public void ClearTray()
    {
        foreach (var slot in slots)
        {
            if (slot.childCount > 0)
            {
                for (int i = slot.childCount - 1; i >= 0; i--)
                {
                    Destroy(slot.GetChild(i).gameObject);
                }
            }
        }
    }

    public void Interact() { }

    public string GetInteractionText() => "Bandeja";
}
