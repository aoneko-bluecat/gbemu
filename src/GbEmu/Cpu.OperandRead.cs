partial class Cpu
{
    bool TryRead8(Operand src, out byte value)
    {
        var operandKind = GetOperandKind(src);
        bool result;

        switch (operandKind)
        {
            case OperandKind.Reg:
                value = ReadReg8(src);
                result = true;
                break;

            case OperandKind.Imm:
                result = TryReadImm8(out value);
                break;

            case OperandKind.Indirect:
                result = TryReadIndirect(src, out value);
                break;

            case OperandKind.Direct:
                result = TryReadDirect8(src, out value);
                break;

            default:
                throw new InvalidOperationException();
        }

        if (result)
            ctx.OperandStep = 0;
        else
            ctx.OperandStep++;
        return result;

        byte ReadReg8(Operand src)
        {
            if (GetOperandSize(src) != OperandSize.Bit8 |
                    GetOperandKind(src) != OperandKind.Reg)
                throw new ArgumentOutOfRangeException(nameof(src));

            return src switch
            {
                Operand.A => regs.A,
                Operand.B => regs.B,
                Operand.C => regs.C,
                Operand.D => regs.D,
                Operand.E => regs.E,
                Operand.H => regs.H,
                Operand.L => regs.L,
                _ => throw new InvalidOperationException(),
            };
        }

        bool TryReadImm8(out byte value)
        {
            value = 0;
            switch (ctx.OperandStep)
            {
                case 0:
                    ctx.OperandTemp8 = bus.Read(regs.PC++);
                    return false;
                case 1:
                    value = ctx.OperandTemp8;
                    return true;
            }

            throw new InvalidOperationException();
        }

        bool TryReadIndirect(Operand src, out byte value)
        {
            if (GetOperandKind(src) != OperandKind.Indirect)
                throw new ArgumentOutOfRangeException(nameof(src));

            value = 0;
            switch (ctx.OperandStep)
            {
                case 0:
                    var addr = src switch
                    {
                        Operand.IndirectBC => regs.BC,
                        Operand.IndirectDE => regs.DE,
                        Operand.IndirectHL => regs.HL,
                        Operand.IndirectCFF => (ushort)(0xff00 | regs.C),
                        Operand.IndirectHLD => regs.HL--,
                        Operand.IndirectHLI => regs.HL++,
                        _ => throw new InvalidOperationException(),
                    };
                    ctx.OperandTemp8 = bus.Read(addr);
                    return false;
                case 1:
                    value = ctx.OperandTemp8;
                    return true;
            }

            throw new InvalidOperationException();
        }

        bool TryReadDirect8(Operand src, out byte value)
        {
            if (GetOperandSize(src) != OperandSize.Bit8 |
                    GetOperandKind(src) != OperandKind.Direct)
                throw new ArgumentOutOfRangeException(nameof(src));

            value = 0;
            switch (ctx.OperandStep)
            {
                case 0:
                    ctx.OperandTemp8 = bus.Read(regs.PC++);
                    return false;
                case 1:
                    var lo = ctx.OperandTemp8;
                    if (src == Operand.Direct8DFF)
                    {
                        var addr = (ushort)(0xff00 | lo);
                        ctx.OperandTemp8 = bus.Read(addr);
                    }
                    else
                    {
                        var hi = bus.Read(regs.PC++);
                        ctx.OperandTemp16 = (ushort)((hi << 8) | lo);
                    }
                    return false;
                case 2:
                    if (src == Operand.Direct8DFF)
                    {
                        value = ctx.OperandTemp8;
                        return true;
                    }
                    else
                    {
                        ctx.OperandTemp8 = bus.Read(ctx.OperandTemp16);
                        return false;
                    }
                case 3:
                    if (src == Operand.Direct8DFF)
                        throw new InvalidOperationException();
                    value = ctx.OperandTemp8;
                    return true;
            }

            throw new InvalidOperationException();
        }
    }

    bool TryRead16(Operand src, out ushort value)
    {
        var operandKind = GetOperandKind(src);
        bool result;

        switch (operandKind)
        {
            case OperandKind.Reg:
                value = ReadReg16(src);
                result = true;
                break;

            case OperandKind.Imm:
                result = TryReadImm16(out value);
                break;

            case OperandKind.Direct:
                result = TryReadDirect16(out value);
                break;

            case OperandKind.Indirect:
                throw new ArgumentOutOfRangeException(nameof(src));

            default:
                throw new InvalidOperationException();
        }

        if (result)
            ctx.OperandStep = 0;
        else
            ctx.OperandStep++;
        return result;

        ushort ReadReg16(Operand src)
        {
            if (GetOperandSize(src) != OperandSize.Bit16 |
                    GetOperandKind(src) != OperandKind.Reg)
                throw new ArgumentOutOfRangeException(nameof(src));

            return src switch
            {
                Operand.AF => regs.AF,
                Operand.BC => regs.BC,
                Operand.DE => regs.DE,
                Operand.HL => regs.HL,
                Operand.SP => regs.SP,
                _ => throw new InvalidOperationException(),
            };
        }

        bool TryReadImm16(out ushort value)
        {
            value = 0;
            switch (ctx.OperandStep)
            {
                case 0:
                    ctx.OperandTemp8 = bus.Read(regs.PC++);
                    return false;
                case 1:
                    var lo = ctx.OperandTemp8;
                    var hi = bus.Read(regs.PC++);
                    ctx.OperandTemp16 = (ushort)((hi << 8) | lo);
                    return false;
                case 2:
                    value = ctx.OperandTemp16;
                    return true;
            }

            throw new InvalidOperationException();
        }

        bool TryReadDirect16(out ushort value)
        {
            value = 0;
            switch (ctx.OperandStep)
            {
                case 0:
                    ctx.OperandTemp8 = bus.Read(regs.PC++);
                    return false;
                case 1:
                    {
                        var lo = ctx.OperandTemp8;
                        var hi = bus.Read(regs.PC++);
                        ctx.OperandTemp16 = (ushort)((hi << 8) | lo);
                        return false;
                    }
                case 2:
                    ctx.OperandTemp8 = bus.Read(ctx.OperandTemp16++);
                    return false;
                case 3:
                    {
                        var lo = ctx.OperandTemp8;
                        var hi = bus.Read(ctx.OperandTemp16);
                        ctx.OperandTemp16 = (ushort)((hi << 8) | lo);
                        return false;
                    }
                case 4:
                    value = ctx.OperandTemp16;
                    return true;
            }

            throw new InvalidOperationException();
        }
    }

}
