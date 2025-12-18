using System.Collections;
using UnityEngine;

public class AlarmSoundController : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _volumeChangeSpeed = 0.5f;

    private Coroutine _changeVolumeRoutine;

    public void StartAlarm()
    {
        StartChangeVolume(1f);
    }

    public void StopAlarm()
    {
        StartChangeVolume(0f);
    }

    private void StartChangeVolume(float target)
    {
        if (_changeVolumeRoutine != null)
        {
            StopCoroutine(_changeVolumeRoutine);
        }

        _changeVolumeRoutine = StartCoroutine(ChangeVolumeProcedural(target));
    }

    private IEnumerator ChangeVolumeProcedural(float target)
    {
        if (target > 0 && !_audioSource.isPlaying)
        {
            _audioSource.Play();
        }

        while (!Mathf.Approximately(_audioSource.volume, target))
        {
            _audioSource.volume = Mathf.MoveTowards(
                _audioSource.volume,
                target,
                _volumeChangeSpeed * Time.deltaTime
            );
            yield return null;
        }

        if (target <= 0)
        {
            _audioSource.Stop();
        }
    }
}