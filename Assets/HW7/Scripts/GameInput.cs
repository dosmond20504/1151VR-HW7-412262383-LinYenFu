using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace HW7 {
public static class GameInput {
    public static float Horizontal() {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return 0;
        return ((k.rightArrowKey.isPressed || k.dKey.isPressed) ? 1 : 0)
             - ((k.leftArrowKey.isPressed || k.aKey.isPressed) ? 1 : 0);
#elif ENABLE_LEGACY_INPUT_MANAGER
        return (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1 : 0)
             - (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? 1 : 0);
#else
        return 0;
#endif
    }
    public static bool RestartPressed() {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.R);
#else
        return false;
#endif
    }
}}
