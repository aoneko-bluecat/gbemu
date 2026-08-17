partial class Cartridge
{
    class Mbc1 : IMemory
    {
        readonly byte[] rom;
        readonly byte[] ram;
        readonly bool hasBattery;

        bool ramEnable = false;
        byte lowBank = 0b00001;
        byte highBank = 0b00;
        bool bankMode = false;

        public Mbc1(byte[] rom, int ramSize, bool hasBattery)
        {
            this.rom = rom;
            ram = ramSize > 0 ? new byte[ramSize] : Array.Empty<byte>();
            this.hasBattery = hasBattery;
        }

        public byte Read(ushort addr)
        {
            switch (addr)
            {
                case <= 0x7fff:
                    var romAddr = addr <= 0x3fff ?
                        (bankMode ? highBank << 19 : 0) | addr :
                        (highBank << 19) | (lowBank << 14) | (addr - 0x4000);
                    if (romAddr >= rom.Length) return 0xff;
                    return rom[romAddr];
                case >= 0xa000 and <= 0xbfff:
                    if (!ramEnable) return 0xff;
                    var ramAddr = (bankMode ? highBank << 13 : 0) | (addr - 0xa000);
                    if (ramAddr >= ram.Length) return 0xff;
                    return ram[ramAddr];
            }

            throw new ArgumentOutOfRangeException(nameof(addr));
        }

        public void Write(ushort addr, byte value)
        {
            switch (addr)
            {
                case <= 0x1fff:
                    ramEnable = (value & 0xf) == 0xa;
                    return;
                case <= 0x3fff:
                    lowBank = (byte)(value & 0x1f);
                    if (lowBank == 0) lowBank = (byte)0b1;
                    return;
                case <= 0x5fff:
                    highBank = (byte)(value & 0x3);
                    return;
                case <= 0x7fff:
                    bankMode = (value & 0b1) > 0;
                    return;
                case >= 0xa000 and <= 0xbfff:
                    if (!ramEnable) return;
                    var ramAddr = (bankMode ? highBank << 13 : 0) | (addr - 0xa000);
                    if (ramAddr >= ram.Length) return;
                    ram[ramAddr] = value;
                    return;
            }

            throw new ArgumentOutOfRangeException(nameof(addr));
        }
    }
}
