class Peripherals
{
    readonly BootRom bootRom;
    readonly Ppu ppu;
    readonly Wram wram = new();
    readonly Hram hram = new();

    bool isBootRomActive = true;

    public Peripherals(BootRom bootRom, Ppu ppu)
    {
        this.bootRom = bootRom;
        this.ppu = ppu;
    }

    public byte Read(ushort addr)
    {
        return addr switch
        {
            <= 0x00ff => isBootRomActive ? bootRom.Read(addr) : (byte)0xff,
            >= 0x8000 and <= 0x9fff => ppu.ReadVram((ushort)(addr - 0x8000)),
            >= 0xc000 and <= 0xfdff => wram.Read((ushort)(addr - 0xc000)),
            >= 0xfe00 and <= 0xfe9f => ppu.ReadOam((ushort)(addr - 0xfe00)),
            0xff40 => ppu.Lcdc,
            0xff41 => ppu.Stat,
            0xff42 => ppu.Scy,
            0xff43 => ppu.Scx,
            0xff44 => ppu.Ly,
            0xff45 => ppu.Lyc,
            0xff47 => ppu.Bgp,
            0xff48 => ppu.Obp0,
            0xff49 => ppu.Obp1,
            0xff4a => ppu.Wy,
            0xff4b => ppu.Wx,
            >= 0xff80 and <= 0xfffe => hram.Read((ushort)(addr - 0xff80)),
            _ => 0xff
        };
    }

    public void Write(ushort addr, byte val)
    {
        switch (addr)
        {
            case >= 0xc000 and <= 0xfdff:
                wram.Write((ushort)(addr - 0xc000), val); break;
            case >= 0x8000 and <= 0x9fff:
                ppu.WriteVram((ushort)(addr - 0x8000), val); break;
            case 0xff50:
                isBootRomActive = false; break;
            case >= 0xfe00 and <= 0xfe9f:
                ppu.WriteOam((ushort)(addr - 0xfe00), val); break;
            case 0xff40:
                ppu.Lcdc = val; break;
            case 0xff41:
                ppu.Stat = val; break;
            case 0xff42:
                ppu.Scy = val; break;
            case 0xff43: ppu.Scx = val; break;
            case 0xff44: break;
            case 0xff45: ppu.Lyc = val; break;
            case 0xff47: ppu.Bgp = val; break;
            case 0xff48: ppu.Obp0 = val; break;
            case 0xff49: ppu.Obp1 = val; break;
            case 0xff4a: ppu.Wy = val; break;
            case 0xff4b: ppu.Wx = val; break;
            case >= 0xff80 and <= 0xfffe:
                hram.Write((ushort)(addr - 0xff80), val); break;
        }
    }
}
