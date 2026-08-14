partial class Cpu
{
    enum OperandKind
    {
        Reg, Imm, Indirect, Direct
    }

    enum OperandSize
    {
        Bit8, Bit16
    }

    enum Operand
    {
        A, B, C, D, E, H, L,
        Imm8,
        IndirectBC,
        IndirectDE,
        IndirectHL,
        IndirectCFF,
        IndirectHLD,
        IndirectHLI,
        Direct8D,
        Direct8DFF,

        AF, BC, DE, HL, SP,
        Imm16,
        Direct16
    }

    static OperandSize GetOperandSize(Operand opr) => opr switch
    {
        Operand.A or
        Operand.B or
        Operand.C or
        Operand.D or
        Operand.E or
        Operand.H or
        Operand.L or
        Operand.Imm8 or
        Operand.IndirectBC or
        Operand.IndirectDE or
        Operand.IndirectHL or
        Operand.IndirectCFF or
        Operand.IndirectHLD or
        Operand.IndirectHLI or
        Operand.Direct8D or
        Operand.Direct8DFF
            => OperandSize.Bit8,
        Operand.AF or
        Operand.BC or
        Operand.DE or
        Operand.HL or
        Operand.SP or
        Operand.Imm16 or
        Operand.Direct16
            => OperandSize.Bit16,
        _ => throw new ArgumentOutOfRangeException(nameof(opr))
    };

    static OperandKind GetOperandKind(Operand opr) => opr switch
    {
        Operand.Imm8 or
        Operand.Imm16
            => OperandKind.Imm,
        Operand.Direct8D or
        Operand.Direct8DFF or
        Operand.Direct16
            => OperandKind.Direct,
        Operand.IndirectBC or
        Operand.IndirectDE or
        Operand.IndirectHL or
        Operand.IndirectCFF or
        Operand.IndirectHLD or
        Operand.IndirectHLI
            => OperandKind.Indirect,
        Operand.A or
        Operand.B or
        Operand.C or
        Operand.D or
        Operand.E or
        Operand.H or
        Operand.L or
        Operand.AF or
        Operand.BC or
        Operand.DE or
        Operand.HL or
        Operand.SP
            => OperandKind.Reg,
        _ => throw new ArgumentOutOfRangeException(nameof(opr))
    };

    enum Cond
    {
        NZ, Z, NC, C
    }

    bool Is(Cond cond) => cond switch
    {
        Cond.NZ => !regs.ZF,
        Cond.Z => regs.ZF,
        Cond.NC => !regs.CF,
        Cond.C => regs.CF,
        _ => throw new ArgumentOutOfRangeException(nameof(cond)),
    };
}
