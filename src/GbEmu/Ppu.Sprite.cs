partial class Ppu
{
    readonly record struct Sprite
    {
        public int OamIndex { get; }
        public int Y { get; }
        public int X { get; }
        public byte TileIdx { get; }
        public bool BehindBg { get; }
        public bool YFlip { get; }
        public bool XFlip { get; }
        public bool Palette { get; }

        public Sprite(byte y, byte x, byte tileIdx, byte flags, int oamIndex)
        {
            OamIndex = oamIndex;
            Y = (int)y - 16;
            X = (int)x - 8;
            TileIdx = tileIdx;
            BehindBg = (flags & 0x80) > 0;
            YFlip = (flags & 0x40) > 0;
            XFlip = (flags & 0x20) > 0;
            Palette = (flags & 0x10) > 0;
        }
    }
}
