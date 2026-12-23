using Microsoft.Xna.Framework.Input;

namespace FlappyBird
{
    // Reads the keyboard and the mouse
    public static class InputHelper
    {
        private static KeyboardState currentKeyboard;
        private static KeyboardState previousKeyboard;
        private static MouseState currentMouse;
        private static MouseState previousMouse;

        // Keeps the old state and reads the new one
        public static void Update()
        {
            previousKeyboard = currentKeyboard;
            previousMouse = currentMouse;

            currentKeyboard = Keyboard.GetState();
            currentMouse = Mouse.GetState();
        }

        // True only in the frame the key goes down, not while it is held
        public static bool IsKeyPressed(Keys key)
        {
            return currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        }

        public static bool IsMouseClicked()
        {
            return currentMouse.LeftButton == ButtonState.Pressed
                && previousMouse.LeftButton == ButtonState.Released;
        }

        // Any of these keys makes the bird flap or starts the game
        public static bool IsFlapPressed()
        {
            return IsKeyPressed(Keys.Space)
                || IsKeyPressed(Keys.Up)
                || IsKeyPressed(Keys.W)
                || IsMouseClicked();
        }
    }
}
