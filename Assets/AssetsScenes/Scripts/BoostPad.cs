using UnityEngine;

public class BoostPad : MonoBehaviour
{
    public float boostForce = 2000f;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(other.transform.forward * boostForce);
        }
    }
}