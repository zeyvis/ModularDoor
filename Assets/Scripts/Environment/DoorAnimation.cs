using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    [Header("Settings")]
    public float _speed = 5f; 
    public float _targetAngle = 90f; 

    private bool _isOpen = false; 
    private Coroutine _doorAnimation;

    private Quaternion _closedRotation;
    private Quaternion _openedRotation;

    private void Start()
    {
        
        _closedRotation = transform.rotation;

        
        _openedRotation = transform.rotation * Quaternion.Euler(0, _targetAngle, 0);
    }

    /// <summary>
    /// Use this function if you want to turn it on or off depending on the situation
    /// </summary>
    public void ToggleDoor()
    {
        if (_isOpen)
            CloseDoor();
        else
            OpenDoor();
    }

    public void OpenDoor()
    {
        
        if (!_isOpen)
        {
            if (_doorAnimation != null)
                StopCoroutine(_doorAnimation); 

            _doorAnimation = StartCoroutine(PlayAnimation(_openedRotation));
            _isOpen = true;
        }
    }

    public void CloseDoor()
    {
        
        if (_isOpen)
        {
            if (_doorAnimation != null)
                StopCoroutine(_doorAnimation); 

            _doorAnimation = StartCoroutine(PlayAnimation(_closedRotation));
            _isOpen = false;
        }
    }


    private IEnumerator PlayAnimation(Quaternion hedefRotasyon)
    {
        
        while (Quaternion.Angle(transform.rotation, hedefRotasyon) > 0.01f)
        {
            
            transform.rotation = Quaternion.Lerp(transform.rotation, hedefRotasyon, Time.deltaTime * _speed);
            yield return null; 
        }
        transform.rotation = hedefRotasyon;
    }
}