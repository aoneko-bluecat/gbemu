partial class Apu
{
    class Channel3
    {
        ushort lengthTimer;
        ushort frequency;
        bool active;

        ushort frequencyTimer = 0;
        int waveDutyPosition = 0;

        readonly byte[] waveRam = new byte[0x10];

        bool DacEnabled => (Nr30 & 0x80) > 0;
        byte OutputLevel => (byte)((Nr32 & 0x60) >> 5);
        bool LengthEnabled => (Nr34 & 0x40) > 0;

        public bool Enabled => active && DacEnabled;

        public Span<byte> WaveRam => waveRam;

        public byte Nr30
        {
            get => (byte)(field | 0x7f);
            set
            {
                field = (byte)(value & 0x80);
                if (!DacEnabled) active = false;
            }
        }

        public byte Nr31
        {
            get => 0xff;
            set => lengthTimer = (ushort)(0x100 - value);
        }

        public byte Nr32
        {
            get => (byte)(0x9f | field);
            set => field = (byte)(value & 0x60);
        }

        public byte Nr33
        {
            get => 0xff;
            set => frequency = (ushort)((frequency & 0x0700) | value);
        }

        public byte Nr34
        {
            get => (byte)(0xbf | field);
            set
            {
                field = (byte)(value & 0x40);
                frequency = (ushort)((value & 0x07) << 8 | (frequency & 0x00ff));

                if (lengthTimer == 0) lengthTimer = 0x100;

                if ((value & 0x80) > 0 && DacEnabled)
                    active = true;
            }
        }

        public float Output
        {
            get
            {
                if (!Enabled) return 0;

                var data = waveRam[waveDutyPosition / 2];
                if (waveDutyPosition % 2 == 0) data >>= 4;
                data &= 0xf;

                var shift = Math.Min(4, OutputLevel - 1);
                var ret = data >> shift;
                return ret / 7.5f - 1;
            }
        }

        public void EmulateTCycle()
        {
            if (--frequencyTimer > 0) return;

            frequencyTimer = (ushort)((2048 - frequency) * 2);
            waveDutyPosition = (waveDutyPosition + 1) % 32;
        }

        public void ResetWavePos()
        {
            waveDutyPosition = 0;
        }

        public void Length()
        {
            if (!LengthEnabled || lengthTimer == 0) return;

            if (--lengthTimer == 0) active = false;
        }
    }
}
