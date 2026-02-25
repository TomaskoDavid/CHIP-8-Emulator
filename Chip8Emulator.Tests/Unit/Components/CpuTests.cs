namespace Chip8Emulator.Tests.Unit.Components;
using Chip8Emulator;
public class CpuTests
{
    [Fact]
    public void CPUFontLoaded()
    {
        var cpu = new Cpu();
        cpu.Init();
        for(uint i = 0; i < CpuConstants.Font.Length; i++)
        {
            Assert.Equal(CpuConstants.Font[i], cpu.GetMemVal(i));
        }
    }
}