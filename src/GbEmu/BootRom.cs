class BootRom
{
    byte[] rom;

    public BootRom(byte[] rom)
    {
        this.rom = rom;
    }

    public byte read(ushort addr) => rom[addr];
}
