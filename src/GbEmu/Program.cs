using System.Diagnostics;
using SDL3;

static class Program
{
    const int SamplingRate = 48000;

    static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("usage: gbemu <boot-rom-path> <cartridge-rom-path>");
            return 1;
        }

        byte[] bootRomBin, cartridgeRomBin;
        try
        {
            bootRomBin = File.ReadAllBytes(args[0]);
            cartridgeRomBin = File.ReadAllBytes(args[1]);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Failed to read boot rom: {e.Message}");
            return 1;
        }

        var bootRom = new BootRom(bootRomBin);
        var cartridge = new Cartridge(cartridgeRomBin);
        var gameboy = new Gameboy(bootRom, cartridge);

        var audioBuffer = new float[1024];

        if (!SDL.Init(SDL.InitFlags.Video | SDL.InitFlags.Audio))
            throw new InvalidOperationException(SDL.GetError());

        try
        {
            using var lcd = new Lcd(4);
            using var audio = new Audio(SamplingRate);

            var previous = Stopwatch.GetTimestamp();
            var accMCycles = 0d;
            var accAudio = 0L;
            var audioBufferIndex = 0;
            while (true)
            {
                while (SDL.PollEvent(out var e))
                {
                    var eventType = (SDL.EventType)e.Type;
                    if (eventType is SDL.EventType.Quit) return 0;
                    if (eventType is SDL.EventType.KeyDown or SDL.EventType.KeyUp)
                    {
                        if (!Input.TryGetInput(e.Key.Scancode, out var button))
                            continue;
                        gameboy.SetButton(button, eventType == SDL.EventType.KeyDown);
                    }
                }

                var current = Stopwatch.GetTimestamp();
                var elapsed = Stopwatch.GetElapsedTime(previous, current);
                previous = current;

                accMCycles += Gameboy.CpuClockHz * elapsed.TotalSeconds / Gameboy.MCycleClock;
                var mCycle = (int)accMCycles;
                accMCycles -= mCycle;

                for (var i = 0; i < mCycle; i++)
                {
                    var render = gameboy.EmulateCycle();
                    if (render) lcd.Draw(gameboy.PixelBuffer);

                    accAudio += SamplingRate * Gameboy.MCycleClock;

                    while (accAudio >= Gameboy.CpuClockHz)
                    {
                        accAudio -= Gameboy.CpuClockHz;

                        audioBuffer[audioBufferIndex++] = gameboy.LeftOutput;
                        audioBuffer[audioBufferIndex++] = gameboy.RightOutput;

                        if (audioBufferIndex == audioBuffer.Length)
                        {
                            audio.Submit(audioBuffer);
                            audioBufferIndex = 0;
                        }
                    }
                }

                Thread.Sleep(1);
            }
        }
        finally
        {
            SDL.Quit();
        }
    }
}
