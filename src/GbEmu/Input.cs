using SDL3;

static class Input
{
    public static bool TryGetInput(SDL.Scancode scancode, out Button button)
    {
        switch (scancode)
        {
            case SDL.Scancode.Up:
                button = Button.Up; return true;
            case SDL.Scancode.Down:
                button = Button.Down; return true;
            case SDL.Scancode.Left:
                button = Button.Left; return true;
            case SDL.Scancode.Right:
                button = Button.Right; return true;
            case SDL.Scancode.Z:
                button = Button.A; return true;
            case SDL.Scancode.X:
                button = Button.B; return true;
            case SDL.Scancode.Return:
                button = Button.Start; return true;
            case SDL.Scancode.Tab:
                button = Button.Select; return true;
        }

        button = default;
        return false;
    }
}
