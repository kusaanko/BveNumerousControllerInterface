using System;
using Kusaanko.Bvets.NumerousControllerInterface.Controller;
using Kusaanko.Bvets.NumerousControllerInterface;

internal static class RyojoBrakeDecoderTests
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Main()
    {
        float brake = 0;
        bool emergency = false;
        RyojoBrakeDecoder.Decode(0x23, ref brake, ref emergency);
        Check(brake == 0 && !emergency, "Release");
        RyojoBrakeDecoder.Decode(0x72, ref brake, ref emergency);
        Check(Math.Abs(brake - 0.4488636f) < 0.0001f, "Measured hold position");
        double angle = BrakeInputScale.ToInput(brake, 30, 180);
        double position;
        Check(Math.Abs(angle - 97.3295) < 0.001 && BrakeInputScale.TryNormalize(angle, 30, 180, out position) &&
            Math.Abs(position - brake) < 0.00001, "Angle input must retain the original calibrated position");
        BrakeHandleSettings settings = BrakeHandleSettings.CreateDefault();
        settings.Mode = BrakeHandleMode.ManualLap;
        BrakeHandleState state = new BrakeHandleState();
        state.Reset(0.5);
        Check(state.Update(settings, brake, emergency, 8, 2, 0, 1) == 4, "Measured hold position must retain the brake demand");
        RyojoBrakeDecoder.Decode(0xD3, ref brake, ref emergency);
        Check(brake == 1 && !emergency, "Full service");
        for (byte raw = 0xD4; raw <= 0xD6; raw++)
        {
            RyojoBrakeDecoder.Decode(raw, ref brake, ref emergency);
            Check(brake == 1 && !emergency, "Dead zone from service");
        }
        RyojoBrakeDecoder.Decode(0xD7, ref brake, ref emergency);
        Check(emergency, "Emergency must apply at the existing emergency position");
        for (int raw = 0xD6; raw >= 0xD4; raw--)
        {
            RyojoBrakeDecoder.Decode((byte)raw, ref brake, ref emergency);
            Check(emergency && brake == 1, "Dead zone from emergency");
        }
        RyojoBrakeDecoder.Decode(0xD3, ref brake, ref emergency);
        Check(!emergency && brake == 1, "Return to service");
        RyojoBrakeDecoder.Decode(0x70, ref brake, ref emergency);
        float previous = brake;
        RyojoBrakeDecoder.Decode(0xD5, ref brake, ref emergency);
        Check(!emergency && brake == previous, "A jump into the dead zone holds the previous input");
        RyojoBrakeDecoder.Decode(0xFF, ref brake, ref emergency);
        Check(emergency, "Emergency applies above the threshold");
        RyojoBrakeDecoder.Decode(0, ref brake, ref emergency);
        Check(!emergency && brake == 0, "Release is clamped to zero");
        Console.WriteLine("Ryojo brake decoder tests passed.");
    }
}
