partial class Cpu
{
    readonly Peripherals bus;
    readonly Interrupts interrupts;
    readonly Registers regs = new();
    readonly CpuCtx ctx = new();

    public Cpu(Peripherals bus, Interrupts interrupts)
    {
        this.bus = bus;
        this.interrupts = interrupts;
    }

    public void EmulateCycle()
    {
        bool completed;
        if (ctx.Interrupt)
            completed = CallIsr();
        else
        {
            completed = DecodeAndExecute();
            if (completed) UpdateImeDelay();
        }

        if (completed) Fetch();

        void Fetch()
        {
            ctx.Interrupt = regs.IME && GetIrq() != InterruptKind.None;
            if (!ctx.Interrupt)
                ctx.Opcode = bus.Read(regs.PC++);
        }

        void UpdateImeDelay()
        {
            if (ctx.ImeEnableDelay > 0 && --ctx.ImeEnableDelay == 0)
                regs.IME = true;
        }

        bool CallIsr()
        {
            switch (ctx.InstructionStep)
            {
                case 0:
                    var hi = (byte)(regs.PC >> 8);
                    bus.Write(--regs.SP, hi);
                    ctx.InstructionStep = 1;
                    return false;
                case 1:
                    var lo = (byte)(regs.PC & 0xff);
                    bus.Write(--regs.SP, lo);
                    var irq = GetIrq();
                    regs.PC = irq switch
                    {
                        InterruptKind.Vblank => 0x0040,
                        InterruptKind.Stat => 0x0048,
                        InterruptKind.Timer => 0x0050,
                        InterruptKind.Serial => 0x0058,
                        InterruptKind.Joypad => 0x0060,
                        InterruptKind.None =>
                            throw new InvalidOperationException("Irq is not requested."),
                        _ => throw new InvalidOperationException(
                                $"Unknown interrupt kind: 0x{(byte)irq:X2}"),
                    };
                    interrupts.IF &= (byte)~irq;
                    regs.IME = false;
                    ctx.InstructionStep = 2;
                    return false;
                case 2:
                    ctx.InstructionStep = 3;
                    return false;
                case 3:
                    ctx.InstructionStep = 4;
                    return false;
                case 4:
                    ctx.InstructionStep = 0;
                    return true;
                default:
                    throw new InvalidOperationException();
            }
        }
    }

    InterruptKind GetIrq()
    {
        var pending = (0x1f & interrupts.IE & interrupts.IF);
        return (InterruptKind)(pending & -pending);
    }
}
