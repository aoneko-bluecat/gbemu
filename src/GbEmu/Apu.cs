partial class Apu
{
    readonly Channel1 channel1 = new();
    readonly Channel2 channel2 = new();
    readonly Channel3 channel3 = new();
    readonly Channel4 channel4 = new();

    byte fs = 0;
    int mCycles = 0;

    bool Enabled { get; set; }

    public byte Nr10
    {
        get => channel1.Nr10;
        set
        {
            if (Enabled) channel1.Nr10 = value;
        }
    }

    public byte Nr11
    {
        get => channel1.Nr11;
        set => channel1.Nr11 = value;
    }

    public byte Nr12
    {
        get => channel1.Nr12;
        set
        {
            if (Enabled) channel1.Nr12 = value;
        }
    }

    public byte Nr13
    {
        get => channel1.Nr13;
        set
        {
            if (Enabled) channel1.Nr13 = value;
        }
    }

    public byte Nr14
    {
        get => channel1.Nr14;
        set
        {
            if (Enabled) channel1.Nr14 = value;
        }
    }

    public byte Nr21
    {
        get => channel2.Nr21;
        set => channel2.Nr21 = value;
    }

    public byte Nr22
    {
        get => channel2.Nr22;
        set
        {
            if (Enabled) channel2.Nr22 = value;
        }
    }

    public byte Nr23
    {
        get => channel2.Nr23;
        set
        {
            if (Enabled) channel2.Nr23 = value;
        }
    }

    public byte Nr24
    {
        get => channel2.Nr24;
        set
        {
            if (Enabled) channel2.Nr24 = value;
        }
    }

    public byte Nr30
    {
        get => channel3.Nr30;
        set
        {
            if (Enabled) channel3.Nr30 = value;
        }
    }

    public byte Nr31
    {
        get => channel3.Nr31;
        set => channel3.Nr31 = value;
    }

    public byte Nr32
    {
        get => channel3.Nr32;
        set
        {
            if (Enabled) channel3.Nr32 = value;
        }
    }

    public byte Nr33
    {
        get => channel3.Nr33;
        set
        {
            if (Enabled) channel3.Nr33 = value;
        }
    }

    public byte Nr34
    {
        get => channel3.Nr34;
        set
        {
            if (Enabled) channel3.Nr34 = value;
        }
    }

    public byte Nr41
    {
        get => channel4.Nr41;
        set => channel4.Nr41 = value;
    }

    public byte Nr42
    {
        get => channel4.Nr42;
        set
        {
            if (Enabled) channel4.Nr42 = value;
        }
    }

    public byte Nr43
    {
        get => channel4.Nr43;
        set
        {
            if (Enabled) channel4.Nr43 = value;
        }
    }

    public byte Nr44
    {
        get => channel4.Nr44;
        set
        {
            if (Enabled) channel4.Nr44 = value;
        }
    }

    public byte Nr50
    {
        get;
        set
        {
            if (Enabled) field = value;
        }
    }

    public byte Nr51
    {
        get;
        set
        {
            if (Enabled) field = value;
        }
    }

    public byte Nr52
    {
        get
        {
            var ret = (byte)((Enabled ? 0x80 : 0) | 0x70);
            ret |= (byte)(channel1.Enabled ? 0x01 : 0);
            ret |= (byte)(channel2.Enabled ? 0x02 : 0);
            ret |= (byte)(channel3.Enabled ? 0x04 : 0);
            ret |= (byte)(channel4.Enabled ? 0x08 : 0);
            return ret;
        }

        set
        {
            var req = (value & 0x80) > 0;
            if (req == Enabled) return;

            if (req)
            {
                fs = 0;
                channel1.ResetWavePos();
                channel2.ResetWavePos();
                channel3.ResetWavePos();
            }
            else
            {
                channel1.Nr10 = 0;
                channel1.Nr11 = 0;
                channel1.Nr12 = 0;
                channel1.Nr13 = 0;
                channel1.Nr14 = 0;
                channel2.Nr21 = 0;
                channel2.Nr22 = 0;
                channel2.Nr23 = 0;
                channel2.Nr24 = 0;
                channel3.Nr30 = 0;
                channel3.Nr31 = 0;
                channel3.Nr32 = 0;
                channel3.Nr33 = 0;
                channel3.Nr34 = 0;
                channel4.Nr41 = 0;
                channel4.Nr42 = 0;
                channel4.Nr43 = 0;
                channel4.Nr44 = 0;
                Nr50 = 0;
                Nr51 = 0;
            }

            Enabled = req;
        }
    }

    public Span<byte> WaveRam => channel3.WaveRam;

    public float RightOutput
    {
        get
        {
            var sample = (
                    ((Nr51 >> 0) & 0x1) * channel1.Output +
                    ((Nr51 >> 1) & 0x1) * channel2.Output +
                    ((Nr51 >> 2) & 0x1) * channel3.Output +
                    ((Nr51 >> 3) & 0x1) * channel4.Output
                    ) / 4f;
            var volume = (Nr50 & 0x07) / 7f;
            return sample * volume;
        }
    }

    public float LeftOutput
    {
        get
        {
            var sample = (
                    ((Nr51 >> 4) & 0x1) * channel1.Output +
                    ((Nr51 >> 5) & 0x1) * channel2.Output +
                    ((Nr51 >> 6) & 0x1) * channel3.Output +
                    ((Nr51 >> 7) & 0x1) * channel4.Output
                    ) / 4f;
            var volume = ((Nr50 & 0x70) >> 4) / 7f;
            return sample * volume;
        }
    }

    public void EmulateCycle()
    {
        for (var i = 0; i < 4; i++)
        {
            channel1.EmulateTCycle();
            channel2.EmulateTCycle();
            channel3.EmulateTCycle();
            channel4.EmulateTCycle();
        }

        if (++mCycles == 0x800)
        {
            if ((fs & 1) == 0)
            {
                channel1.Length();
                channel2.Length();
                channel3.Length();
                channel4.Length();
            }
            if (fs == 7)
            {
                channel1.Envelope();
                channel2.Envelope();
                channel4.Envelope();
            }
            if (fs == 2 || fs == 6)
                channel1.Sweep();

            mCycles = 0;
            fs = (byte)((fs + 1) & 0x7);
        }
    }
}
