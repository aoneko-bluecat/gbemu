partial class Cpu
{
    readonly Peripherals bus;
    Registers regs = new();
    CpuCtx ctx = new();

    public Cpu(Peripherals bus)
    {
        this.bus = bus;
    }

    public void EmulateCycle()
    {
        var completed = DecodeAndExecute();
        if (completed) Fetch();
    }

    void Fetch()
    {
        ctx.Opcode = bus.Read(regs.PC++);
    }
}
