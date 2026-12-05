using UnityEngine;

[System.Serializable]
public class AgeGroup
{
    public string name;
    public GameObject panel;
    public GameObject[] characters;
}

public class CharacterSelector : MonoBehaviour
{
    public GameObject homeScreen;
    public GameObject ageScreen;
    public GameObject selectionScreen;
    public GameObject backControls;
    public AgeGroup[] ageGroups;
    public MicAvatar micAvatar;

    int currentGroup = 0;

    void Start() { ShowHome(); }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) ShowSelection();
        if (Input.GetKeyDown(KeyCode.F2)) ShowHome();
        if (Input.GetKeyDown(KeyCode.F5)) ShowAge();
    }

    void HideAllCharacters()
    {
        foreach (var g in ageGroups)
            foreach (var c in g.characters)
                if (c != null) c.SetActive(false);
    }

    void HideScreens()
    {
        if (homeScreen != null) homeScreen.SetActive(false);
        if (ageScreen != null) ageScreen.SetActive(false);
        if (selectionScreen != null) selectionScreen.SetActive(false);
        if (backControls != null) backControls.SetActive(false);
    }

    public void ShowHome()
    {
        HideAllCharacters();
        HideScreens();
        if (homeScreen != null) homeScreen.SetActive(true);
        micAvatar.PauseForSelection();
    }

    public void ShowAge()
    {
        HideAllCharacters();
        HideScreens();
        if (ageScreen != null) ageScreen.SetActive(true);
        micAvatar.PauseForSelection();
    }

    // 0 = 5-10, 1 = 11-14, 2 = 15-17
    public void SelectAge(int group)
    {
        if (group < 0 || group >= ageGroups.Length) return;
        currentGroup = group;

        if (ageGroups[group].characters.Length == 1)
            Choose(0);
        else
            ShowSelection();
    }

    public void ShowSelection()
    {
        if (ageGroups[currentGroup].characters.Length == 1)
        {
            ShowAge();
            return;
        }

        HideAllCharacters();
        HideScreens();
        selectionScreen.SetActive(true);
        for (int i = 0; i < ageGroups.Length; i++)
            if (ageGroups[i].panel != null)
                ageGroups[i].panel.SetActive(i == currentGroup);
        micAvatar.PauseForSelection();
    }

    public void Choose(int index)
    {
        var chars = ageGroups[currentGroup].characters;
        if (index < 0 || index >= chars.Length) return;

        HideScreens();
        if (backControls != null) backControls.SetActive(true);

        foreach (var g in ageGroups)
            foreach (var c in g.characters)
                if (c != null) c.SetActive(false);

        chars[index].SetActive(true);
        micAvatar.SetActiveCharacter(chars[index]);
        micAvatar.ResumeAvatar();
    }
}