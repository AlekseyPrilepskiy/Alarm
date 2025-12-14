using UnityEngine;

public class AlarmSoundController : MonoBehaviour
{
    private AudioSource _audioSource;
    private float _targetVolume = 0f;
    [SerializeField] private float _volumeChangeSpeed = 0.2f;

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = 0f;
    }

    void Update()
    {
        _audioSource.volume = Mathf.MoveTowards(
            _audioSource.volume,
            _targetVolume,
            _volumeChangeSpeed * Time.deltaTime
        );

        if (_targetVolume > 0f && !_audioSource.isPlaying)
        {
            _audioSource.Play();
        }
        else if (_targetVolume == 0f && _audioSource.volume < 0.01f && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }
    }

    public void StartAlarm()
    {
        _targetVolume = 1f;
    }

    public void StopAlarm()
    {
        _targetVolume = 0f;
    }
}
