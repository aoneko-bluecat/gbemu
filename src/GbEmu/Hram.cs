class Hram
{
    byte[] ram = new byte[0x80];

    public byte Read(ushort addr) => ram[addr];
    public void Write(ushort addr, byte val) => ram[addr] = val;
}
