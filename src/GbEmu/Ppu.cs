partial class Ppu
{
    readonly Vram vram = new();
    readonly Oam oam = new();

    const int LcdWidth = 160;
    const int LcdHeight = 144;
    readonly Byte[,] Buffer = new Byte[LcdWidth, LcdHeight];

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
                if (++Ly < 153)
                {
                    SetMode(Mode.VBlank);
                    return false;
                }
                else
                {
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
        var rowLo = vram.Read(addr++);
        var rowHi = vram.Read(addr);
        var lo = (byte)((rowLo >> (7 - col)) & 0b1);
        var hi = (byte)((rowHi >> (7 - col)) & 0b1);
        return (byte)((hi << 1) | lo);
    }

    int GetTileIdx(bool tileMap, int row, int col)
    {
        var startAddr = (ushort)(0x1800 | (tileMap ? 0b1 << 10 : 0));
        var addr = (ushort)(startAddr | (row << 5) | col);
        var data = vram.Read(addr);
        return TileDataAddressingMode ? (sbyte)data + 0x100 : data;
    }

    void RenderBg()
    {
        if (!BgWindowEnable) return;
        var y = Scy + Ly;
        for (var i = 0; i < LcdWidth; i++)
        {
            var x = Scx + i;
            var tileIdx = GetTileIdx(BgTileMap, y >> 3, x >> 3);
            var pixel = GetPixel(tileIdx, y & 0x7, x & 0x7);
            Buffer[Ly, i] = ((Bgp >> (pixel << 1)) & 0x3) switch
            {
                0b00 => 0xff,
                0b01 => 0xaa,
                0b10 => 0x55,
                0x11 => 0x00,
                _ => throw new InvalidOperationException(),
            };
        }
    }
}
