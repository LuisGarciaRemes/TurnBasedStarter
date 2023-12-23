using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonPlus : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField]
    private UnityEvent m_OnSelected;
    [SerializeField]
    private UnityEvent m_OnDeselected;
    [SerializeField]
    private UnityEvent m_OnDisable;

    public void OnSelect(BaseEventData eventData)
    {
        m_OnSelected.Invoke();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        m_OnDeselected.Invoke();
    }

    public void OnDisable()
    {
        m_OnDisable.Invoke();
    }
}
