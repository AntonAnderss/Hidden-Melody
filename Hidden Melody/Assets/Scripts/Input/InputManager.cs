/* Author: Anton Andersson */
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Switches inbetween input action maps
/// </summary>
public class InputManager : MonoBehaviour
{
    [Header("Action Maps")]
    [SerializeField] string gameplayName = "Gameplay";
    [SerializeField] string minigameName = "Minigame";
    [SerializeField] string dialogueName = "Dialogue";

    [Header("References")]
    [SerializeField] InputActionAsset actions;
    [SerializeField] PlayerInput Input;

    private void Start()
    {
        Input = GetComponent<PlayerInput>();
        Input.actions = actions;

        SetMapToDialogue();
        SetMapToMinigame();
        SetMapToGameplay();
    }

    void ChangeMap(string mapName)
    {
        Input.SwitchCurrentActionMap(mapName);
    }

    public void SetMapToGameplay() { ChangeMap(gameplayName); }
    public void SetMapToMinigame() { ChangeMap(minigameName); }
    public void SetMapToDialogue() { ChangeMap(dialogueName ); }

    public void SeeActiveMaps()
    {
        InputActionAsset actions = Input.actions;
        string s = $"There are {actions.actionMaps.Count} maps\n";

        foreach (InputActionMap map in actions.actionMaps)
        {
            s += $"{map.name}: {map.enabled}\n";
        }

        Debug.Log(s);
    }
}
