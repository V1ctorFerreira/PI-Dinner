using UnityEngine;

public class Bandeja : MonoBehaviour
{
    [SerializeField] private Transform[] slots;
    [SerializeField] private float heightOffset = 0.2f;
    [SerializeField] private NPCInteractTMP clienteAtual;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<ItemBandeja>() != null)
            return;

        if (other.TryGetComponent<Hamburguer>(out var h))
        {
            PlaceOnTray(other.gameObject, ItemType.Hamburguer);
        }
        else if (other.TryGetComponent<CachorroQuente>(out var l))
        {
            PlaceOnTray(other.gameObject, ItemType.CachorroQuente);
        }
        else if (other.TryGetComponent<Pastel>(out var m))
        {
            PlaceOnTray(other.gameObject, ItemType.Pastel);
        }
        else if (other.TryGetComponent<Bebidas>(out var b))
        {
            PlaceOnTray(other.gameObject, ItemType.Bebida);
        }
    }

    private enum ItemType { Hamburguer, CachorroQuente, Bebida,Pastel }

    private void PlaceOnTray(GameObject item, ItemType type)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].childCount == 0)
            {
                item.AddComponent<ItemBandeja>();

                item.transform.SetParent(slots[i]);

                Vector3 pos = Vector3.zero;
                pos.z += heightOffset;
                item.transform.localPosition = pos;

                switch (type)
                {
                    case ItemType.Hamburguer:
                        item.transform.localRotation = Quaternion.Euler(90, 0, 0);
                        break;

                    case ItemType.CachorroQuente:
                        item.transform.localRotation = Quaternion.Euler(90, 90, 90);
                        break;

                    case ItemType.Pastel:
                        item.transform.localRotation = Quaternion.Euler(-85.612f, 0, 0);
                        break;

                    case ItemType.Bebida:
                        item.transform.localRotation = Quaternion.identity;
                        break;
                }

                Rigidbody rb = item.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }

                HandleCorrectOrWrongItem(item);

                if (clienteAtual != null)
                {
                    clienteAtual.ReceivePlacedItem(item);
                }

                return;
            }
        }
    }

    private void HandleCorrectOrWrongItem(GameObject item)
    {
        if (clienteAtual == null) return;

        bool correto = clienteAtual.IsCorrectItem(item);

        if (correto)
        {
            var pegavel = item.GetComponent<IPegavel>();
            if (pegavel != null)
                (pegavel as MonoBehaviour).enabled = false;

            Collider col = item.GetComponent<Collider>();
            if (col != null)
                col.enabled = false;
        }
        else
        {
            Collider col = item.GetComponent<Collider>();
            if (col != null) col.enabled = true;
        }
    }

   
    public void LimparItensCliente()
    {
        foreach (Transform slot in slots)
        {
            if (slot.childCount > 0)
            {
                Destroy(slot.GetChild(0).gameObject);
            }
        }
    }

    public void Interact() { }

    public string GetInteractionText() => "";
}
