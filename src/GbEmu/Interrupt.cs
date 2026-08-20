class Interrupts
{
    public byte IE { get; set; }
    public byte IF { get; set; }

    public InterruptKind Irq
    {
        get
        {
            var pending = (0x1f & IE & IF);
            return (InterruptKind)(pending & -pending);
        }
        set => IF |= (byte)value;
    }

    [Flags]
    public enum InterruptKind : byte
    {
        None = 0,
        Vblank = 1 << 0,
        Stat = 1 << 1,
        Timer = 1 << 2,
        Serial = 1 << 3,
        Joypad = 1 << 4,
    }
}
