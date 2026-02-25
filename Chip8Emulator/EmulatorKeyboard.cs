using Raylib_cs;
namespace Chip8Emulator;

public enum Key
{
    KEY_1,
    KEY_2,
    KEY_3,
    KEY_C,
    KEY_4,
    KEY_5,
    KEY_6,
    KEY_D,
    KEY_7,
    KEY_8,
    KEY_9,
    KEY_E,
    KEY_A,
    KEY_0,
    KEY_B,
    KEY_F,
    NONE
}

public class EmulatorKeyboard
{
    public Key ConvertKeyPressed(KeyboardKey key)
    {
        switch (key)
        {
            case KeyboardKey.One:
                return Key.KEY_1;
            case KeyboardKey.Two:
                return Key.KEY_2;
            case KeyboardKey.Three:
                return Key.KEY_3;
            case KeyboardKey.Four:
                return Key.KEY_C;
            case KeyboardKey.Q:
                return Key.KEY_4;
            case KeyboardKey.W:
                return Key.KEY_5;
            case KeyboardKey.E:
                return Key.KEY_6;
            case KeyboardKey.R:
                return Key.KEY_D;
            case KeyboardKey.A:
                return Key.KEY_7;
            case KeyboardKey.S:
                return Key.KEY_8;
            case KeyboardKey.D:
                return Key.KEY_9;
            case KeyboardKey.F:
                return Key.KEY_E;
            case KeyboardKey.Z:
                return Key.KEY_A;
            case KeyboardKey.X:
                return Key.KEY_0;
            case KeyboardKey.C:
                return Key.KEY_B;
            case KeyboardKey.V:
                return Key.KEY_F;
            default:
                return Key.NONE;
       }
    }
}
