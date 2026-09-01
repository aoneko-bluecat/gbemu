partial class Apu
{
    readonly Channel1 channel1 = new();
    readonly Channel2 channel2 = new();
    readonly Channel3 channel3 = new();
    readonly Channel4 channel4 = new();

    byte fs = 0;
    int mCycles = 0;

    public byte Nr10
    {
        get => channel1.Nr10;
        set => channel1.Nr10 = value;
    }
    public byte Nr11
    {
        get => channel1.Nr11;
        set => channel1.Nr11 = value;
    }
    public byte Nr12
    {
        get => channel1.Nr12;
        set => channel1.Nr12 = value;
    }
    public byte Nr13
    {
        get => channel1.Nr13;
        set => channel1.Nr13 = value;
    }
    public byte Nr14
    {
        get => channel1.Nr14;
        set => channel1.Nr14 = value;
    }
    public byte Nr21
    {
        get => channel2.Nr21;
        set => channel2.Nr21 = value;
    }
    public byte Nr22
    {
        get => channel2.Nr22;
        set => channel2.Nr22 = value;
    }
    public byte Nr23
    {
        get => channel2.Nr23;
        set => channel2.Nr23 = value;
    }
    public byte Nr24
    {
        get => channel2.Nr24;
        set => channel2.Nr24 = value;
    }
    public byte Nr30
    {
        get => channel3.Nr30;
        set => channel3.Nr30 = value;
    }
    public byte Nr31
    {
        get => channel3.Nr31;
        set => channel3.Nr31 = value;
    }
    public byte Nr32
    {
        get => channel3.Nr32;
        set => channel3.Nr32 = value;
    }
    public byte Nr33
    {
        get => channel3.Nr33;
        set => channel3.Nr33 = value;
    }
    public byte Nr34
    {
        get => channel3.Nr34;
        set => channel3.Nr34 = value;
    }
    public byte Nr41
    {
        get => channel4.Nr41;
        set => channel4.Nr41 = value;
    }
    public byte Nr42
    {
        get => channel4.Nr42;
        set => channel4.Nr42 = value;
    }
    public byte Nr43
    {
        get => channel4.Nr43;
        set => channel4.Nr43 = value;
    }
    public byte Nr44
    {
        get => channel4.Nr44;
        set => channel4.Nr44 = value;
    }
    public byte Nr50 { get; set; }
    public byte Nr51 { get; set; }
    public byte Nr52 { get; set; }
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
            var volume = ((Nr50 & 0x70) >> 4) / 7f;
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
            var volume = (Nr50 & 0x07) / 7f;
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
