using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class MicAvatar : MonoBehaviour
{
    public AudioMixer mixer;
    public GameObject dogVisual;
    public SpriteRenderer mouth;
    public Sprite closed, half, open;

    public Vector3 closedScale = new Vector3(1.5f, 0.1f, 1f);
    public Vector3 halfScale = new Vector3(1.5f, 0.4f, 1f);
    public Vector3 openScale = new Vector3(1.5f, 0.9f, 1f);

    public float girlPitch = 1.65f;
    public float boyPitch = 1.45f;
    public float gain = 20f;

    public float gateThreshold = 0.01f;
    public float gateSmooth = 12f;

    AudioSource src;
    float[] micBuf = new float[256];
    float smooth;
    float gateVol = 0f;
    bool avatarOn = true;
    public float Level { get { return smooth; } }
    public bool Speaking { get; private set; }

    CharacterFace face;

    void Start()
    {
        src = GetComponent<AudioSource>();
        src.loop = true;
        src.volume = 0f;
        src.clip = Microphone.Start(null, true, 1, 44100);
        while (Microphone.GetPosition(null) <= 0) { }
        src.Play();
        SetPitch(girlPitch);
    }

    float GetMicLevel()
    {
        int start = Microphone.GetPosition(null) - micBuf.Length;
        if (start < 0) return 0f;
        src.clip.GetData(micBuf, start);
        float sum = 0f;
        foreach (float s in micBuf) sum += s * s;
        return Mathf.Sqrt(sum / micBuf.Length);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) { avatarOn = true; SetPitch(girlPitch); Show(true); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { avatarOn = true; SetPitch(boyPitch); Show(true); }
        if (Input.GetKeyDown(KeyCode.Escape)) { avatarOn = false; SetPitch(1f); Show(false); src.volume = 1f; }

        if (!avatarOn) return;

        float level = GetMicLevel();
        bool isOpen = level > gateThreshold;
        Speaking = isOpen;

        gateVol = Mathf.MoveTowards(gateVol, isOpen ? 1f : 0f, gateSmooth * Time.deltaTime);
        src.volume = gateVol;

        smooth = Mathf.Lerp(smooth, level * gain, 0.3f);

        if (face != null && face.face != null)
        {
            if (!isOpen)
                face.face.sprite = face.closed;
            else if (face.half != null && smooth < 0.25f)
                face.face.sprite = face.half;
            else
                face.face.sprite = smooth < 0.12f ? face.closed : face.open;
        }
        else if (mouth != null)
        {
            mouth.transform.localScale = !isOpen ? closedScale :
                (smooth < 0.25f ? halfScale : openScale);
        }
    }

    public void SetActiveCharacter(GameObject character)
    {
        dogVisual = character;
        face = character.GetComponent<CharacterFace>();
        mouth = null;
        var m = character.transform.Find("Mouth");
        if (m != null) mouth = m.GetComponent<SpriteRenderer>();
    }

    public void PauseForSelection()
    {
        if (src != null) src.volume = 0f;
        gateVol = 0f;
        enabled = false;
    }

    public void ResumeAvatar()
    {
        avatarOn = true;
        SetPitch(girlPitch);
        enabled = true;
    }

    void SetPitch(float p) { mixer.SetFloat("VoicePitch", p); }
    void Show(bool on) { if (dogVisual != null) dogVisual.SetActive(on); }
}