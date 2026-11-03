partial class Cartridge
{
    class NoMbc : IMemory
    {
        readonly byte[] rom;
        readonly byte[] ram;
        readonly bool hasBattery;

        public bool HasBattery => hasBattery;
        public ReadOnlySpan<byte> Ram => ram;

        public NoMbc(byte[] rom, byte[]? ram, int ramSize, bool hasBattery)
        {
            this.rom = rom;
            this.ram = ram ?? (ramSize > 0 ? new byte[ramSize] : Array.Empty<byte>());
            this.hasBattery = hasBattery;
        }

        public byte Read(ushort addr)
        {
            switch (addr)
            {
                case <= 0x7fff:
                    if (addr >= rom.Length) return 0xff;
                    return rom[addr];
                case >= 0xa000 and <= 0xbfff:
                    var ramAddr = addr - 0xa000;
                    if (ramAddr >= ram.Length) return 0xff;
                    return ram[ramAddr];
            }

            throw new ArgumentOutOfRangeException(nameof(addr));
        }

        public void Write(ushort addr, byte value)
        {
            switch (addr)
            {
                case <= 0x7fff:
                    return;
                case >= 0xa000 and <= 0xbfff:
                    var ramAddr = addr - 0xa000;
                    if (ramAddr >= ram.Length) return;
                    ram[ramAddr] = value;
                    return;
            }

            throw new ArgumentOutOfRangeException(nameof(addr));
        }
    }
}
