namespace Chip8Emulator;

public class Chip8Stack
{
    private uint[] content = new uint[CpuConstants.StackSize];
    private int top = -1;

    public void Push(uint address)
    {
        // TODO: Add check for stack overflow
        top++;
        content[top] = address; 
    }

    public uint Pop()
    {
        if(top < 0)
        {
            throw new StackUnderflowException();
        }
        uint address = content[top];
        top--;
        return address;
    }
}
