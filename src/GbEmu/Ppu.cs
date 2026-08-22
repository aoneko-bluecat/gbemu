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
            this.mode = mode;
            switch (mode)
            {
                case Mode.HBlank:
                    remainingCycles = 51;
                    if (HBlankInt)
                        interrupts.Irq(InterruptKind.Stat);
                    break;
                case Mode.VBlank:
                    remainingCycles = 114;
                    interrupts.Irq(InterruptKind.Vblank);
                    if (VBlankInt)
                        interrupts.Irq(InterruptKind.Stat);
                    break;
                case Mode.OamScan:
                    remainingCycles = 20;
                    if (OamScanInt)
                        interrupts.Irq(InterruptKind.Stat);
                    break;
                case Mode.Drawing:
                    remainingCycles = 43;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }
    }
}
