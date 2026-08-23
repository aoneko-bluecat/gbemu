class Wram
{
    byte[] ram = new byte[0x2000];

    public byte Read(ushort addr) => ram[addr];
    public void Write(ushort addr, byte val) => ram[addr] = val;
}
