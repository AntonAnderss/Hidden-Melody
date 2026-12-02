using System;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    [SerializeField] GameObject interactText;

    [SerializeField] UnityEvent onInteract;
    [SerializeField] InputActionReference interact;

    bool PlayerInTrigger = false;

    void Start() { HideText(); }

    private void OnEnable() { interact.action.started += Interact; }
    private void OnDisable() { interact.action.started -= Interact; }

    private void OnTriggerEnter(Collider other)
    {
        // Enables Interaction
        if (other.tag == "Player") {
            ShowText();
            PlayerInTrigger = true;
        }            
    }

    private void OnTriggerExit(Collider other)
    {
        // Disables Interaction
        if (other.tag == "Player")
        {
            HideText();
            PlayerInTrigger = false;
        }
    }

    void Interact(InputAction.CallbackContext obj)
    {
        if (!PlayerInTrigger)
            return;

        onInteract.Invoke();
    }

    void ShowText() { if(interactText != null) interactText.SetActive(true); }
    void HideText() { if (interactText != null) interactText.SetActive(false); }
}
