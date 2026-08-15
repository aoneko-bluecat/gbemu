partial class Ppu
{
    int remainingCycles;
    Mode mode = Mode.OamScan;

    enum Mode
    {
        HBlank = 0x0,
        VBlank = 0x1,
        OamScan = 0x2,
        Drawing = 0x3,
    }
}
