class Gameboy
{
    readonly Cpu cpu;
    readonly Ppu ppu;
    readonly Peripherals peripherals;
    readonly Timer timer;
    readonly Interrupts interrupts;

    public const int CpuClockHz = 4194304;
    public const int MCycleClock = 4;

    public ReadOnlySpan<Byte> PixelBuffer => ppu.PixelBuffer;

    public Gameboy(BootRom bootRom, Cartridge cartridge)
    {
        interrupts = new Interrupts();
        ppu = new Ppu(interrupts);
        timer = new Timer(interrupts);
        peripherals = new Peripherals(bootRom, cartridge, ppu, timer, interrupts);
        cpu = new Cpu(peripherals, interrupts);
    }

    public bool EmulateCycle()
    {
        cpu.EmulateCycle();
        peripherals.EmulateCycle();
        timer.EmulateCycle();
        return ppu.EmulateCycle();
    }
}
