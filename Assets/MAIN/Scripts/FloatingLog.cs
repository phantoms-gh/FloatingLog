using UnityEngine;

public class FloatingLog : MonoBehaviour
{
    public float tiltAngle = 10f;
    public float speed = 25f;

    private Quaternion baseRotation;
    private Quaternion targetRotation;
    private int lastCornerIndex = -1;

    void Start()
    {
        baseRotation = transform.rotation;
        targetRotation = baseRotation;
        PickNextCorner();
    }

    void PickNextCorner()
    {
        Vector3[] corners = new Vector3[]
        {
            new Vector3(-1, 0, -1),
            new Vector3( 1, 0, -1),
            new Vector3(-1, 0,  1),
            new Vector3( 1, 0,  1)
        };

        int next;
        do
        {
            next = Random.Range(0, 4);
        } while (next == lastCornerIndex);

        lastCornerIndex = next;
        int opposite = 3 - next;
        Vector3 dir = corners[next] - corners[opposite];
        dir.y = 0;
        dir.Normalize();

        Vector3 axis = Vector3.Cross(Vector3.up, dir).normalized;

        targetRotation = Quaternion.AngleAxis(tiltAngle, axis) * baseRotation;
    }

    void Update()
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, speed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.5f)
        {
            PickNextCorner();
        }
    }
}