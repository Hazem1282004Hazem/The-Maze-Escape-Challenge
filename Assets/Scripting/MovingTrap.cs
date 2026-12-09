using UnityEngine;

public class MovingTrap : MonoBehaviour
    {
    [Header("Movement Settings (حركة رايح جاي)")]
    public bool moveBackAndForth = true;
    public Vector3 moveDirection = Vector3.right; // اتجاه الحركة (يمين وشمال)
    public float moveDistance = 3f;               // مسافة الحركة
    public float moveSpeed = 2.5f;                // سرعة الحركة

    [Header("Rotation Settings (دوران مستمر)")]
    public bool rotateContinuously = false;
    public Vector3 rotationSpeed = new Vector3(0f, 150f, 0f); // سرعة الدوران

    private Vector3 startPosition;

    void Start()
        {
        startPosition = transform.position;
        }

    void Update()
        {
        if (moveBackAndForth)
            {
            float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance) - (moveDistance / 2f);
            transform.position = startPosition + moveDirection.normalized * offset;
            }

        if (rotateContinuously)
            {
            transform.Rotate(rotationSpeed * Time.deltaTime);
            }
        }
    }