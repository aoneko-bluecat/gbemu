partial class Cpu
{
    bool Nop() => true;

    bool Ld8(Operand dst, Operand src)
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                ctx.InstructionTemp8 = value;
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite8(dst, ctx.InstructionTemp8))
                    return false;
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Ld16(Operand dst, Operand src)
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(src, out var value))
                    return false;
                ctx.InstructionTemp16 = value;
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite16(dst, ctx.InstructionTemp16))
                    return false;
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Cp(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        regs.ZF = regs.A == value;
        regs.NF = true;
        regs.HF = (0xf & regs.A) < (0xf & value);
        regs.CF = regs.A < value;
        return true;
    }

    bool Inc8(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                regs.ZF = value == 0xff;
                regs.NF = false;
                regs.HF = (0xf & value) == 0xf;
                ctx.InstructionTemp8 = (byte)(value + 1);
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite8(src, ctx.InstructionTemp8))
                    return false;
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Inc16(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(src, out var value))
                    return false;
                ctx.InstructionTemp16 = (ushort)(value + 1);
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite16(src, ctx.InstructionTemp16))
                    return false;
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Dec8(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                regs.ZF = value == 0x01;
                regs.NF = true;
                regs.HF = (0xf & value) == 0x0;
                ctx.InstructionTemp8 = (byte)(value - 1);
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite8(src, ctx.InstructionTemp8))
                    return false;
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Dec16(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(src, out var value))
                    return false;
                ctx.InstructionTemp16 = (ushort)(value - 1);
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite16(src, ctx.InstructionTemp16))
                    return false;
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Rl(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = (byte)((value << 1) | (regs.CF ? 0x1 : 0x0));
                regs.CF = (value & 0x80) > 0;
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                ctx.InstructionTemp8 = result;
                ctx.InstructionStep = 1;
                goto case 1;
            case 1:
                if (!TryWrite8(src, ctx.InstructionTemp8))
                    return false;
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Bit(int bit, Operand src)
    {
        if (bit < 0 || 7 < bit)
            throw new ArgumentOutOfRangeException(nameof(bit));
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        regs.ZF = ((value >> bit) & 0x1) == 0;
        regs.NF = false;
        regs.HF = true;
        return true;
    }

    bool Push(Operand src)
    {
        if (GetOperandKind(src) != OperandKind.Reg)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                ctx.InstructionTemp16 = ReadReg16(src);
                var hi = (byte)(ctx.InstructionTemp16 >> 8);
                bus.Write(--regs.SP, hi);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var lo = (byte)(ctx.InstructionTemp16 & 0xff);
                bus.Write(--regs.SP, lo);
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 3;
                return false;
            case 3:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Pop(Operand dst)
    {
        if (GetOperandKind(dst) != OperandKind.Reg)
            throw new ArgumentOutOfRangeException(nameof(dst));

        switch (ctx.InstructionStep)
        {
            case 0:
                ctx.InstructionTemp8 = bus.Read(regs.SP++);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var hi = bus.Read(regs.SP++);
                var lo = ctx.InstructionTemp8;
                WriteReg16(dst, (ushort)((hi << 8) | lo));
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Jr()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(Operand.Imm8, out var value))
                    return false;
                regs.PC = (ushort)(regs.PC + (sbyte)value);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Jr(Cond cond)
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(Operand.Imm8, out var value))
                    return false;
                if (!Is(cond))
                    return true;
                regs.PC = (ushort)(regs.PC + (sbyte)value);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Call()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(Operand.Imm16, out var value))
                    return false;
                ctx.InstructionTemp16 = value;
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var hi = (byte)(regs.PC >> 8);
                bus.Write(--regs.SP, hi);
                ctx.InstructionStep = 2;
                return false;
            case 2:
                var lo = (byte)(regs.PC & 0xff);
                bus.Write(--regs.SP, lo);
                regs.PC = ctx.InstructionTemp16;
                ctx.InstructionStep = 3;
                return false;
            case 3:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Ret()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                ctx.InstructionTemp8 = bus.Read(regs.SP++);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var hi = bus.Read(regs.SP++);
                var lo = ctx.InstructionTemp8;
                regs.PC = (ushort)((hi << 8) | lo);
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 3;
                return false;
            case 3:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Reti()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                ctx.InstructionTemp8 = bus.Read(regs.SP++);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var hi = bus.Read(regs.SP++);
                var lo = ctx.InstructionTemp8;
                regs.PC = (ushort)((hi << 8) | lo);
                regs.IME = true;
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 3;
                return false;
            case 3:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Ei()
    {
        ctx.ImeEnableDelay = 2;
        return true;
    }

    bool Di()
    {
        regs.IME = false;
        return true;
    }

    bool Halt() => interrupts.Irq != Interrupts.InterruptKind.None;
}
