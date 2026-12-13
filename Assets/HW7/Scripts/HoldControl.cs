using UnityEngine;
using UnityEngine.EventSystems;
namespace HW7 {
public class HoldControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
    public PlayerController player;
    public int direction = -1;
    int activePointer = int.MinValue;
    public void OnPointerDown(PointerEventData data) {
        if (activePointer != int.MinValue) return;
        activePointer = data.pointerId; player.SetHeld(direction,true);
    }
    public void OnPointerUp(PointerEventData data) { if (data.pointerId == activePointer) Release(); }
    public void OnPointerExit(PointerEventData data) { if (data.pointerId == activePointer) Release(); }
    void OnDisable() { Release(); }
    void OnApplicationFocus(bool focus) { if (!focus) Release(); }
    void Release() { activePointer = int.MinValue; if (player) player.SetHeld(direction,false); }
}}
