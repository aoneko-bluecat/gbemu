class Gameboy
{
    readonly Cpu cpu;
    readonly Ppu ppu;
    readonly Peripherals peripherals;

    public const int CpuClockHz = 4194304;
    public const int MCycleClock = 4;

    public ReadOnlySpan<Byte> PixelBuffer => ppu.PixelBuffer;

    public Gameboy(BootRom bootRom, Cartridge cartridge)
    {
        ppu = new Ppu();
        peripherals = new Peripherals(bootRom, cartridge, ppu);
        cpu = new Cpu(peripherals);
    }

    public bool EmulateCycle()
    {
        cpu.EmulateCycle();
        return ppu.EmulateCycle();
    }
}
