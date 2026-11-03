partial class Ppu
{
    public byte ReadOam(ushort addr) =>
        mode == Mode.OamScan || mode == Mode.Drawing ? (byte)0xff : oam.Read(addr);

    public void WriteOam(ushort addr, byte value)
    {
        if (mode != Mode.OamScan && mode != Mode.Drawing) oam.Write(addr, value);
    }

    public void DmaOam(ushort addr, byte value) => oam.Write(addr, value);

    class Oam
    {
        byte[] ram = new byte[0xa0];

        public byte Read(ushort addr) => ram[addr];
        public void Write(ushort addr, byte val) => ram[addr] = val;
        public Sprite GetSprite(int idx)
        {
            var addr = idx * 4;
            return new Sprite(ram[addr], ram[addr + 1], ram[addr + 2], ram[addr + 3], idx);
        }
    }
}
