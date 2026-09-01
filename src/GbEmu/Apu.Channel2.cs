partial class Apu
{
    class Channel2
    {
        byte lengthTimer;
        ushort frequency;
        bool active;

        byte periodTimer;
        byte currentVolume;

        ushort frequencyTimer = 0;
        int waveDutyPosition = 0;

        byte WaveDutyPattern => (byte)((Nr21 & 0xc0) >> 6);
        byte InitialVolume => (byte)((Nr22 & 0xf0) >> 4);
        bool Upwards => (Nr22 & 0x08) > 0;
        byte Period => (byte)(Nr22 & 0x07);
        bool DacEnabled => (Nr22 & 0xf8) > 0;
        bool LengthEnabled => (Nr24 & 0x40) > 0;

        public bool Enabled => active && DacEnabled;

        public byte Nr21
        {
            get => (byte)(field | 0x3f);
            set
            {
                field = (byte)(value & 0xc0);
                lengthTimer = (byte)(0x40 - (value & 0x3f));
            }
        }

        public byte Nr22
        {
            get;
            set
            {
                field = value;
                if (!DacEnabled) active = false;
            }
        }

        public byte Nr23
        {
            get => 0xff;
            set => frequency = (ushort)((frequency & 0x0700) | value);
        }

        public byte Nr24
        {
            get => (byte)(0xbf | field);
            set
            {
                field = (byte)(value & 0x40);
                frequency = (ushort)((value & 0x07) << 8 | (frequency & 0x00ff));

                if (lengthTimer == 0) lengthTimer = 0x40;

                if ((value & 0x80) > 0 && DacEnabled)
                {
                    active = true;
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

                var ret = WaveDuty[WaveDutyPattern, waveDutyPosition] ? currentVolume : 0;
                return ret / 7.5f - 1;
            }
        }

        public void EmulateTCycle()
        {
            if (--frequencyTimer > 0) return;

            frequencyTimer = (ushort)((0x800 - frequency) * 4);
            waveDutyPosition = (waveDutyPosition + 1) % 8;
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

        public void ResetWavePos()
        {
            waveDutyPosition = 0;
        }

        static readonly bool[,] WaveDuty = {
            {false, false, false, false, false, false, false, true},
            {false, false, false, false, false, false, true, true},
            {false, false, false, false, true, true, true, true},
            {false, false, true, true, true, true, true, true},
        };
    }
}
