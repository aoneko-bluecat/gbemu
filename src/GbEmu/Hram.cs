class Hram
{
    byte[] ram = new byte[0x80];

    public byte Read(ushort addr) => ram[addr & 0x7f];
    public void Write(ushort addr, byte val) => ram[addr & 0x7f] = val;
}
