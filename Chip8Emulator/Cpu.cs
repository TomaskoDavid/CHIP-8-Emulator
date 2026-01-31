namespace Chip8Emulator;

public class Cpu
{
    private ushort ProgramCounter;
    private ushort IReg;
    private byte[] regs = new byte[CpuConstants.RegCount];

    private byte[] mem = new byte[CpuConstants.MemSize];
    private Chip8Stack stack = new Chip8Stack();

    public void Init()
    {
        for(int index = 0; index < CpuConstants.Font.Length; index++)
        {
            mem[index] = CpuConstants.Font[index];
        }
    }

    public byte GetMemVal(uint pos)
    {
        return mem[pos];
    }

}
