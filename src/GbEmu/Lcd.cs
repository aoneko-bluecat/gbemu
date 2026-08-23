using SDL3;

class Lcd : IDisposable
{
    readonly nint window, renderer, texture;
    readonly byte[] rgbBuffer = new byte[Ppu.LcdWidth * Ppu.LcdHeight * 3];

    public Lcd(int scale)
    {
        if (!SDL.CreateWindowAndRenderer(
            "GbEmu",
            Ppu.LcdWidth * scale,
            Ppu.LcdHeight * scale,
            0,
            out window,
            out renderer
        ))
            throw new InvalidOperationException(SDL.GetError());

        texture = SDL.CreateTexture(
                renderer,
                SDL.PixelFormat.RGB24,
                SDL.TextureAccess.Streaming,
                Ppu.LcdWidth,
                Ppu.LcdHeight
            );
        if (texture == 0)
            throw new InvalidOperationException(SDL.GetError());

        if (!SDL.SetTextureScaleMode(texture, SDL.ScaleMode.Nearest))
            throw new InvalidOperationException(SDL.GetError());
    }

    public void Dispose()
    {
        SDL.DestroyTexture(texture);
        SDL.DestroyRenderer(renderer);
        SDL.DestroyWindow(window);
    }

    public void Draw(ReadOnlySpan<byte> pixels)
    {
        for (var i = 0; i < pixels.Length; i++)
        {
            var color = (byte)(pixels[i] switch
            {
                0b00 => 0xff,
                0b01 => 0xaa,
                0b10 => 0x55,
                0b11 => 0x00,
                _ => throw new ArgumentOutOfRangeException(nameof(pixels)),
            });

            var idx = i * 3;
            rgbBuffer[idx] = color;
            rgbBuffer[idx + 1] = color;
            rgbBuffer[idx + 2] = color;
        }

        bool result;
        unsafe
        {
            fixed (byte* ptr = rgbBuffer)
            {
                result = SDL.UpdateTexture(texture, (nint)null, (nint)ptr, Ppu.LcdWidth * 3);
            }
        }
        if (!result)
            throw new InvalidOperationException(SDL.GetError());

        if (!SDL.RenderClear(renderer))
            throw new InvalidOperationException(SDL.GetError());

        if (!SDL.RenderTexture(renderer, texture, (nint)null, (nint)null))
            throw new InvalidOperationException(SDL.GetError());

        if (!SDL.RenderPresent(renderer))
            throw new InvalidOperationException(SDL.GetError());
    }
}
