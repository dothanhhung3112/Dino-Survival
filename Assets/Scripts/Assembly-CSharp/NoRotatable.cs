using UnityEngine;

public class NoRotatable : MonoBehaviour
{
	[SerializeField]
	private bool x;

	[SerializeField]
	private bool y = true;

	[SerializeField]
	private bool z;

    Transform parent;

    void Awake()
    {
        parent = transform.parent;
    }

    void FixedUpdate()
    {
        if (!parent) return;

        Vector3 parentEuler = parent.rotation.eulerAngles;
        Vector3 euler = transform.localEulerAngles;

        if (x) euler.x = -parentEuler.x;
        if (y) euler.y = -parentEuler.y;
        if (z) euler.z = -parentEuler.z;

        transform.localRotation = Quaternion.Euler(euler);
    }
}
