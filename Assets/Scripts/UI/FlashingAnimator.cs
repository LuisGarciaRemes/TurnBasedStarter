using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlashingAnimator : MonoBehaviour
{
    [SerializeField, Range(0, 1)]
    private float m_MaxAlpha;
    private Image m_Image;

    void Start()
    {
        m_Image = GetComponent<Image>();
    }

    public void Flash()
    {
        var tempColor = m_Image.color;
        if (m_Image.color.a == m_MaxAlpha)
        {
            tempColor.a = 0f;
        }
        else
        {
            tempColor.a = m_MaxAlpha;
        }
        m_Image.color = tempColor;
    }

    public void Reset()
    {
        var tempColor = m_Image.color;
        tempColor.a = 0f;
        m_Image.color = tempColor;
    }
}
