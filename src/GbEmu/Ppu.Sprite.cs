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

        public Sprite(uint sprite, int oamIndex)
        {
            OamIndex = oamIndex;
            Y = (int)((sprite & 0xff00_0000) >> 24) - 16;
            X = (int)((sprite & 0x00ff_0000) >> 16) - 8;
            TileIdx = (byte)((sprite & 0x0000_ff00) >> 8);
            BehindBg = (sprite & 0x80) > 0;
            YFlip = (sprite & 0x40) > 0;
            XFlip = (sprite & 0x20) > 0;
            Palette = (sprite & 0x10) > 0;
        }
    }
}
