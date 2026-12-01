using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public GameObject selectionScreen;   // Canvas (seçim ekranı)
    public GameObject[] characters;      // Char1 ... Char6
    public MicAvatar micAvatar;          // Controller üzerindeki MicAvatar

    void Start()
    {
        // Seçim sırasında hiçbir karakter görünmesin
        foreach (var c in characters)
            if (c != null) c.SetActive(false);

        selectionScreen.SetActive(true);

        // Seçim sırasında ses çıkışı kapalı, ağız/ses kodu durur
        var src = micAvatar.GetComponent<AudioSource>();
        if (src != null) src.volume = 0f;
        micAvatar.enabled = false;
    }

    // Her buton bunu çağırır: 0, 1, 2, 3, 4, 5
    public void Choose(int index)
    {
        Debug.Log("Choose çağrıldı: " + index);
        if (index < 0 || index >= characters.Length) return;

        selectionScreen.SetActive(false);

        for (int i = 0; i < characters.Length; i++)
            if (characters[i] != null) characters[i].SetActive(i == index);

        micAvatar.SetActiveCharacter(characters[index]);
        micAvatar.enabled = true;
    }
}
