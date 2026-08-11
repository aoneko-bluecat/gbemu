class Peripherals
{
    BootRom bootRom;
    Wram wram = new();
    Hram hram = new();

    bool isBootRomActive = true;

    public Peripherals(BootRom bootRom)
    {
        this.bootRom = bootRom;
    }

    public byte Read(ushort addr)
    {
        return addr switch
        {
            <= 0x00ff => isBootRomActive ? bootRom.Read(addr) : (byte)0xff,
            >= 0xc000 and <= 0xfdff => wram.Read(addr),
            >= 0xff80 and <= 0xfffe => hram.Read(addr),
            _ => 0xff
        };
    }

    public void Write(ushort addr, byte val)
    {
        switch (addr)
        {
            case >= 0xc000 and <= 0xfdff:
                wram.Write(addr, val); break;
            case 0xff50:
                isBootRomActive = false; break;
            case >= 0xff80 and <= 0xfffe:
                hram.Write(addr, val); break;
        }
    }
}
