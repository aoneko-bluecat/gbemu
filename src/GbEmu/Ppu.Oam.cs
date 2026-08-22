partial class Ppu
{
    public byte ReadOam(ushort addr) =>
        mode == Mode.OamScan || mode == Mode.Drawing ? (byte)0xff : oam.Read(addr);

    public void WriteOam(ushort addr, byte value)
    {
        if (mode != Mode.OamScan && mode != Mode.Drawing) oam.Write(addr, value);
    }

    class Oam
    {
        byte[] ram = new byte[0xa0];

        public byte Read(ushort addr) => ram[addr & 0xff];
        public void Write(ushort addr, byte val) => ram[addr & 0xff] = val;
        public Sprite GetSprite(int idx) => new Sprite(ram[idx * 4], idx);
    }
}
