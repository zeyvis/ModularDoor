using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour,IInteractable
{
    [SerializeField] private PlayerInventory _playerInventory;
    [SerializeField] private KeyTypeSO _requiredKeyType;
    [SerializeField] private DoorAnimation _doorAnimation;
    [SerializeField] private string _infoText;


    private bool _isLocked = true;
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
        if (_isLocked)
        {
            if (_playerInventory.HasKey(_requiredKeyType))
            {
                _isLocked = false;

                _playerInventory.RemoveKey(_requiredKeyType, 1);

                _doorAnimation.ToggleDoor();

            }
            else
            {
                InteractionEvents.TriggerInteractionStarted(_requiredKeyType.name + " key is needed to open the door.");
            }
        }
        else
        {
            _doorAnimation.ToggleDoor();
        }
    }
}

