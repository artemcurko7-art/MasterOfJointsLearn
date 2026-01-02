using UnityEngine;

public class Projectile : MonoBehaviour
{
    [field: SerializeField] public Rigidbody Rigidbody { get; private set; }

    public void Initialize(Transform parent)
    {
        transform.parent = parent;
        Rigidbody.isKinematic = true;
    }

    public void DisableKinematic() =>
        Rigidbody.isKinematic = false;
}
