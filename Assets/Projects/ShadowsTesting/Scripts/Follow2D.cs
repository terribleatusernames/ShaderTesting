using Unity.VisualScripting;
using UnityEngine;

public class Follow2D : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [field: Header("Target"), SerializeField]
    public Transform Target { get; private set; }
    [SerializeField] private bool useCurrentOffset = true;
    [field: SerializeField] public Vector2 FollowOffset { get; private set; }

    [Header("Movement")]
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private bool unbounded = true;

    public float LeftBound { get; set; }
    public float RightBound { get; set; }
    public float TopBound { get; set; }
    public float BottomBound { get; set; }

    private Vector3 currentVelocity;


    // Update is called once per frame
    void Start()
    {
        if (useCurrentOffset && Target)
        {
            FollowOffset = transform.position - Target.position;
        }
    }

    void LateUpdate()
    {
        if (!Target) return;

        Vector3 desiredPosition = new(
            Target.position.x + FollowOffset.x,
            Target.position.y + FollowOffset.y,
            transform.position.z
        );

        Vector3 newPosition = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
        );

        transform.position = ConstrainPosition(newPosition);
    }

    private Vector3 ConstrainPosition(Vector3 position)
    {
        if (unbounded) return position;

        position.x = Mathf.Clamp(position.x, LeftBound, RightBound);
        position.y = Mathf.Clamp(position.y, BottomBound, TopBound);

        return position;
    }

}