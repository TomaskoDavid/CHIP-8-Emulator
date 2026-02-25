namespace Chip8Emulator.Tests.Unit.Components;
public class StackTests
{
    [Fact]
    public void StackTest()
    {
        var stack = new Chip8Stack();
        uint addr1 = 60;
        uint addr2 = 999;
        stack.Push(addr1);
        stack.Push(addr2);
        var res1 = stack.Pop();
        var res2 = stack.Pop();
        Assert.Equal(res1, addr2);
        Assert.Equal(res2, addr1);
    }

    [Fact]
    public void StackPopEmptyTest()
    {
        var stack = new Chip8Stack();
        Assert.Throws<StackUnderflowException>(() => stack.Pop());
    }
}