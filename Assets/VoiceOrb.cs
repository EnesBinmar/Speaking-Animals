using UnityEngine;

public class VoiceOrb : MonoBehaviour
{
    public MicAvatar micAvatar;
    public Transform orb;
    public float baseScale = 1f;
    public float extra = 1.0f;
    float cur;

    void Update()
    {
        if (micAvatar == null || orb == null) return;
        float target = micAvatar.Speaking ? Mathf.Clamp01(micAvatar.Level / 0.5f) : 0f;
        cur = Mathf.Lerp(cur, target, 8f * Time.deltaTime);
        orb.localScale = Vector3.one * (baseScale + extra * cur);
    }
}