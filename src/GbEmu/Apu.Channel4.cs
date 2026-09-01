partial class Apu
{
    class Channel4
    {
        byte lengthTimer;
        bool active;

        byte periodTimer;
        byte currentVolume;

        ushort lfsr = 0x7fff;
        ushort frequencyTimer = 0;

        byte InitialVolume => (byte)((Nr42 & 0xf0) >> 4);
        bool Upwards => (Nr42 & 0x08) > 0;
        byte Period => (byte)(Nr42 & 0x07);
        bool DacEnabled => (Nr42 & 0xf8) > 0;
        int ShiftAmount => (byte)((Nr43 & 0xf0) >> 4);
        bool WidthMode => (Nr43 & 0x08) > 0;
        ushort DivisorCode => (byte)(Nr43 & 0x07);
        bool LengthEnabled => (Nr44 & 0x40) > 0;

        public bool Enabled => active && DacEnabled;

        public byte Nr41
        {
            get => 0xff;
            set => lengthTimer = (byte)(0x40 - (value & 0x3f));
        }

        public byte Nr42 { get;
            set
            {
                field = value;
                if (!DacEnabled) active = false;
            }
        }

        public byte Nr43 { get; set; }

        public byte Nr44
        {
            get => (byte)(0xbf | field);
            set
            {
                field = (byte)(value & 0x40);

                if (lengthTimer == 0) lengthTimer = 0x40;

                if ((value & 0x80) > 0)
                {
                    active = DacEnabled;
                    lfsr = 0x7fff;
                    periodTimer = Period;
                    currentVolume = InitialVolume;
                }
            }
        }

        public float Output
        {
            get
            {
                if (!Enabled) return 0;

                var ret = (lfsr & 0x1) * currentVolume;
                return ret / 7.5f - 1;
            }
        }

        public void EmulateTCycle()
        {
            if (--frequencyTimer > 0) return;

            frequencyTimer = (ushort)(Math.Max(8, DivisorCode * 16) << ShiftAmount);

            var xor = (lfsr & 0x1) ^ ((lfsr & 0x2) >> 1);
            lfsr = (ushort)(xor << 14 | lfsr >> 1);
            if (WidthMode)
                lfsr = (ushort)((lfsr & 0x7fbf) | xor << 6);
        }

        public void Length()
        {
            if (!LengthEnabled || lengthTimer == 0) return;

            if (--lengthTimer == 0) active = false;
        }

        public void Envelope()
        {
            if (Period == 0 || --periodTimer > 0) return;

            periodTimer = Period;
            if (currentVolume < 0xf && Upwards)
                currentVolume++;
            else if (currentVolume > 0x0 && !Upwards)
                currentVolume--;
        }
    }
}
