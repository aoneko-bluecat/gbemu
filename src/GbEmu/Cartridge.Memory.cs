partial class Cartridge
{
    interface IMemory
    {
        byte Read(ushort addr);
        void Write(ushort addr, byte value);
    }
}
