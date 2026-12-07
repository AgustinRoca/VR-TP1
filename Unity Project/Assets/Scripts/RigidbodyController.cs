using UnityEngine;

public class RigidbodyController : MonoBehaviour
{
    Rigidbody m_rigidbody;

    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    // Avanza a 1 m/s en la dirección en la que se mira. La velocidad de un Rigidbody se cambia en el paso de física.
    void FixedUpdate()
    {
        m_rigidbody.velocity = Camera.main.transform.forward;
    }
}
