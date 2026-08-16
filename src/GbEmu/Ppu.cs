partial class Ppu
{
    readonly Vram vram = new();
    readonly Oam oam = new();

    public const int LcdWidth = 160;
    public const int LcdHeight = 144;

    readonly Byte[] buffer = new Byte[LcdWidth * LcdHeight];
    public ReadOnlySpan<Byte> PixelBuffer => buffer;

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
                    SetMode(Mode.OamScan);
                    return true;
                }
            case Mode.OamScan:
                SetMode(Mode.Drawing);
                return false;
            case Mode.Drawing:
                RenderBg();
                SetMode(Mode.HBlank);
                return false;
        }
        throw new InvalidOperationException();

        void SetMode(Mode mode)
        {
            this.mode = mode;
            remainingCycles = mode switch
            {
                Mode.HBlank => 51,
                Mode.VBlank => 114,
                Mode.OamScan => 20,
                Mode.Drawing => 43,
                _ => throw new ArgumentOutOfRangeException(nameof(mode)),
            };
        }
    }

    byte GetPixel(int tileIdx, int row, int col)
    {
        var addr = (ushort)((tileIdx << 4) | (row << 1));
        var rowLo = vram.Read(addr);
        var rowHi = vram.Read((ushort)(addr + 1));
        var lo = (byte)((rowLo >> (7 - col)) & 0b1);
        var hi = (byte)((rowHi >> (7 - col)) & 0b1);
        return (byte)((hi << 1) | lo);
    }

    int GetTileIdx(bool tileMap, int row, int col)
    {
        var startAddr = (ushort)(0x1800 | (tileMap ? 0b1 << 10 : 0));
        var addr = (ushort)(startAddr | (row << 5) | col);
        var data = vram.Read(addr);
        return TileDataAddressingMode ? data : (sbyte)data + 0x100;
    }

    void RenderBg()
    {
        if (!BgWindowEnable) return;
        var y = (byte)(Scy + Ly);
        for (var i = 0; i < LcdWidth; i++)
        {
            var x = (byte)(Scx + i);
            var tileIdx = GetTileIdx(BgTileMap, y >> 3, x >> 3);
            var pixel = GetPixel(tileIdx, y & 0x7, x & 0x7);
            buffer[Ly * LcdWidth + i] = (byte)((Bgp >> (pixel << 1)) & 0b11);
        }
    }
}
