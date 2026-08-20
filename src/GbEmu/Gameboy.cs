class Gameboy
{
    readonly Cpu cpu;
    readonly Ppu ppu;
    readonly Peripherals peripherals;
    readonly Interrupts interrupts;

    public const int CpuClockHz = 4194304;
    public const int MCycleClock = 4;

    public ReadOnlySpan<Byte> PixelBuffer => ppu.PixelBuffer;

    public Gameboy(BootRom bootRom, Cartridge cartridge)
    {
        ppu = new Ppu();
        interrupts = new Interrupts();
        peripherals = new Peripherals(bootRom, cartridge, ppu, interrupts);
        cpu = new Cpu(peripherals, interrupts);
    }

    public bool EmulateCycle()
    {
        cpu.EmulateCycle();
        return ppu.EmulateCycle();
    }
}
