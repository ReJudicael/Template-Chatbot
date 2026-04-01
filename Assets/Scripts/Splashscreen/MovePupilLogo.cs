using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovePupilLogo : MonoBehaviour
{
    [SerializeField] private Rigidbody2D pupilRb;

    [SerializeField] private float accelerationCoeff = 50f;

    private void FixedUpdate()
    {
        pupilRb.velocity += (Vector2)Input.acceleration * accelerationCoeff;
    }
}