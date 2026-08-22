partial class Ppu
{
    public byte Lcdc { get; set; }
    bool PpuEnable => (Lcdc & (1 << 7)) > 0;
    bool WindowTileMap => (Lcdc & (1 << 6)) > 0;
    bool WindowEnable => (Lcdc & (1 << 5)) > 0;
    bool TileDataAddressingMode => (Lcdc & (1 << 4)) > 0;
    bool BgTileMap => (Lcdc & (1 << 3)) > 0;
    bool SpriteSize => (Lcdc & (1 << 2)) > 0;
    bool SpriteEnable => (Lcdc & (1 << 1)) > 0;
    bool BgWindowEnable => (Lcdc & (1 << 0)) > 0;

    byte stat;
    public byte Stat
    {
        get => (byte)(0x80 | stat | (int)mode);
        set => stat = (byte)((value & 0xf8) | (stat & (1 << 2)));
    }
    bool LycEqLyInt => (stat & (1 << 6)) > 0;
    bool OamScanInt => (stat & (1 << 5)) > 0;
    bool VBlankInt => (stat & (1 << 4)) > 0;
    bool HBlankInt => (stat & (1 << 3)) > 0;
    bool LycEqLy => (stat & (1 << 2)) > 0;

    public byte Scy { get; set; }
    public byte Scx { get; set; }

    public byte Ly
    {
        get;
        private set
        {
            field = value;
            UpdateLycFrag();
        }
    }
    public byte Lyc
    {
        get;
        set
        {
            field = value;
            UpdateLycFrag();
        }
    }
    void UpdateLycFrag()
    {
        const byte LycFrag = 1 << 2;
        if (Ly == Lyc)
        {
            stat |= LycFrag;
            if (LycEqLyInt) interrupts.Irq(InterruptKind.Stat);
        }
        else
            stat &= unchecked((byte)(~LycFrag));
    }

    public byte Bgp { get; set; }
    public byte Obp0 { get; set; }
    public byte Obp1 { get; set; }

    public byte Wy { get; set; }
    public byte Wx { get; set; }
    byte Wty { get; set; }
}
