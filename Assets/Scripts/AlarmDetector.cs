using UnityEngine;

public class AlarmDetector : MonoBehaviour
{
    [SerializeField] private AlarmSoundController _soundController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerMovement>(out _))
        {
            _soundController.StartAlarm();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerMovement>(out _))
        {
            _soundController.StopAlarm();
        }
    }
}