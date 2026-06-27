using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour,IInteractable
{
    [Tooltip("Which message will be displayed on the panel?")]
    [SerializeField] private string _infoText;
    [Tooltip("Select the type of key this is obtained in the player inventory")]
    [SerializeField] private KeyTypeSO _keyType;
    [SerializeField] private PlayerInventory _playerInventory;

    public void GetInteract()
    {
        InteractionEvents.TriggerInteractionStarted(_infoText);
    }
    public void OutInteract()
    {
        InteractionEvents.TriggerInteractionEnded();
    }
    public void Interact()
    {
        _playerInventory.AddKey(_keyType);
        OutInteract();

        //I recommend using an object pool system, depending on the size of the project
        Destroy(gameObject);
    }
}
