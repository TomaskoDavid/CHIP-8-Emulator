namespace Chip8Emulator.Tests.Unit.Instructions;

public class ControlFlowTests
{
    private Cpu _cpu;

    public ControlFlowTests()
    {
        _cpu = new Cpu();
        _cpu.Init();
    }

    [Fact]
    public void OnlyJump()
    {
        ushort target_address = 0x222;
        byte[] program = {0x12, 0x22};
        _cpu.LoadProgram(program);
        _cpu.PeformInstructionCycle();
        Assert.Equal(target_address, _cpu.ProgramCounter);
    }
}
