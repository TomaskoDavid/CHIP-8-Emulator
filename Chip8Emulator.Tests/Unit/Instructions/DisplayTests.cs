namespace Chip8Emulator.Tests.Unit.Instructions;

public class DisplayTests
{
    private Cpu _cpu;

    public DisplayTests()
    {
        _cpu = new Cpu();
        _cpu.Init();
    }

    [Fact]
    public void ClearEnabledPixels()
    {
        byte[] program = {0x00, 0xE0};
        _cpu.LoadProgram(program);
        for(int i = 0; i < EmulatorScreenConstants.ScreenHeight / 2; i++)
        {
            for(int j = 0; j < EmulatorScreenConstants.ScreenWidth / 2; j++)
            {
                _cpu.screen.TogglePixelValue(j, i);                
            }
        }
        _cpu.screen.TogglePixelValue(0, 0);
        _cpu.screen.TogglePixelValue(EmulatorScreenConstants.ScreenWidth - 1, EmulatorScreenConstants.ScreenHeight - 1);
        _cpu.PeformInstructionCycle();
        for(int i = 0; i < EmulatorScreenConstants.ScreenHeight; i++)
        {
            for(int j = 0; j < EmulatorScreenConstants.ScreenWidth; j++)
            {
                Assert.False(_cpu.screen.GetPixelValue(j, i));    
            }
        }
    }

}
