using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
   [Serializable]
   public struct KeyEvent
   {
        public KeyCode key;
        public UnityEvent onEvent;
   }

    [Serializable]
    public struct Menu
    {
        public string key;
        public string parentKey;
        public UnityEvent onActivateMenu;
        public UnityEvent onDeactivateMenu;
    }

    [SerializeField]
    private KeyEvent[] m_Events;
    [SerializeField]
    private Menu[] m_Menus;
    [SerializeField]
    private string m_TopMenuKey;

    private string m_CurrKey = "";
    private string m_ParentKey = "";
    private Dictionary<string, Menu> m_MenuDictionary = new Dictionary<string, Menu>();

    private void Start()
    {
        foreach (var menu in m_Menus)
        {
            m_MenuDictionary.Add(menu.key, menu);
            if (m_TopMenuKey != menu.key)
            {
                menu.onDeactivateMenu.Invoke();
            }
        }

        SwitchMenu(m_TopMenuKey);
    }

    public void Back()
    {
        if (m_CurrKey != m_TopMenuKey)
        {
            SwitchMenu(m_ParentKey);
        }
    }

    public void Pause()
    {
        if(Time.timeScale == 1)
        {
            Time.timeScale = 0;
            Debug.Log("Pressed pause");
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    public void SwitchMenu(string inKey)
    {
        if (m_MenuDictionary.TryGetValue(m_CurrKey, out var currMenu))
        {
            Debug.Log("deactivate: " + m_CurrKey);
            currMenu.onDeactivateMenu.Invoke();
        }

         m_CurrKey = inKey;

        if(m_MenuDictionary.TryGetValue(inKey, out var inMenu))
        {
            Debug.Log("activate: " + m_CurrKey);
            inMenu.onActivateMenu.Invoke();
            m_ParentKey = inMenu.parentKey;
        }

    }

    public void SelectAndEnable(Button inButton)
    {
        inButton.gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(inButton.gameObject);
    }

    private void Update()
    {
        foreach(var keyEvent in m_Events )
        {
            if(Input.GetKeyDown(keyEvent.key))
            {
                keyEvent.onEvent.Invoke();
            }
        }
    }
}
