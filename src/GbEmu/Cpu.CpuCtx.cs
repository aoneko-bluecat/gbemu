partial class Cpu
{
    class CpuCtx
    {
        public byte Opcode { get; set; } = 0x00;
        public bool Cb { get; set; } = false;
        public bool Interrupt { get; set; } = false;

        public int ImeEnableDelay { get; set; }

        public int InstructionStep { get; set; } = 0;
        public byte InstructionTemp8 { get; set; }
        public ushort InstructionTemp16 { get; set; }

        public int OperandStep { get; set; } = 0;
        public byte OperandTemp8 { get; set; }
        public ushort OperandTemp16 { get; set; }
    }
}
