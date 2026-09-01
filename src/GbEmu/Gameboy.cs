class Gameboy
{
    readonly Cpu cpu;
    readonly Ppu ppu;
    readonly Apu apu;
    readonly Peripherals peripherals;
    readonly Timer timer;
    readonly Joypad joypad;
    readonly Interrupts interrupts;

    public const int CpuClockHz = 4194304;
    public const int MCycleClock = 4;

    public ReadOnlySpan<Byte> PixelBuffer => ppu.PixelBuffer;
    public float LeftOutput => apu.LeftOutput;
    public float RightOutput => apu.RightOutput;

    public Gameboy(BootRom bootRom, Cartridge cartridge)
    {
        interrupts = new Interrupts();
        ppu = new Ppu(interrupts);
        apu = new Apu();
        timer = new Timer(interrupts);
        joypad = new Joypad(interrupts);
        peripherals = new Peripherals(bootRom, cartridge, ppu, apu, timer, joypad, interrupts);
        cpu = new Cpu(peripherals, interrupts);
    }

    public bool EmulateCycle()
    {
        cpu.EmulateCycle();
        apu.EmulateCycle();
        peripherals.EmulateCycle();
        timer.EmulateCycle();
        return ppu.EmulateCycle();
    }

    public void SetButton(Button button, bool pressed) => joypad.SetButton(button, pressed);
}
