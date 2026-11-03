partial class Cartridge
{
    interface IMemory
    {
        bool HasBattery { get; }
        ReadOnlySpan<byte> Ram { get; }
        byte Read(ushort addr);
        void Write(ushort addr, byte value);
    }
}
