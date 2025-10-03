using UnityEngine;

public class LookAtFunction : MonoBehaviour
{
    public Animator animator;
    public bool IKActive = false;
    public Transform LookAtObj = null;
    public float LookWeight = 0f;

    private void OnAnimatorIK(int layerIndex)
    {
        if (!animator) return;

        LookWeight = Mathf.Lerp(LookWeight, IKActive && LookAtObj ? 1 : 0, Time.deltaTime * 2);

        if (IKActive && LookAtObj)
        {
            animator.SetLookAtWeight(LookWeight);
            animator.SetLookAtPosition(LookAtObj.position);
        }
    }
}
