partial class Ppu
{
    readonly Interrupts interrupts;
    readonly Vram vram = new();
    readonly Oam oam = new();

    public const int LcdWidth = 160;
    public const int LcdHeight = 144;

    public ReadOnlySpan<Byte> PixelBuffer => buffer;

    public Ppu(Interrupts interrupts)
    {
        this.interrupts = interrupts;
    }

    public bool EmulateCycle()
    {
        if (!PpuEnable) return false;
        if (--remainingCycles > 0) return false;

        switch (mode)
        {
            case Mode.HBlank:
                if (++Ly < 144)
                    SetMode(Mode.OamScan);
                else
                    SetMode(Mode.VBlank);
                return false;
            case Mode.VBlank:
                if (++Ly < 154)
                {
                    SetMode(Mode.VBlank);
                    return false;
                }
                else
                {
                    Ly = 0;
                    Wty = 0;
                    SetMode(Mode.OamScan);
                    return true;
                }
            case Mode.OamScan:
                SetMode(Mode.Drawing);
                return false;
            case Mode.Drawing:
                Render();
                SetMode(Mode.HBlank);
                return false;
        }
        throw new InvalidOperationException();

        void SetMode(Mode mode)
        {
            var changed = this.mode != mode;
            this.mode = mode;

            remainingCycles = mode switch
            {
                Mode.HBlank => 51,
                Mode.VBlank => 114,
                Mode.OamScan => 20,
                Mode.Drawing => 43,
                _ => throw new ArgumentOutOfRangeException(nameof(mode)),
            };

            if (!changed) return;

            switch (mode)
            {
                case Mode.HBlank:
                    if (HBlankInt)
                        interrupts.Irq(InterruptKind.Stat);
                    break;
                case Mode.VBlank:
                    interrupts.Irq(InterruptKind.Vblank);
                    if (VBlankInt)
                        interrupts.Irq(InterruptKind.Stat);
                    break;
                case Mode.OamScan:
                    if (OamScanInt)
                        interrupts.Irq(InterruptKind.Stat);
                    break;
            }
        }
    }
}
