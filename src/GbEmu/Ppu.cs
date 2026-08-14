partial class Ppu
{
    readonly Vram vram = new();
    readonly Oam oam = new();

    Mode mode = Mode.OamScan;
    enum Mode
    {
        HBlank = 0x0,
        VBlank = 0x1,
        OamScan = 0x2,
        Drawing = 0x3,
    }

    public byte Lcdc { get; set; }
    const byte PpuEnable = 1 << 7;
    const byte WindowTileMap = 1 << 6;
    const byte WindowEnable = 1 << 5;
    const byte TileDataAddressingMode = 1 << 4;
    const byte BgTileMap = 1 << 3;
    const byte SpriteSize = 1 << 2;
    const byte SpriteEnable = 1 << 1;
    const byte BgWindowEnable = 1 << 0;

    byte _stat;
    public byte Stat
    {
        get => (byte)(0x80 | _stat | (int)mode);
        set => _stat = (byte)((0xf8 & value) | (LycEqLy & _stat));
    }
    const byte LycEqLyInt = 1 << 6;
    const byte OamScanInt = 1 << 5;
    const byte VBlankInt = 1 << 4;
    const byte HBlankInt = 1 << 3;
    const byte LycEqLy = 1 << 2;

    public byte Scy { get; set; }
    public byte Scx { get; set; }

    public byte Ly { get; private set; }

    public byte Lyc { get; set; }

    public byte Bgp { get; set; }
    public byte Obp0 { get; set; }
    public byte Obp1 { get; set; }

    public byte Wy { get; set; }
    public byte Wx { get; set; }

    public byte ReadVram(ushort addr) =>
        mode == Mode.Drawing ? (byte)0xff : vram.Read(addr);
    public byte ReadOam(ushort addr) =>
        mode == Mode.OamScan || mode == Mode.Drawing ? (byte)0xff : vram.Read(addr);

    public void WriteVram(ushort addr, byte value)
    {
        if (mode != Mode.Drawing) vram.Write(addr, value);
    }
    public void WriteOam(ushort addr, byte value)
    {
        if (mode != Mode.OamScan && mode != Mode.Drawing) oam.Write(addr, value);
    }
}
