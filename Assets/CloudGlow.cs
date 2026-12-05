using UnityEngine;

public class CloudGlow : MonoBehaviour
{
    public MicAvatar micAvatar;
    public Transform body;
    public Transform glow;

    public float bodyBase = 1f;
    public float bodyExtra = 0.05f;
    public float glowBase = 1.1f;
    public float glowExtra = 0.2f;
    public float glowMinAlpha = 0.15f;
    public float glowMaxAlpha = 0.55f;

    SpriteRenderer[] glowRenderers;
    float cur;

    void Start()
    {
        if (glow != null)
            glowRenderers = glow.GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (micAvatar == null) return;

        float target = micAvatar.Speaking ? Mathf.Clamp01(micAvatar.Level / 0.5f) : 0f;
        cur = Mathf.Lerp(cur, target, 4f * Time.deltaTime); // yavaş ve yumuşak geçiş

        if (body != null) body.localScale = Vector3.one * (bodyBase + bodyExtra * cur);
        if (glow != null) glow.localScale = Vector3.one * (glowBase + glowExtra * cur);

        if (glowRenderers != null)
        {
            float a = Mathf.Lerp(glowMinAlpha, glowMaxAlpha, cur);
            foreach (var r in glowRenderers)
            {
                if (r == null) continue;
                Color c = r.color;
                c.a = a;
                r.color = c;
            }
        }
    }
}
