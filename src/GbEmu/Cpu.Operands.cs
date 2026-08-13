partial class Cpu
{
    enum OperandKind
    {
        Reg, Imm, Indirect, Direct
    }

    enum Operand8
    {
        A, B, C, D, E, F, H, L,
        Imm,
        IndirectSP,
        IndirectPC,
        IndirectAF,
        IndirectBC,
        IndirectDE,
        IndirectHL,
        Direct
    }

    static OperandKind GetOperandKind(Operand8 opr) => opr switch
    {
        Operand8.Imm
            => OperandKind.Imm,
        Operand8.Direct
            => OperandKind.Direct,
        Operand8.IndirectSP or
        Operand8.IndirectPC or
        Operand8.IndirectAF or
        Operand8.IndirectBC or
        Operand8.IndirectDE or
        Operand8.IndirectHL
            => OperandKind.Indirect,
        Operand8.A or
        Operand8.B or
        Operand8.C or
        Operand8.D or
        Operand8.E or
        Operand8.F or
        Operand8.H or
        Operand8.L
            => OperandKind.Reg,
        _ => throw new ArgumentOutOfRangeException(nameof(opr))
    };

    enum Operand16
    {
        SP, PC, AF, BC, DE, HL,
        Imm,
        Direct
    }

    static OperandKind GetOperandKind(Operand16 opr) => opr switch
    {
        Operand16.Imm
            => OperandKind.Imm,
        Operand16.Direct
            => OperandKind.Direct,
        Operand16.SP or
        Operand16.PC or
        Operand16.AF or
        Operand16.BC or
        Operand16.DE or
        Operand16.HL
            => OperandKind.Reg,
        _ => throw new ArgumentOutOfRangeException(nameof(opr))
    };
}
