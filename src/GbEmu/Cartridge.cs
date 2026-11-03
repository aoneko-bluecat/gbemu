using System.Text;

partial class Cartridge
{
    readonly IMemory memory;
    readonly string gameTitle;
    readonly string gameMaker;

    public bool HasBattery => memory.HasBattery;
    public ReadOnlySpan<byte> Ram => memory.Ram;

    public Cartridge(byte[] rom, byte[]? ram)
    {
        ArgumentNullException.ThrowIfNull(rom);

        if (rom.Length < 0x150)
            throw new ArgumentException(
                    "rom is too small to contain a cartridge header.", nameof(rom));

        byte sum = 0x19;
        for (var addr = 0x134; addr <= 0x14d; addr++)
            sum += rom[addr];
        if (sum != 0)
            throw new ArgumentException(
                    "header checksum validation failed.", nameof(rom));

        var romSizeCode = rom[0x148];
        if (romSizeCode > 0x08)
            throw new NotSupportedException(
                    $"header declares unknown rom size code: 0x{romSizeCode:X2}");

        var declaredRomSize = 1 << (15 + romSizeCode);
        if (rom.Length != declaredRomSize)
            throw new ArgumentException(
                    $"header declares that rom size is {declaredRomSize} bytes, " +
                    $"but the rom contains {rom.Length} bytes.", nameof(rom));

        var ramSize = rom[0x149] switch
        {
            0x00 => 0,
            0x01 => 0x800,
            0x02 => 0x2000,
            0x03 => 0x8000,
            0x04 => 0x20000,
            0x05 => 0x10000,
            _ => throw new NotSupportedException(
                    $"header declares unknown ram size code: 0x{rom[0x149]}"),
        };

        if (ram != null && ram.Length != ramSize)
        {
            throw new ArgumentException(
                    $"header declares that ram size is {ramSize} bytes, " +
                    $"but the ram contains {ram.Length} bytes.", nameof(ram));
        }

        memory = rom[0x147] switch
        {
            0x00 => new NoMbc(rom, ram, 0, false),
            0x01 => new Mbc1(rom, ram, 0, false),
            0x02 => new Mbc1(rom, ram, ramSize, false),
            0x03 => new Mbc1(rom, ram, ramSize, true),
            0x08 => new NoMbc(rom, ram, ramSize, false),
            0x09 => new NoMbc(rom, ram, ramSize, true),
            _ => throw new NotSupportedException(
                    $"header declares unknown cartridge type: 0x{rom[0x147]}"),
        };
        gameTitle = Encoding.ASCII.GetString(rom.AsSpan(0x134, 9));
        gameMaker = Encoding.ASCII.GetString(rom.AsSpan(0x13f, 4));
    }

    public byte Read(ushort addr) => memory.Read(addr);
    public void Write(ushort addr, byte value) => memory.Write(addr, value);
}
