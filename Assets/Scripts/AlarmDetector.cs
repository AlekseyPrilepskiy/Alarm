using UnityEngine;

public class AlarmDetector : MonoBehaviour
{
    [SerializeField] private AlarmSoundController _soundController;
    private const string _playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_playerTag))
        {
            _soundController.StartAlarm();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(_playerTag))
        {
            _soundController.StopAlarm();
        }
    }
}
