partial class Cpu
{
    bool TryWrite8(Operand dst, byte value)
    {
        var operandKind = GetOperandKind(dst);
        bool result;

        switch (operandKind)
        {
            case OperandKind.Reg:
                WriteReg8(dst, value);
                result = true;
                break;

            case OperandKind.Indirect:
                result = TryWriteIndirect(dst, value);
                break;

            case OperandKind.Direct:
                result = TryWriteDirect8(dst, value);
                break;

            case OperandKind.Imm:
                throw new ArgumentOutOfRangeException(nameof(dst));

            default:
                throw new InvalidOperationException();
        }

        if (result)
            ctx.OperandStep = 0;
        else
            ctx.OperandStep++;
        return result;

        void WriteReg8(Operand dst, byte value)
        {
            if (GetOperandSize(dst) != OperandSize.Bit8 |
                    GetOperandKind(dst) != OperandKind.Reg)
                throw new ArgumentOutOfRangeException(nameof(dst));

            switch (dst)
            {
                case Operand.A: regs.A = value; break;
                case Operand.B: regs.B = value; break;
                case Operand.C: regs.C = value; break;
                case Operand.D: regs.D = value; break;
                case Operand.E: regs.E = value; break;
                case Operand.H: regs.H = value; break;
                case Operand.L: regs.L = value; break;
                default: throw new InvalidOperationException();
            }
        }

        bool TryWriteIndirect(Operand dst, byte value)
        {
            if (GetOperandKind(dst) != OperandKind.Indirect)
                throw new ArgumentOutOfRangeException(nameof(dst));

            switch (ctx.OperandStep)
            {
                case 0:
                    var addr = dst switch
                    {
                        Operand.IndirectBC => regs.BC,
                        Operand.IndirectDE => regs.DE,
                        Operand.IndirectHL => regs.HL,
                        Operand.IndirectCFF => (ushort)(0xff00 | regs.C),
                        Operand.IndirectHLD => regs.HL--,
                        Operand.IndirectHLI => regs.HL++,
                        _ => throw new InvalidOperationException(),
                    };
                    bus.Write(addr, value);
                    return false;
                case 1:
                    return true;
            }

            throw new InvalidOperationException();
        }

        bool TryWriteDirect8(Operand dst, byte value)
        {
            if (GetOperandSize(dst) != OperandSize.Bit8 |
                    GetOperandKind(dst) != OperandKind.Direct)
                throw new ArgumentOutOfRangeException(nameof(dst));

            switch (ctx.OperandStep)
            {
                case 0:
                    ctx.OperandTemp8 = bus.Read(regs.PC++);
                    return false;
                case 1:
                    var lo = ctx.OperandTemp8;
                    if (dst == Operand.Direct8DFF)
                    {
                        var addr = (ushort)(0xff00 | lo);
                        bus.Write(addr, value);
                    }
                    else
                    {
                        var hi = bus.Read(regs.PC++);
                        ctx.OperandTemp16 = (ushort)((hi << 8) | lo);
                    }
                    return false;
                case 2:
                    if (dst == Operand.Direct8DFF)
                        return true;
                    else
                    {
                        bus.Write(ctx.OperandTemp16, value);
                        return false;
                    }
                case 3:
                    if (dst == Operand.Direct8DFF)
                        throw new InvalidOperationException();
                    return true;
            }

            throw new InvalidOperationException();
        }
    }

    bool TryWrite16(Operand dst, ushort value)
    {
        var operandKind = GetOperandKind(dst);
        bool result;

        switch (operandKind)
        {
            case OperandKind.Reg:
                WriteReg16(dst, value);
                result = true;
                break;

            case OperandKind.Direct:
                result = TryWriteDirect16(dst, value);
                break;

            case OperandKind.Imm:
            case OperandKind.Indirect:
                throw new ArgumentOutOfRangeException(nameof(dst));

            default:
                throw new InvalidOperationException();
        }

        if (result)
            ctx.OperandStep = 0;
        else
            ctx.OperandStep++;
        return result;

        void WriteReg16(Operand dst, ushort value)
        {
            if (GetOperandSize(dst) != OperandSize.Bit16 |
                    GetOperandKind(dst) != OperandKind.Reg)
                throw new ArgumentOutOfRangeException(nameof(dst));

            switch (dst)
            {
                case Operand.AF: regs.AF = value; break;
                case Operand.BC: regs.BC = value; break;
                case Operand.DE: regs.DE = value; break;
                case Operand.HL: regs.HL = value; break;
                case Operand.SP: regs.SP = value; break;
                default: throw new InvalidOperationException();
            }
        }

        bool TryWriteDirect16(Operand src, ushort value)
        {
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
                    {
                        var lo = (byte)(0xff & value);
                        bus.Write(ctx.OperandTemp16++, lo);
                        return false;
                    }
                case 3:
                    {
                        var hi = (byte)(value >> 8);
                        bus.Write(ctx.OperandTemp16, hi);
                        return false;
                    }
                case 4:
                    return true;
            }

            throw new InvalidOperationException();
        }
    }
}
