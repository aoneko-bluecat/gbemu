partial class Cpu
{
    class Registers
    {
        public byte A { get; set; }
        public byte B { get; set; }
        public byte C { get; set; }
        public byte D { get; set; }
        public byte E { get; set; }
        public byte F { get; private set; }
        public byte H { get; set; }
        public byte L { get; set; }
        public ushort SP { get; set; }
        public ushort PC { get; set; }

        public ushort AF
        {
            get => (ushort)((A << 8) | F);
            set
            {
                A = (byte)(value >> 8);
                F = (byte)(value & 0xf0);
            }
        }

        public ushort BC
        {
            get => (ushort)((B << 8) | C);
            set
            {
                B = (byte)(value >> 8);
                C = (byte)(value & 0xff);
            }
        }

        public ushort DE
        {
            get => (ushort)((D << 8) | E);
            set
            {
                D = (byte)(value >> 8);
                E = (byte)(value & 0xff);
            }
        }

        public ushort HL
        {
            get => (ushort)((H << 8) | L);
            set
            {
                H = (byte)(value >> 8);
                L = (byte)(value & 0xff);
            }
        }

        public bool ZF
        {
            get => (F & 0b1000_0000) > 0;
            set
            {
                if (value)
                    F |= 0b1000_0000;
                else
                    F &= 0b0111_1111;
            }
        }

        public bool NF
        {
            get => (F & 0b0100_0000) > 0;
            set
            {
                if (value)
                    F |= 0b0100_0000;
                else
                    F &= 0b1011_1111;
            }
        }

        public bool HF
        {
            get => (F & 0b0010_0000) > 0;
            set
            {
                if (value)
                    F |= 0b0010_0000;
                else
                    F &= 0b1101_1111;
            }
        }

        public bool CF
        {
            get => (F & 0b0001_0000) > 0;
            set
            {
                if (value)
                    F |= 0b0001_0000;
                else
                    F &= 0b1110_1111;
            }
        }

        public bool IME { get; set; }
    }
}
