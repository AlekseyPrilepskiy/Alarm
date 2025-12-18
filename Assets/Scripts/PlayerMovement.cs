using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(InputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;

    private Rigidbody _rigidbody;
    private InputReader _inputReader;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _inputReader = GetComponent<InputReader>();
    }

    private void FixedUpdate()
    {
        Vector3 direction = _inputReader.Direction;
        _rigidbody.linearVelocity = new Vector3(direction.x * _moveSpeed, _rigidbody.linearVelocity.y, direction.z * _moveSpeed);
    }
}
