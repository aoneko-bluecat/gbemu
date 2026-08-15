partial class Ppu
{
    public byte ReadVram(ushort addr) =>
        mode == Mode.Drawing ? (byte)0xff : vram.Read(addr);

    public void WriteVram(ushort addr, byte value)
    {
        if (mode != Mode.Drawing) vram.Write(addr, value);
    }

    class Vram
    {
        byte[] ram = new byte[0x2000];

        public byte Read(ushort addr) => ram[addr & 0x1fff];
        public void Write(ushort addr, byte val) => ram[addr & 0x1fff] = val;
    }
}
