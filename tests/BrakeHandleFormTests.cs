using System;
using System.Reflection;
using System.Windows.Forms;
using Kusaanko.Bvets.NumerousControllerInterface;
using Kusaanko.Bvets.NumerousControllerInterface.Controller;

// The form only needs these analogue input operations in this isolated test.
namespace Kusaanko.Bvets.NumerousControllerInterface.Controller
{
    public class NCIController
    {
        public float Position;
        public float Minimum = 30;
        public float Maximum = 180;
        public bool Emergency;
        public bool IsAnalogueBrake() { return true; }
        public float GetAnalogueBrake() { return Position; }
        public float GetLegacyBrakeMinimum() { return Minimum; }
        public float GetLegacyBrakeMaximum() { return Maximum; }
        public float GetAnalogueBrakeMinimum() { return Minimum; }
        public float GetAnalogueBrakeMaximum() { return Maximum; }
        public bool IsAnalogueBrakeEmergency() { return Emergency; }
    }
}

internal static class BrakeHandleFormTests
{
    private static T Field<T>(BrakeHandleForm form, string name) where T : class
    {
        return (T)typeof(BrakeHandleForm).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
    }

    [STAThread]
    private static void Main()
    {
        try { Run(); }
        catch (Exception e) { Console.Error.WriteLine(e.GetType().FullName + ": " + e.Message); Environment.Exit(1); }
    }

    private static void Run()
    {
        NCIController controller = new NCIController { Position = 105f };
        BrakeHandleSettings settings = BrakeHandleSettings.CreateDefault();
        settings.Mode = BrakeHandleMode.Angle;
        settings.ReleasePosition = 0.2;
        settings.FullServicePosition = 0.8;
        using (BrakeHandleForm form = new BrakeHandleForm(settings, controller, 0, false))
        {
            DataGridView grid = Field<DataGridView>(form, "angleGrid");
            CheckBox uniform = Field<CheckBox>(form, "uniformCheckBox");
            NumericUpDown count = Field<NumericUpDown>(form, "notchCountNumeric");
            Label range = Field<Label>(form, "holdRangeLabel");
            Label current = Field<Label>(form, "holdInputLabel");
            if (!range.Text.Contains("0.25") || !range.Text.Contains("0.65") || !current.Text.Contains("保ち"))
                throw new Exception("The hold range and current operation were not shown");
            Field<NumericUpDown>(form, "deadZoneNumeric").Value = 0.1m;
            if (!range.Text.Contains("0.35") || !range.Text.Contains("0.55"))
                throw new Exception("The displayed hold range did not update");
            controller.Position = 60f;
            typeof(BrakeHandleForm).GetMethod("captureHoldBoundary_Click", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(form, new object[] { Field<Button>(form, "captureHoldLowerButton"), EventArgs.Empty });
            controller.Position = 135f;
            typeof(BrakeHandleForm).GetMethod("captureHoldBoundary_Click", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(form, new object[] { Field<Button>(form, "captureHoldUpperButton"), EventArgs.Empty });
            if (!range.Text.Contains("0.2") || !range.Text.Contains("0.7"))
                throw new Exception("The hold boundaries were not captured: " + range.Text);
            controller.Position = 105f;
            if (grid.Rows.Count != 7 || !uniform.Checked) throw new Exception("Initial uniform profile was not displayed");
            typeof(BrakeHandleForm).GetMethod("angleGrid_CellContentClick", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(form, new object[] { grid, new DataGridViewCellEventArgs(2, 2) });
            if (uniform.Checked || Math.Abs(form.Result.Profiles[0].Thresholds[2] - 0.5) > 0.01)
                throw new Exception("Current calibrated position was not captured in the selected row");
            grid.Rows[0].Cells[1].Value = "0.25";
            typeof(BrakeHandleForm).GetMethod("angleGrid_CellEndEdit", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(form, new object[] { grid, new DataGridViewCellEventArgs(1, 0) });
            if (form.Result.Profiles[0].Thresholds[0] != 0.25) throw new Exception("Editing a table cell was not saved");
            count.Value = 8;
            if (grid.Rows.Count != 8 || form.Result.Profiles[0].Thresholds.Count != 8)
                throw new Exception("Changing the notch count did not update the table and profile");
            if (settings.Profiles[0].Thresholds.Count != 0) throw new Exception("Editing changed the original settings");
        }
        using (BrakeHandleForm startup = new BrakeHandleForm(settings, controller, 8, true))
        {
            if (Field<DataGridView>(startup, "angleGrid").Rows.Count != 8)
                throw new Exception("Startup did not show the vehicle's notch count");
        }
        NCIController signedController = new NCIController { Minimum = -30, Maximum = 180, Position = -15 };
        using (BrakeHandleForm signed = new BrakeHandleForm(settings, signedController, 0, false))
        {
            Button capture = Field<Button>(signed, "captureHoldButton");
            typeof(BrakeHandleForm).GetMethod("captureCalibration_Click", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(signed, new object[] { capture, EventArgs.Empty });
            if (Math.Abs(Field<NumericUpDown>(signed, "holdNumeric").Value - 0.0714m) > 0.0001m)
                throw new Exception("Negative input angle was not captured");
            DataGridView signedGrid = Field<DataGridView>(signed, "angleGrid");
            typeof(BrakeHandleForm).GetMethod("angleGrid_CellContentClick", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(signed, new object[] { signedGrid, new DataGridViewCellEventArgs(2, 0) });
            if (Math.Abs(signed.Result.Profiles[0].Thresholds[0] - 0.0714) > 0.00001)
                throw new Exception("Negative input angle was not captured as a notch threshold");
        }
        Console.WriteLine("Brake handle form tests passed.");
    }
}
