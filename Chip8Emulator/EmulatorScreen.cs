namespace Chip8Emulator;

public class EmulatorScreen
{

    private bool[,] screenBuf = new bool[EmulatorScreenConstants.ScreenWidth, EmulatorScreenConstants.ScreenHeight];
    
    public bool TogglePixelValue(int x, int y)
    {
        screenBuf[x, y] = !screenBuf[x, y];
        return screenBuf[x,y];
    }
    public bool GetPixelValue(int x, int y)
    {
        return screenBuf[x, y];
    }
    public void ClearBuffer()
    {
        screenBuf = new bool[EmulatorScreenConstants.ScreenWidth, EmulatorScreenConstants.ScreenHeight];
    }
}
