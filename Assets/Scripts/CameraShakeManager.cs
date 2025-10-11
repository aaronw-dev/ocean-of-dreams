using UnityEngine;
using DG.Tweening;
using NaughtyAttributes;
using Unity.Cinemachine;
using System.Collections;
public class CameraShakeManager : MonoBehaviour
{
    public CinemachineBasicMultiChannelPerlin cameraShaker;
    public static CameraShakeManager global;
    [Header("Shake Curves")]
    public AnimationCurve amplitudeCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 6.76f, 6.76f, 0f, 0.04f),
        new Keyframe(0.5f, 1f, -0.02f, -0.02f, 0.49f, 0.45f),
        new Keyframe(1f, 0f, -4.51f, -4.51f, 0.07f, 0f)
    );
    public AnimationCurve frequencyCurve = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(0.01f, 0.1f),
        new Keyframe(0.99f, 0.1f),
        new Keyframe(1, 0)
    );
    private void Awake()
    {
        global = this;
    }
    [Button]
    private void TestShake()
    {
        Shake(1f, 1);
    }
    public void Shake(float duration, float amplitude = 1)
    {
        StartCoroutine(CameraShake(duration, amplitude));
    }
    IEnumerator CameraShake(float duration, float amplitude)
    {
        float timer = 0;
        while (timer <= duration)
        {
            cameraShaker.AmplitudeGain = amplitudeCurve.Evaluate(timer / duration) * amplitude;
            cameraShaker.FrequencyGain = frequencyCurve.Evaluate(timer / duration);
            timer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        cameraShaker.AmplitudeGain = 0;
        cameraShaker.FrequencyGain = 0;
        yield return null;
    }
}