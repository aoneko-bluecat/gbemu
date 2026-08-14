partial class Ppu
{
    class Oam
    {
        byte[] ram = new byte[0xa0];

        public byte Read(ushort addr) => ram[addr & 0xff];
        public void Write(ushort addr, byte val) => ram[addr & 0xff] = val;
    }
}
