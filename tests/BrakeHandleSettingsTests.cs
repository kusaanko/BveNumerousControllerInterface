using System;
using System.IO;
using System.Runtime.Serialization;
using Kusaanko.Bvets.NumerousControllerInterface;

internal static class BrakeHandleSettingsTests
{
    private static void Equal(int expected, int actual)
    {
        if (expected != actual) throw new Exception("Expected " + expected + ", got " + actual);
    }

    private static void Main()
    {
        BrakeHandleSettings settings = BrakeHandleSettings.CreateDefault();
        BrakeHandleState state = new BrakeHandleState();
        double normalized;
        if (!BrakeInputScale.TryNormalize(-30, -30, 180, out normalized) || normalized != 0 ||
            !BrakeInputScale.TryNormalize(180, -30, 180, out normalized) || normalized != 1 ||
            !BrakeInputScale.TryNormalize(0, -30, 180, out normalized) || Math.Abs(normalized - 1.0 / 7) > 0.0001 ||
            BrakeInputScale.TryNormalize(-31, -30, 180, out normalized))
            throw new Exception("Signed angle normalization failed");
        settings.Mode = BrakeHandleMode.Angle;
        Equal(0, state.Update(settings, 0, false, 8, 0, 0, 1));
        Equal(7, state.Update(settings, 0.34, false, 8, 0, 0, 1));
        Equal(8, state.Update(settings, 0, true, 8, 0, 0, 1));
        BrakeHandleSettings legacy = BrakeHandleSettings.CreateDefault();
        legacy.Profiles[0].UsesPositions = false;
        legacy.Profiles[0].UsesInputAngles = true;
        legacy.Profiles[0].MaximumAngle = 150;
        legacy.Profiles[0].Thresholds.AddRange(new double[] { 60, 105, 150 });
        legacy.ConvertLegacyAngles(30, 180);
        if (Math.Abs(legacy.Profiles[0].Thresholds[0] - 0.2) > 0.0001 ||
            Math.Abs(legacy.Profiles[0].Thresholds[1] - 0.5) > 0.0001 || Math.Abs(legacy.Profiles[0].MaximumAngle - 0.8) > 0.0001)
            throw new Exception("Input angle migration failed");
        legacy.ConvertLegacyAngles(30, 180);
        if (Math.Abs(legacy.Profiles[0].Thresholds[0] - 0.2) > 0.0001) throw new Exception("Migration applied twice");
        legacy.Mode = BrakeHandleMode.Angle;
        Equal(2, state.Update(legacy, 0.5, false, 4, 0, 0, 1));
        BrakeHandleSettings older = BrakeHandleSettings.CreateDefault();
        older.ReleasePosition = 0.2; older.FullServicePosition = 0.8;
        older.Profiles[0].UsesPositions = false; older.Profiles[0].UsesInputAngles = false;
        older.Profiles[0].MaximumAngle = 80;
        older.Profiles[0].Thresholds.AddRange(new double[] { 10, 40, 80 });
        older.ConvertLegacyAngles(30, 180);
        if (Math.Abs(older.Profiles[0].Thresholds[0] - 0.275) > 0.0001 ||
            Math.Abs(older.Profiles[0].Thresholds[1] - 0.5) > 0.0001 || Math.Abs(older.Profiles[0].MaximumAngle - 0.8) > 0.0001)
            throw new Exception("Older angle migration failed");
        settings.Profiles[0].Thresholds.Add(0.2);
        settings.Mode = BrakeHandleMode.ManualLap;
        CheckHoldRange(settings);
        state.Reset(0);
        Equal(0, state.Update(settings, 0.5, false, 8, 1, 0, 1));
        Equal(1, state.Update(settings, 1, false, 8, 1, 0, 1));
        Equal(1, state.Update(settings, 0.5, false, 8, 2, 0, 1));
        Equal(0, state.Update(settings, 0, false, 8, 1, 0, 1));
        Equal(8, state.Update(settings, 0, true, 8, 1, 0, 1));
        Equal(7, state.Update(settings, 0.5, false, 8, 0, 0, 1));
        BrakeHandleSettings clone = settings.Clone();
        clone.Profiles[0].Thresholds[0] = 1;
        if (settings.Profiles[0].Thresholds[0] != 0.2) throw new Exception("Clone shares thresholds");
        BrakeHandleSettings before = settings.Clone();
        BrakeHandleSettings active = before.Clone();
        active.Mode = BrakeHandleMode.Angle;
        BrakeHandleSettings after = before.Clone();
        after.HoldPosition = 0.32;
        BrakeHandleSettings updated = BrakeHandleSettings.UpdateSession(active, before, after);
        if (updated.Mode != BrakeHandleMode.Angle || updated.HoldPosition != 0.32)
            throw new Exception("Updating calibration did not preserve the session selection");
        after.Mode = BrakeHandleMode.Existing;
        if (BrakeHandleSettings.UpdateSession(active, before, after).Mode != BrakeHandleMode.Existing)
            throw new Exception("An explicit mode change was not applied");
        DataContractSerializer serializer = new DataContractSerializer(typeof(BrakeHandleSettings));
        using (MemoryStream stream = new MemoryStream())
        {
            serializer.WriteObject(stream, settings);
            stream.Position = 0;
            BrakeHandleSettings restored = (BrakeHandleSettings)serializer.ReadObject(stream);
            if (restored.Profiles[0].Thresholds[0] != 0.2 || !restored.Profiles[0].UsesPositions || restored.Mode != BrakeHandleMode.ManualLap)
                throw new Exception("Settings serialization failed");
        }
        Console.WriteLine("Brake handle tests passed.");
    }

    private static void CheckHoldRange(BrakeHandleSettings settings)
    {
        if (settings.HoldDeadZone != 0.20 || settings.HoldPosition != 0.45) throw new Exception("Default hold range");
        BrakeHandleState state = new BrakeHandleState();
        state.Reset(0.5);
        Equal(4, state.Update(settings, 0.26, false, 8, 1, 0, 1));
        Equal(4, state.Update(settings, 0.64, false, 8, 1, 0, 1));
        state.Reset(0.5);
        Equal(2, state.Update(settings, 0.24, false, 8, 1, 0, 1));
        state.Reset(0.5);
        Equal(5, state.Update(settings, 0.66, false, 8, 1, 0, 1));
        settings.HoldDeadZone = 0.05;
        state.Reset(0.5);
        Equal(2, state.Update(settings, 0.39, false, 8, 1, 0, 1));
        settings.HoldDeadZone = 0.20;
    }
}
