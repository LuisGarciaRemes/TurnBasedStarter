using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RectResizer : MonoBehaviour
{
    [SerializeField]
    private Vector2 m_MaxSize;
    [SerializeField]
    private float m_OscillateRate = 0f;
    [SerializeField]
    private UnityEvent m_OnResize;
    private Vector2 m_OriginalSize;
    private RectTransform m_Rect;
    private float m_Timer = 0f;
    private bool m_ShouldOscillate = false;
    private bool m_Enlarge = true;

    void Start()
    {
        m_Rect = GetComponent<RectTransform>();

        if (m_Rect == null)
            Debug.LogError("Object has no RectTransform",gameObject);

        if (m_Rect != null)
        {
            m_OriginalSize = m_Rect.rect.size;
        }
    }

    public void ResizeToMax()
    {
        if (m_Rect != null)
        {
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, m_MaxSize.x);
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_MaxSize.y);
            m_Enlarge = false;
            m_Timer = 0f;

            if(m_OscillateRate > 0)
            {
                m_ShouldOscillate = true;
            }

            m_OnResize.Invoke();
        }
    }

    public void ResizeToOriginal()
    {
        if (m_Rect != null)
        {
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, m_OriginalSize.x);
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_OriginalSize.y);
            m_Enlarge = true;
            m_Timer = 0f;

            if (m_OscillateRate > 0)
            {
                m_ShouldOscillate = true;
            }

            m_OnResize.Invoke();
        }
    }

    public void Resize(RectTransform inRect)
    {
        m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, inRect.rect.size.x);
        m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, inRect.rect.size.y);
        m_OnResize.Invoke();
    }

    public void ResetSize()
    {
        ResizeToOriginal();
        m_ShouldOscillate = false;
        m_Enlarge = true;
    }

    private void Update()
    {
        if(m_ShouldOscillate)
        {
            if(m_Timer >= m_OscillateRate)
            {
                if(m_Enlarge)
                {
                    ResizeToMax();
                }
                else
                {
                    ResizeToOriginal();
                }              
            }
            else
            {
                m_Timer += Time.deltaTime;
            }
        }
    }
}
