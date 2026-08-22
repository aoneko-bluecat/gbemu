class Timer
{
    readonly Interrupts interrupts;
    ushort div;
    bool overflow;

    public byte Div
    {
        get => (byte)((0xff00 & div) >> 8);
        set => div = 0;
    }

    public byte Tima
    {
        get;
        set
        {
            if (!overflow) field = value;
        }
    }

    public byte Tma { get; set; }

    public byte Tac
    {
        get => (byte)(0xf8 | field);
        set => field = (byte)(0xf8 | value);
    }

    public Timer(Interrupts interrupts)
    {
        this.interrupts = interrupts;
    }

    public void EmulateCycle()
    {
        if (overflow)
        {
            Tima = Tma;
            interrupts.Irq = Interrupts.InterruptKind.Timer;
            overflow = false;
        }

        div += 4;

        if (TimaInc && ++Tima == 0) overflow = true;
    }

    bool TimaInc
    {
        get
        {
            if ((Tac & 0x4) == 0) return false;
            var interval = (Tac & 0x3) switch
            {
                0x0 => 1024,
                0x1 => 16,
                0x2 => 64,
                0x3 => 256,
                _ => throw new InvalidOperationException(),
            };
            return div % interval == 0;
        }
    }
}
