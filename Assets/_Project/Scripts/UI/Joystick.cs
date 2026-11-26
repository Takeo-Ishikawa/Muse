using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    using UnityEngine.EventSystems;
    public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] RectTransform background;
        [SerializeField] RectTransform knob;
        [SerializeField] float radius = 80f;
        public Vector2 Direction { get; private set; }
        Vector2 origin;
        public void OnPointerDown(PointerEventData eventData)
        {
            origin = eventData.position;
            if (background != null) background.position = origin;
            OnDrag(eventData);
        }
        public void OnDrag(PointerEventData eventData)
        {
            Vector2 offset = eventData.position - origin;
            if (offset.magnitude > radius) offset = offset.normalized * radius;
            if (knob != null) knob.anchoredPosition = offset;
            Direction = offset / radius;
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            Direction = Vector2.zero;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
        }
    }
}
