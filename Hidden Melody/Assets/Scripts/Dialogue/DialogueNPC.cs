using System;
using UnityEngine;

public class DialogueNPC : MonoBehaviour
{
    [SerializeField] DialogueData data;


    public void StartDialogue()
    {
        DialogueSystem dialogueSystem = FindAnyObjectByType<DialogueSystem>();
        dialogueSystem.StartDialogue(this, data);
        Debug.Log("Starting Dialogue");
    }


    /* Debug */
    void LogDialogue(string npc, string dialogue)
    {
        Debug.Log($"{npc}: {dialogue}");
    }
}
