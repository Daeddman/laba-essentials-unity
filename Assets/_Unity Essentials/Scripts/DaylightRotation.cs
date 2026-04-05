using UnityEngine;

public class DaylightRotation : MonoBehaviour
{
    [Header("Day Length Settings")]
    [Tooltip("How many real-time seconds equal one full in-game day.")]
    [SerializeField] private float realSecondsPerDay = 120f;

    private void Update()
    {
        if (realSecondsPerDay <= 0f) return;

        float degreesPerSecond = 360f / realSecondsPerDay;
        transform.Rotate(Vector3.right, degreesPerSecond * Time.deltaTime, Space.Self);
    }
}