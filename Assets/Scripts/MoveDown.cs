using UnityEngine;

public class MoveDown : MonoBehaviour
{
    public float speed = 5f;
    private float zBoundary = -10f;
    public Rigidbody objectRigidbody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectRigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        objectRigidbody.AddForce(Vector3.forward * -speed);

        if (transform.position.z < zBoundary)
        {
            Destroy(gameObject);
        }
    }
}
