partial class Ppu
{
    readonly byte[] buffer = new byte[LcdWidth * LcdHeight];

    readonly bool[] bgOpaque = new bool[LcdWidth];
    readonly Sprite[] spriteBuffer = new Sprite[10];
    readonly (byte pixel, bool written, bool behindBg)[] spriteLineBuffer = new (byte, bool, bool)[LcdWidth];

    void Render()
    {
        Array.Clear(bgOpaque);
        Array.Clear(spriteLineBuffer);
        RenderBg();
        if (RenderWindow()) Wty++;
        RenderSprite();

        void RenderBg()
        {
            if (!BgWindowEnable) return;
            var ty = (byte)(Scy + Ly);
            for (var lx = 0; lx < LcdWidth; lx++)
            {
                var tx = (byte)(Scx + lx);
                var tileIdx = GetTileIdx(BgTileMap, ty >> 3, tx >> 3);
                var pixel = GetPixel(tileIdx, ty & 0x7, tx & 0x7);
                buffer[Ly * LcdWidth + lx] = (byte)((Bgp >> (pixel << 1)) & 0b11);
                bgOpaque[lx] = pixel != 0b00;
            }
        }

        bool RenderWindow()
        {
            if (!BgWindowEnable || !WindowEnable || Ly < Wy) return false;
            var ty = Wty;
            var windowRendered = false;
            for (var lx = 0; lx < LcdWidth; lx++)
            {
                var tx = lx - (Wx - 7);
                if (tx < 0) continue;
                var tileIdx = GetTileIdx(WindowTileMap, ty >> 3, tx >> 3);
                var pixel = GetPixel(tileIdx, ty & 0x7, tx & 0x7);
                buffer[Ly * LcdWidth + lx] = (byte)((Bgp >> (pixel << 1)) & 0b11);
                windowRendered = true;
                bgOpaque[lx] = pixel != 0b00;
            }
            return windowRendered;
        }

        void RenderSprite()
        {
            if (!SpriteEnable) return;


            var size = SpriteSize ? 16 : 8;
            var count = 0;
            for (var i = 0; i < 40 && count < spriteBuffer.Length; i++)
            {
                var sprite = oam.GetSprite(i);
                if (Ly < sprite.Y || sprite.Y + size <= Ly) continue;
                spriteBuffer[count++] = sprite;
            }

            spriteBuffer.AsSpan(0, count).Sort(static (a, b) =>
            {
                var result = a.X.CompareTo(b.X);
                return result != 0 ? result : a.OamIndex.CompareTo(b.OamIndex);
            });

            for (var i = count - 1; i >= 0; i--)
            {
                var sprite = spriteBuffer[i];
                var sy = Ly - sprite.Y;
                if (sprite.YFlip) sy = size - 1 - sy;

                for (var j = 0; j < 8; j++)
                {
                    var lx = sprite.X + j;
                    if (lx < 0 || LcdWidth <= lx) continue;

                    var sx = j;
                    if (sprite.XFlip) sx = 7 - sx;

                    var tileIdx = SpriteSize ? sprite.TileIdx & 0xfe : sprite.TileIdx;
                    if (SpriteSize && sy >= 8)
                        tileIdx++;

                    var pixel = GetPixel(tileIdx, sy & 0x7, sx);
                    if (pixel == 0) continue;

                    var palette = sprite.Palette ? Obp1 : Obp0;
                    spriteLineBuffer[lx] = ((byte)((palette >> (pixel << 1)) & 0b11), true, sprite.BehindBg);
                }
            }

            for (var lx = 0; lx < LcdWidth; lx++)
            {
                var tup = spriteLineBuffer[lx];
                if (!tup.written) continue;
                if (!tup.behindBg || !bgOpaque[lx])
                    buffer[Ly * LcdWidth + lx] = tup.pixel;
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
    }
}
