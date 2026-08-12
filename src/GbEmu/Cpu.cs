class Cpu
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
        ctx.Cb = false;
    }

    bool DecodeAndExecute()
    {
        return ctx.Opcode switch
        {
            0x00 => Nop(),
            _ => throw new NotImplementedException($"Not implemented: {ctx.Opcode}"),
        };
    }

    bool Nop() => true;
}
