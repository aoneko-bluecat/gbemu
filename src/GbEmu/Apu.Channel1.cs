partial class Apu
{
    class Channel1
    {
        byte lengthTimer;
        ushort frequency;
        bool active;

        byte periodTimer;
        byte currentVolume;
        ushort shadowFrequency;
        byte sweepTimer;
        bool sweepEnabled;

        ushort frequencyTimer = 0;
        int waveDutyPosition = 0;

        byte SweepPeriod => (byte)((Nr10 & 0x70) >> 4);
        bool Decrementing => (Nr10 & 0x08) > 0;
        byte SweepShift => (byte)(Nr10 & 0x07);
        byte WaveDutyPattern => (byte)((Nr11 & 0xc0) >> 6);
        byte InitialVolume => (byte)((Nr12 & 0xf0) >> 4);
        bool Upwards => (Nr12 & 0x08) > 0;
        byte Period => (byte)(Nr12 & 0x07);
        bool DacEnabled => (Nr12 & 0xf8) > 0;
        bool LengthEnabled => (Nr14 & 0x40) > 0;

        public bool Enabled => active && DacEnabled;

        public byte Nr10
        {
            get => (byte)(0x80 | field);
            set => field = (byte)(value & 0x7f);
        }

        public byte Nr11
        {
            get => (byte)(field | 0x3f);
            set
            {
                field = (byte)(value & 0xc0);
                lengthTimer = (byte)(0x40 - (value & 0x3f));
            }
        }

        public byte Nr12
        {
            get;
            set
            {
                field = value;
                if (!DacEnabled) active = false;
            }
        }

        public byte Nr13
        {
            get => 0xff;
            set => frequency = (ushort)((frequency & 0x0700) | value);
        }

        public byte Nr14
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
                    shadowFrequency = frequency;
                    sweepTimer = SweepPeriod;
                    sweepEnabled = SweepPeriod > 0 || SweepShift > 0;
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

        public void Sweep()
        {
            if (--sweepTimer > 0) return;

            sweepTimer = SweepPeriod;

            if (!sweepEnabled) return;

            if (Decrementing)
            {
                var result = ((int)shadowFrequency - (shadowFrequency >> SweepShift));
                frequency = (ushort)(result >= 0x0 ? result : 0x0);
            }
            else
            {
                var result = shadowFrequency + (shadowFrequency >> SweepShift);
                frequency = (ushort)(result <= 0x7ff ? result : 0x7ff);
            }
            shadowFrequency = frequency;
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
