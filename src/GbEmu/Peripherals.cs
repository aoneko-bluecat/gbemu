class Peripherals
{
    readonly BootRom bootRom;
    readonly Cartridge cartridge;
    readonly Ppu ppu;
    readonly Apu apu;
    readonly Timer timer;
    readonly Joypad joypad;
    readonly Interrupts interrupts;
    readonly Wram wram = new();
    readonly Hram hram = new();

    bool isBootRomActive = true;
    ushort oamDmaSrc;
    byte oamDmaCycle = 160;
    bool OamDma => oamDmaCycle < 160;

    public Peripherals(
        BootRom bootRom,
        Cartridge cartridge,
        Ppu ppu,
        Apu apu,
        Timer timer,
        Joypad joypad,
        Interrupts interrupts)
    {
        this.bootRom = bootRom;
        this.cartridge = cartridge;
        this.ppu = ppu;
        this.apu = apu;
        this.timer = timer;
        this.joypad = joypad;
        this.interrupts = interrupts;
    }

    public void EmulateCycle()
    {
        if (!OamDma) return;
        var value = Read((ushort)(oamDmaSrc + oamDmaCycle));
        ppu.WriteOam(oamDmaCycle++, value);
    }

    public byte Read(ushort addr)
    {
        return addr switch
        {
            <= 0x00ff => isBootRomActive ? bootRom.Read(addr) : cartridge.Read(addr),
            <= 0x7fff => cartridge.Read(addr),
            <= 0x9fff => ppu.ReadVram((ushort)(addr - 0x8000)),
            <= 0xbfff => cartridge.Read(addr),
            <= 0xdfff => wram.Read((ushort)(addr - 0xc000)),
            <= 0xfdff => wram.Read((ushort)(addr - 0xe000)),
            <= 0xfe9f => OamDma ? (byte)0xff : ppu.ReadOam((ushort)(addr - 0xfe00)),
            0xff00 => joypad.Read(),
            0xff04 => timer.Div,
            0xff05 => timer.Tima,
            0xff06 => timer.Tma,
            0xff07 => timer.Tac,
            0xff0f => interrupts.IF,
            0xff10 => apu.Nr10,
            0xff11 => apu.Nr11,
            0xff12 => apu.Nr12,
            0xff13 => apu.Nr13,
            0xff14 => apu.Nr14,
            0xff16 => apu.Nr21,
            0xff17 => apu.Nr22,
            0xff18 => apu.Nr23,
            0xff19 => apu.Nr24,
            0xff1a => apu.Nr30,
            0xff1b => apu.Nr31,
            0xff1c => apu.Nr32,
            0xff1d => apu.Nr33,
            0xff1e => apu.Nr34,
            0xff20 => apu.Nr41,
            0xff21 => apu.Nr42,
            0xff22 => apu.Nr43,
            0xff23 => apu.Nr44,
            0xff24 => apu.Nr50,
            0xff25 => apu.Nr51,
            0xff26 => apu.Nr52,
            >= 0xff30 and <= 0xff3f => apu.WaveRam[addr - 0xff30],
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
            0xffff => interrupts.IE,
            _ => 0xff
        };
    }

    public void Write(ushort addr, byte val)
    {
        switch (addr)
        {
            case <= 0x00ff:
                if (isBootRomActive) return;
                cartridge.Write(addr, val); return;
            case <= 0x7fff:
                cartridge.Write(addr, val); return;
            case <= 0x9fff:
                ppu.WriteVram((ushort)(addr - 0x8000), val); return;
            case <= 0xbfff:
                cartridge.Write(addr, val); return;
            case <= 0xdfff:
                wram.Write((ushort)(addr - 0xc000), val); return;
            case <= 0xfdff:
                wram.Write((ushort)(addr - 0xe000), val); return;
            case <= 0xfe9f:
                if (!OamDma)
                    ppu.WriteOam((ushort)(addr - 0xfe00), val);
                return;
            case 0xff00: joypad.Write(val); return;
            case 0xff04: timer.Div = val; return;
            case 0xff05: timer.Tima = val; return;
            case 0xff06: timer.Tma = val; return;
            case 0xff07: timer.Tac = val; return;
            case 0xff0f: interrupts.IF = val; return;
            case 0xff10: apu.Nr10 = val; return;
            case 0xff11: apu.Nr11 = val; return;
            case 0xff12: apu.Nr12 = val; return;
            case 0xff13: apu.Nr13 = val; return;
            case 0xff14: apu.Nr14 = val; return;
            case 0xff16: apu.Nr21 = val; return;
            case 0xff17: apu.Nr22 = val; return;
            case 0xff18: apu.Nr23 = val; return;
            case 0xff19: apu.Nr24 = val; return;
            case 0xff1a: apu.Nr30 = val; return;
            case 0xff1b: apu.Nr31 = val; return;
            case 0xff1c: apu.Nr32 = val; return;
            case 0xff1d: apu.Nr33 = val; return;
            case 0xff1e: apu.Nr34 = val; return;
            case 0xff20: apu.Nr41 = val; return;
            case 0xff21: apu.Nr42 = val; return;
            case 0xff22: apu.Nr43 = val; return;
            case 0xff23: apu.Nr44 = val; return;
            case 0xff24: apu.Nr50 = val; return;
            case 0xff25: apu.Nr51 = val; return;
            case 0xff26: apu.Nr52 = val; return;
            case >= 0xff30 and <= 0xff3f:
                apu.WaveRam[addr - 0xff30] = val; return;
            case 0xff40: ppu.Lcdc = val; return;
            case 0xff41: ppu.Stat = val; return;
            case 0xff42: ppu.Scy = val; return;
            case 0xff43: ppu.Scx = val; return;
            case 0xff44: return;
            case 0xff45: ppu.Lyc = val; return;
            case 0xff46:
                oamDmaSrc = (ushort)(val << 8);
                oamDmaCycle = 0;
                return;
            case 0xff47: ppu.Bgp = val; return;
            case 0xff48: ppu.Obp0 = val; return;
            case 0xff49: ppu.Obp1 = val; return;
            case 0xff50: isBootRomActive = false; return;
            case 0xff4a: ppu.Wy = val; return;
            case 0xff4b: ppu.Wx = val; return;
            case >= 0xff80 and <= 0xfffe:
                hram.Write((ushort)(addr - 0xff80), val); return;
            case 0xffff: interrupts.IE = val; return;
        }
    }
}
