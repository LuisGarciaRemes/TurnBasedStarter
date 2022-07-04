using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RectResizer : MonoBehaviour
{
    [SerializeField]
    private Vector2 m_SetResize;
    private Vector2 m_OriginalSize;
    private RectTransform m_Rect;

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

    public void Resize(Vector2 inVector)
    {
        if (m_Rect != null)
        {
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,inVector.x);
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, inVector.y);
        }
    }

    public void Resize()
    {
        if (m_Rect != null)
        {
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, m_SetResize.x);
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_SetResize.y);
        }
    }

    public void ResetSize()
    {
        if (m_Rect != null)
        {
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, m_OriginalSize.x);
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, m_OriginalSize.y);
        }
    }
}
