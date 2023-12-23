using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InputManager : MonoBehaviour
{
    public enum EventType {KeyDown,KeyUp,Key};
    [Serializable]
    public struct KeyEvent
    {
        public KeyCode key;
        public EventType type;
        public UnityEvent onEvent;
    }

    [SerializeField]
    private KeyEvent[] m_Events;

    private void Update()
    {
        foreach (var keyEvent in m_Events)
        {
            switch(keyEvent.type)
            {
                case EventType.Key:
                    if (Input.GetKey(keyEvent.key))
                        keyEvent.onEvent.Invoke();
                    break;
                case EventType.KeyDown:
                    if (Input.GetKeyDown(keyEvent.key))
                        keyEvent.onEvent.Invoke();
                    break;
                case EventType.KeyUp:
                    if (Input.GetKeyUp(keyEvent.key))
                        keyEvent.onEvent.Invoke();
                    break;
            }
        }
    }
}
