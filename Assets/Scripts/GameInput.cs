using UnityEngine;
using UnityEngine.InputSystem;

namespace JumpItemGame
{
    /// <summary>
    /// このプロジェクトは新しい Input System（activeInputHandler = 1）なので
    /// 旧 UnityEngine.Input は使えない。キーボード / ゲームパッドを直接ポーリングする薄いラッパー。
    /// </summary>
    public static class GameInput
    {
        public static float MoveX
        {
            get
            {
                float x = 0f;
                var k = Keyboard.current;
                if (k != null)
                {
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
                }
                var g = Gamepad.current;
                if (g != null)
                {
                    x += g.leftStick.x.ReadValue();
                    if (g.dpad.left.isPressed) x -= 1f;
                    if (g.dpad.right.isPressed) x += 1f;
                }
                return Mathf.Clamp(x, -1f, 1f);
            }
        }

        public static bool JumpPressed
        {
            get
            {
                var k = Keyboard.current;
                if (k != null && (k.spaceKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame))
                    return true;
                var g = Gamepad.current;
                return g != null && (g.buttonSouth.wasPressedThisFrame || g.leftShoulder.wasPressedThisFrame);
            }
        }

        public static bool JumpHeld
        {
            get
            {
                var k = Keyboard.current;
                if (k != null && (k.spaceKey.isPressed || k.upArrowKey.isPressed || k.wKey.isPressed))
                    return true;
                var g = Gamepad.current;
                return g != null && g.buttonSouth.isPressed;
            }
        }

        public static bool RestartPressed
        {
            get
            {
                var k = Keyboard.current;
                if (k != null && k.rKey.wasPressedThisFrame) return true;
                var g = Gamepad.current;
                return g != null && g.selectButton.wasPressedThisFrame;
            }
        }
    }
}
