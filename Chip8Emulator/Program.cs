using Raylib_cs;
using System.Numerics;

namespace Chip8Emulator;

class Emulator
{
    static void Main(string[] args)
    {
        Raylib.InitWindow(640, 320, "CHIP-8 Emulator");
        Cpu cpu = new Cpu();
        cpu.Init();
        byte[] program = File.ReadAllBytes("Program.ch8");
        cpu.LoadProgram(program);
        RenderTexture2D target = Raylib.LoadRenderTexture(EmulatorScreenConstants.ScreenWidth, EmulatorScreenConstants.ScreenHeight);
        Raylib.SetTextureFilter(target.Texture, TextureFilter.Point);
        Rectangle source = new Rectangle(0, 0, 64, -32); 
        Rectangle dest = new Rectangle(0, 0, 640, 320);
        while (!Raylib.WindowShouldClose())
        {
            for(int i = 0; i < 10; i++)
            {
                cpu.PeformInstructionCycle();                
            }
            Raylib.BeginTextureMode(target);
            Raylib.ClearBackground(Color.Black);
            for(int i = 0; i < EmulatorScreenConstants.ScreenHeight; i++)
            {
                for(int j = 0; j < EmulatorScreenConstants.ScreenWidth; j++)
                {
                    if(cpu.screen.GetPixelValue(j, i))
                    {
                        Raylib.DrawPixel(j, i, Color.White);                         
                    }
                }
            }
            Raylib.EndTextureMode();
            Raylib.BeginDrawing();
            Raylib.DrawTexturePro(target.Texture, source, dest, Vector2.Zero, 0, Color.White);
            Raylib.EndDrawing();
        }
        Raylib.UnloadRenderTexture(target);
        Raylib.CloseWindow();
    }
}
