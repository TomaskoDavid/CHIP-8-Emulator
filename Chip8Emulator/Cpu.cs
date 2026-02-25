using System.IO;

namespace Chip8Emulator;

enum Instruction
{
    i00E0,
    i1NNN,
    i6XNN,
    i7XNN,
    iANNN,
    iDXYN,
    ERR

}

readonly struct DecodedInstruction
{
    public readonly Instruction instruction;
    public readonly int X;
    public readonly int Y;
    public readonly int N;
    public readonly int NN;
    public readonly int NNN;

    public DecodedInstruction(Instruction instr, int x, int y, int n, int nn, int nnn)
    {
        instruction = instr;
        X = x;
        Y = y;
        N = n;
        NN = nn;
        NNN = nnn;

    }
}

public class Cpu
{
    public ushort ProgramCounter { get; private set; }
    public ushort IReg {get; private set;}
    private byte[] _regs = new byte[CpuConstants.RegCount];

    private byte[] _mem = new byte[CpuConstants.MemSize];
    // Should be public or private?
    private Chip8Stack _stack = new Chip8Stack();
    public byte DelayTimer { get; private set; }
    public byte SoundTimer { get; private set; }
    public EmulatorScreen screen = new EmulatorScreen();
    private ushort Fetch()
    {
        // Read both halfs of the instruction and combine them
        byte first = _mem[ProgramCounter];
        byte second = _mem[ProgramCounter + 1];
        ushort instr = (ushort)((first << 8) | second);
        ProgramCounter += 2;
        return instr;
    }

    private DecodedInstruction Decode(ushort instr)
    {
        // Extracts the nibbles of the instruction into an array
        int[] nibbles = new int[CpuConstants.InstructionNibbleCount];
        for(int i = 0; i < CpuConstants.InstructionNibbleCount; i++)
        {
            nibbles[CpuConstants.InstructionNibbleCount - i - 1] = (instr & (0xF << (4 * i))) >> (4 * i);
        }
        int nn = (nibbles[2] << 4) | nibbles[3];
        int nnn = (nibbles[1] << 8) | (nibbles[2] << 4) | nibbles[3];
        int category = nibbles[0]; 
        Instruction opCode = Instruction.ERR;
        switch (category)
        {
            case 0:
                if(nibbles[1] == 0 && nibbles[2] == 0xE && nibbles[3] == 0)
                {
                    opCode = Instruction.i00E0;
                }
                break;
            case 1:
                opCode = Instruction.i1NNN;
                break;
            case 6:
                opCode = Instruction.i6XNN;
                break;
            case 7:
                opCode = Instruction.i7XNN;
                break;
            case 0xA:
                opCode = Instruction.iANNN;
                break;
            case 0xD:
                opCode = Instruction.iDXYN;
                break;
        }
        DecodedInstruction decInstr = new DecodedInstruction(opCode, nibbles[1], nibbles[2], nibbles[3], nn, nnn);
        return decInstr;
    }

    private void ExecClear()
    {
        screen.ClearBuffer();
    }

    private void ExecJump(int NNN)
    {
        ProgramCounter = (ushort)NNN;
    }

    private void ExecSet(int X, int NN)
    {
        _regs[X] = (byte)NN;
    }

    private void ExecAdd(int X, int NN)
    {
        _regs[X] += (byte)NN;
    }

    private void ExecSetIReg(int NNN)
    {
        IReg = (ushort)NNN;
    }

    private void ExecDisplay(int X, int Y, int N)
    {
        _regs[0xF] = 0;
        byte vxValue = _regs[X];
        byte vyValue = _regs[Y];
        ushort index = IReg;
        // Set VF to 0 before
        int xCoord = vxValue % EmulatorScreenConstants.ScreenWidth;
        int yCoord = vyValue % EmulatorScreenConstants.ScreenHeight;
        for(int row = 0; row < N; row++)
        {
            byte spriteData = _mem[index + row];
            for(int column = 0; column < 8; column++)
            {
                // Maybe turn this into some boolean condition idk
                int flip = (spriteData << column)& 0x80;
                if(flip > 0)
                {
                    bool newState = screen.TogglePixelValue(xCoord + column, yCoord + row);
                    // Pixel was turned off => set VF to 1
                    if (!newState)
                    {
                        _regs[0xF] = 1;
                    }
                }
            }
        }
    }
    private void Execute(DecodedInstruction decInstr)
    {
        switch (decInstr.instruction)
        {
            case Instruction.i00E0:
                ExecClear();
                break;
            case Instruction.i1NNN:
                ExecJump(decInstr.NNN);
                break;
            case Instruction.i6XNN:
                ExecSet(decInstr.X, decInstr.NN);
                break;
            case Instruction.i7XNN:
                ExecAdd(decInstr.X, decInstr.NN);
                break;
            case Instruction.iANNN:
                ExecSetIReg(decInstr.NNN);
                break;
            case Instruction.iDXYN:
                ExecDisplay(decInstr.X, decInstr.Y, decInstr.N);
                break;
        }
    }
    public void Init()
    {
        for(int index = 0; index < CpuConstants.Font.Length; index++)
        {
            _mem[index] = CpuConstants.Font[index];
        }
    }
    public byte GetMemVal(uint pos)
    {
        return _mem[pos];
    }

    public byte GetRegisterValue(int X)
    {
        return _regs[X];
    }

    public void LoadProgram(byte[] program)
    {
        for(int i = 0; i < program.Length; i++)
        {
            _mem[CpuConstants.ProgramStartAddress + i] = program[i];
        }
        ProgramCounter = CpuConstants.ProgramStartAddress;
    }
    public void PeformInstructionCycle()
    {
        ushort instr = Fetch();
        DecodedInstruction decInstr = Decode(instr);
        Execute(decInstr);
    }

}
