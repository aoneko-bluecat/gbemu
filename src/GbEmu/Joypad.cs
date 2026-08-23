class Joypad
{
    readonly Interrupts interrupts;

    byte reg = 0xcf;
    byte actionState = 0xf;
    byte directionState = 0xf;

    public Joypad(Interrupts interrupts)
    {
        this.interrupts = interrupts;
    }

    public byte Read() => (byte)(0xc0 | reg);
    public void Write(byte value)
    {
        reg = (byte)(0xc0 | (0x30 & value) | (0x0f & reg));
        UpdateRegLower();
    }

    public void SetButton(Button button, bool pressed)
    {
        var mask = (byte)(button switch
        {
            Button.A or Button.Right => 0x1,
            Button.B or Button.Left => 0x2,
            Button.Select or Button.Up => 0x4,
            Button.Start or Button.Down => 0x8,
            _ => throw new ArgumentOutOfRangeException(nameof(button)),
        });

        var isAction = button is Button.A or Button.B or Button.Select or Button.Start;

        if (isAction)
        {
            if (pressed)
                actionState &= (byte)~mask;
            else
                actionState |= mask;
        }
        else
        {
            if (pressed)
                directionState &= (byte)~mask;
            else
                directionState |= mask;
        }

        UpdateRegLower();
    }

    void UpdateRegLower()
    {
        var oldLower = (byte)(0xf & reg);
        var newLower = 0xff;
        if ((0x20 & reg) == 0) newLower &= actionState;
        if ((0x10 & reg) == 0) newLower &= directionState;

        reg = (byte)((0xf0 & reg) | newLower);
        if ((0xf & oldLower & ~newLower) != 0)
            interrupts.Irq(InterruptKind.Joypad);
    }
}
