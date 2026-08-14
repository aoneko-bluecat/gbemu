partial class Ppu
{
    class Vram
    {
        byte[] ram = new byte[0x2000];

        public byte Read(ushort addr) => ram[addr & 0x1fff];
        public void Write(ushort addr, byte val) => ram[addr & 0x1fff] = val;
    }
}
