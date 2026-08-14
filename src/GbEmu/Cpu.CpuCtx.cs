partial class Cpu
{
    class CpuCtx
    {
        public byte Opcode { get; set; }
        public bool Cb { get; set; }

        public int InstructionStep { get; set; }
        public byte InstructionTemp8 { get; set; }
        public ushort InstructionTemp16 { get; set; }

        public int OperandStep { get; set; }
        public byte OperandTemp8 { get; set; }
        public ushort OperandTemp16 { get; set; }
    }
}
