using Microsoft.Xna.Framework.Input;

namespace FlappyBird
{
    public static class InputHelper
    {
        private static KeyboardState currentKeyboard;
        private static KeyboardState previousKeyboard;
        private static MouseState currentMouse;
        private static MouseState previousMouse;

        public static void Update()
        {
            previousKeyboard = currentKeyboard;
            previousMouse = currentMouse;

            currentKeyboard = Keyboard.GetState();
            currentMouse = Mouse.GetState();
        }

        public static bool IsKeyPressed(Keys key)
        {
            return currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        }

        public static bool IsMouseClicked()
        {
            return currentMouse.LeftButton == ButtonState.Pressed
                && previousMouse.LeftButton == ButtonState.Released;
        }

        public static bool IsFlapPressed()
        {
            return IsKeyPressed(Keys.Space)
                || IsKeyPressed(Keys.Up)
                || IsKeyPressed(Keys.W)
                || IsMouseClicked();
        }
    }
}
