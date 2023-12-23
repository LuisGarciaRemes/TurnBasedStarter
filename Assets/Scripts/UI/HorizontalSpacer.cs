using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HorizontalSpacer : MonoBehaviour
{
    [SerializeField]
    private RectTransform[] m_OtherTransforms;
    [SerializeField]
    private float m_MaxWidth;
    private RectTransform m_Rect;

    private void Start()
    {
        m_Rect = GetComponent<RectTransform>();
        UpdateWidth();
    }

    public void UpdateWidth()
    {
        if(m_Rect != null)
        {
            float width = 0f;
            foreach(var other in m_OtherTransforms)
            {
                if(other.gameObject.activeSelf)
                    width += other.rect.size.x;
            }
            
            m_Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,m_MaxWidth - width);
        }
    }
}
