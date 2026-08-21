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

    bool LdSpHl()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                regs.SP = regs.HL;
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool LdHlSpPlusE()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(Operand.Imm8, out var value))
                    return false;
                regs.HL = (ushort)(regs.SP + (sbyte)value);
                regs.ZF = false;
                regs.NF = false;
                regs.HF = (0xf & regs.SP) + (0xf & value) > 0xf;
                regs.CF = (0xff & regs.SP) + value > 0xff;
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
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

    bool Add(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var result = regs.A + value;
        regs.A = (byte)result;
        regs.ZF = (0xff & result) == 0;
        regs.NF = false;
        regs.HF = (0xf & a) + (0xf & value) > 0xf;
        regs.CF = result > 0xff;
        return true;
    }

    bool AddHl(Operand src)
    {
        if (GetOperandKind(src) != OperandKind.Reg)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                var value = ReadReg16(src);
                var hl = regs.HL;
                var result = regs.HL + value;
                regs.HL = (ushort)result;
                regs.NF = false;
                regs.HF = (0xfff & hl) + (0xfff & value) > 0xfff;
                regs.CF = result > 0xffff;
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool AddSpE()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(Operand.Imm8, out var value))
                    return false;
                var sp = regs.SP;
                regs.SP = (ushort)(regs.SP + (sbyte)value);
                regs.ZF = false;
                regs.NF = false;
                regs.HF = (0xf & sp) + (0xf & value) > 0xf;
                regs.CF = (0xff & sp) + value > 0xff;
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 2;
                return false;
            case 2:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool Adc(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var cf = regs.CF ? 1 : 0;
        var result = regs.A + value + cf;
        regs.A = (byte)result;
        regs.ZF = (0xff & result) == 0;
        regs.NF = false;
        regs.HF = (0xf & a) + (0xf & value) + cf > 0xf;
        regs.CF = result > 0xff;
        return true;
    }

    bool Sub(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var result = regs.A - value;
        regs.A = (byte)result;
        regs.ZF = (0xff & result) == 0;
        regs.NF = true;
        regs.HF = (0xf & a) < (0xf & value);
        regs.CF = result < 0;
        return true;
    }

    bool Sbc(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var cf = regs.CF ? 1 : 0;
        var result = regs.A - (value + cf);
        regs.A = (byte)result;
        regs.ZF = (0xff & result) == 0;
        regs.NF = true;
        regs.HF = (0xf & a) < (0xf & value) + cf;
        regs.CF = result < 0;
        return true;
    }

    bool And(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var result = regs.A & value;
        regs.A = (byte)result;
        regs.ZF = result == 0;
        regs.NF = false;
        regs.HF = true;
        regs.CF = false;
        return true;
    }

    bool Or(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var result = regs.A | value;
        regs.A = (byte)result;
        regs.ZF = result == 0;
        regs.NF = false;
        regs.HF = false;
        regs.CF = false;
        return true;
    }

    bool Xor(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        if (!TryRead8(src, out var value))
            return false;
        var a = regs.A;
        var result = regs.A ^ value;
        regs.A = (byte)result;
        regs.ZF = result == 0;
        regs.NF = false;
        regs.HF = false;
        regs.CF = false;
        return true;
    }

    bool Cpl()
    {
        regs.A = (byte)~regs.A;
        regs.NF = true;
        regs.HF = true;
        return true;
    }

    bool Rlca()
    {
        var a = regs.A;
        var result = (a << 1) | ((a & 0x80) >> 7);
        regs.A = (byte)result;
        regs.ZF = false;
        regs.NF = false;
        regs.HF = false;
        regs.CF = (a & 0x80) > 0;
        return true;
    }

    bool Rla()
    {
        var a = regs.A;
        var result = (a << 1) | (regs.CF ? 0x1 : 0x0);
        regs.A = (byte)result;
        regs.ZF = false;
        regs.NF = false;
        regs.HF = false;
        regs.CF = (a & 0x80) > 0;
        return true;
    }

    bool Rrca()
    {
        var a = regs.A;
        var result = ((a & 0x1) << 7) | (a >> 1);
        regs.A = (byte)result;
        regs.ZF = false;
        regs.NF = false;
        regs.HF = false;
        regs.CF = (a & 0x1) > 0;
        return true;
    }

    bool Rra()
    {
        var a = regs.A;
        var result = (regs.CF ? 0x80 : 0x0) | (a >> 1);
        regs.A = (byte)result;
        regs.ZF = false;
        regs.NF = false;
        regs.HF = false;
        regs.CF = (a & 0x1) > 0;
        return true;
    }

    bool Rlc(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = (value << 1) | ((value & 0x80) >> 7);
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x80) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Rrc(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = ((value & 0x1) << 7) | (value >> 1);
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x1) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Rl(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = (value << 1) | (regs.CF ? 0x1 : 0x0);
                regs.ZF = (0xff & result) == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x80) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Rr(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = (regs.CF ? 0x80 : 0x0) | (value >> 1);
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x1) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Sla(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = value << 1;
                regs.ZF = (0xff & result) == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x80) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Sra(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = (value & 0x80) | (value >> 1);
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x1) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Srl(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = value >> 1;
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = (value & 0x1) > 0;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Swap(Operand src)
    {
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                var result = ((value & 0xf) << 4) | ((value & 0xf0) >> 4);
                regs.ZF = result == 0;
                regs.NF = false;
                regs.HF = false;
                regs.CF = false;
                ctx.InstructionTemp8 = (byte)result;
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

    bool Set(int bit, Operand src)
    {
        if (bit < 0 || 7 < bit)
            throw new ArgumentOutOfRangeException(nameof(bit));
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                ctx.InstructionTemp8 = (byte)(value | (1 << bit));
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

    bool Res(int bit, Operand src)
    {
        if (bit < 0 || 7 < bit)
            throw new ArgumentOutOfRangeException(nameof(bit));
        if (GetOperandKind(src) == OperandKind.Direct)
            throw new ArgumentOutOfRangeException(nameof(src));

        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead8(src, out var value))
                    return false;
                ctx.InstructionTemp8 = (byte)(value & ~(1 << bit));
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

    bool Jp()
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(Operand.Imm16, out var value))
                    return false;
                regs.PC = value;
                ctx.InstructionStep = 1;
                return false;
            case 1:
                ctx.InstructionStep = 0;
                return true;
            default:
                throw new InvalidOperationException();
        }
    }

    bool JpHl()
    {
        regs.PC = regs.HL;
        return true;
    }

    bool Jp(Cond cond)
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(Operand.Imm16, out var value))
                    return false;
                if (!Is(cond))
                    return true;
                regs.PC = value;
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
                var hi = (byte)(regs.PC >> 8);
                bus.Write(--regs.SP, hi);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var lo = (byte)(regs.PC & 0xff);
                bus.Write(--regs.SP, lo);
                regs.PC = ctx.InstructionTemp16;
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

    bool Call(Cond cond)
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!TryRead16(Operand.Imm16, out var value))
                    return false;
                if (!Is(cond))
                    return true;
                ctx.InstructionTemp16 = value;
                var hi = (byte)(regs.PC >> 8);
                bus.Write(--regs.SP, hi);
                ctx.InstructionStep = 1;
                return false;
            case 1:
                var lo = (byte)(regs.PC & 0xff);
                bus.Write(--regs.SP, lo);
                regs.PC = ctx.InstructionTemp16;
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

    bool Rst(ushort addr)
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
                regs.PC = addr;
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

    bool Ret(Cond cond)
    {
        switch (ctx.InstructionStep)
        {
            case 0:
                if (!Is(cond))
                {
                    ctx.InstructionStep = 4;
                    return false;
                }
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
                ctx.InstructionStep = 4;
                return false;
            case 4:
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

    bool Ccf()
    {
        regs.NF = false;
        regs.HF = false;
        regs.CF = !regs.CF;
        return true;
    }

    bool Scf()
    {
        regs.NF = false;
        regs.HF = false;
        regs.CF = true;
        return true;
    }

    bool Daa()
    {
        var a = regs.A;

        byte result;
        var cf = regs.CF;
        if (regs.NF)
        {
            var correction = 0;
            if (regs.HF)
                correction |= 0x06;
            if (regs.CF)
                correction |= 0x60;
            result = (byte)(a - correction);
        }
        else
        {
            var correction = 0;
            if (regs.HF || (a & 0x0f) > 0x09)
                correction |= 0x06;
            if (regs.CF || a > 0x99)
            {
                correction |= 0x60;
                cf = true;
            }
            result = (byte)(a + correction);
        }

        regs.A = result;
        regs.ZF = result == 0;
        regs.HF = false;
        regs.CF = cf;
        return true;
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

    bool Stop() => true;
}
