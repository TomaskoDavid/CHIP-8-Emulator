using System;

namespace Chip8Emulator.Tests.Unit.Instructions;

public class MemoryTests
{
    private Cpu _cpu;

    public MemoryTests()
    {
        _cpu = new Cpu();
        _cpu.Init();
    }

    [Fact]
    public void SetRegister()
    {
        int expectedValue = 0x67;
        byte[] program = {0x67, (byte)expectedValue};
        _cpu.LoadProgram(program);
        _cpu.PeformInstructionCycle();
        Assert.Equal(expectedValue, _cpu.GetRegisterValue(0x7));
    }

    [Fact]
    public void AddToRegister()
    {
        byte[] program = {0x60, 0x01, 0x70, 0x02};
        _cpu.LoadProgram(program);
        int instrCnt = 2;
        for(int i = 0; i < instrCnt; i++)
        {
            _cpu.PeformInstructionCycle();            
        }
        int expectedValue = 0x3;
        Assert.Equal(expectedValue, _cpu.GetRegisterValue(0));
    }

    [Fact]
    public void AddToRegisterOverflow()
    {
        byte[] program = {0x60, 0xFF, 0x70, 0x01};
        _cpu.LoadProgram(program);
        int instrCnt = 2;
        for(int i = 0; i < instrCnt; i++)
        {
            _cpu.PeformInstructionCycle();            
        }
        int expectedValue = 0x0;
        Assert.Equal(expectedValue, _cpu.GetRegisterValue(0));
    }

    [Fact]
    public void SetIndexRegister()
    {
        byte[] program = {0xA1, 0x23};
        _cpu.LoadProgram(program);
        _cpu.PeformInstructionCycle();
        int expectedValue = 0x123;
        Assert.Equal(expectedValue, _cpu.IReg);
    }
}
