using UnityEngine;

public class InputReader : MonoBehaviour
{
    [SerializeField] private string _horizontalAxis = "Horizontal";
    [SerializeField] private string _verticalAxis = "Vertical";

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }
    public Vector3 Direction => new Vector3(Horizontal, 0f, Vertical).normalized;

    private void Update()
    {
        Horizontal = Input.GetAxisRaw(_horizontalAxis);
        Vertical = Input.GetAxisRaw(_verticalAxis);
    }
}
