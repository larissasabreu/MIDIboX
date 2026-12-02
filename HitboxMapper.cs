using NAudio.SoundFont;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;

public class HitboxMapper
{
    private IXbox360Controller controller;

    public HitboxMapper(IXbox360Controller controller)
    {
        this.controller = controller;
    }

    public void HandleNote(int note, bool pressed)
    {
        switch (note)
        {
            // D-Pad
            // SWING+
            case 72: controller.SetButtonState(Xbox360Button.Left, pressed); break;
            // SWING-
            case 73: controller.SetButtonState(Xbox360Button.Down, pressed); break;
            // TEMPO+
            case 74: controller.SetButtonState(Xbox360Button.Right, pressed); break;
            // TEMPO-
            case 75: controller.SetButtonState(Xbox360Button.Up, pressed); break;
            // I'm using M-VAVE SMK-25

            // Left Analog Stick
            // C
            case 48:
                controller.SetAxisValue(Xbox360Axis.LeftThumbX, pressed ? short.MinValue : (short)0);
                break;
            // C#
            case 49:
                controller.SetAxisValue(Xbox360Axis.LeftThumbY, pressed ? short.MinValue : (short)0);
                break;
            // D
            case 50:
                controller.SetAxisValue(Xbox360Axis.LeftThumbX, pressed ? short.MaxValue : (short)0);
                break;
            // D#
            case 51:
                controller.SetAxisValue(Xbox360Axis.LeftThumbY, pressed ? short.MaxValue : (short)0);
                break;

            // D-Pad
            // E
            case 52:
                controller.SetButtonState(Xbox360Button.Left, pressed);
                break;
            // F
            case 53:
                controller.SetButtonState(Xbox360Button.Down, pressed);
                break;
            // F#
            case 54:
                controller.SetButtonState(Xbox360Button.Right, pressed);
                break;
            // G
            case 55:
                controller.SetButtonState(Xbox360Button.Up, pressed);
                break;

            // ABXY
            // PAD 5
            case 36: controller.SetButtonState(Xbox360Button.A, pressed); break;
            // PAD 7
            case 38: controller.SetButtonState(Xbox360Button.B, pressed); break;
            // PAD 1
            case 40: controller.SetButtonState(Xbox360Button.X, pressed); break;
            //PAD 2
            case 41: controller.SetButtonState(Xbox360Button.Y, pressed); break;
            // Using the other notes as ABXY
            // TRIAD
            case 65:
                controller.SetButtonState(Xbox360Button.A, pressed);
                break;
            // 7TH
            case 66:
                controller.SetButtonState(Xbox360Button.B, pressed);
                break;
            // 9TH
            case 67:
                controller.SetButtonState(Xbox360Button.X, pressed);
                break;
            // RAND
            case 68:
                controller.SetButtonState(Xbox360Button.Y, pressed);
                break;

            //LB RB LT RT
            // PAD 4
            case 43:
                controller.SetSliderValue(Xbox360Slider.LeftTrigger, pressed ? (byte)255 : (byte)0);
                break;
            // PAD 8
            case 39:
                controller.SetSliderValue(Xbox360Slider.RightTrigger, pressed ? (byte)255 : (byte)0);
                break;

        }
    }
}