class BootRom
{
    byte[] rom;

    public BootRom(byte[] rom)
    {
        this.rom = rom;
    }

    public byte Read(ushort addr) => rom[addr];
}
