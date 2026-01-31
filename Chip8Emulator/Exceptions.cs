namespace Chip8Emulator;

public class Chip8Exception : Exception 
{
    public Chip8Exception(string message) : base(message) { }
}

public class StackUnderflowException : Chip8Exception
{
    public StackUnderflowException() 
        : base("Stack Underflow: Attempted to pop an empty stack. Check for mismatched RET instructions.") { }
}

public class StackOverflowException : Chip8Exception
{
    public StackOverflowException() 
        : base("Stack Overflow: The stack has exceeded its capacity (usually 16 levels in Chip-8).") { }
}

