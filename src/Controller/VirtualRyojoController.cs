#if DEBUG
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Kusaanko.Bvets.NumerousControllerInterface.Controller
{
    internal sealed class VirtualRyojoController : NCIController
    {
        private static readonly string[] ButtonNames = {
            "Horn", "Announce", "Camera", "Right doors", "Left doors", "SELECT", "START",
            "Pedal", "Up", "Right", "Down", "Left"
        };
        private readonly bool[] _buttons = new bool[12];
        private VirtualRyojoForm _form;
        private int _power;
        private float _brake;
        private bool _emergency;
        private bool _disposed;

        internal void SetPower(int power) { _power = power; }
        internal void SetBrake(byte raw) { RyojoBrakeDecoder.Decode(raw, ref _brake, ref _emergency); }
        internal void SetButton(int index, bool pressed) { _buttons[index] = pressed; }
        internal void ReleaseButtons() { Array.Clear(_buttons, 0, _buttons.Length); }

        internal void ShowControls()
        {
            if (_form == null || _form.IsDisposed) _form = new VirtualRyojoForm(this);
            _form.Show();
            _form.Activate();
        }

        public override bool[] GetButtons() { return (bool[])_buttons.Clone(); }
        public override string[] GetButtonNames() { return (string[])ButtonNames.Clone(); }
        public override int[] GetSliders() { return null; }
        public override string GetName() { return "[DEBUG] 仮想 電車でGO!旅情編 コントローラー"; }
        public override string GetControllerType() { return "Debug virtual TCPP-20014"; }
        public override int GetPowerCount() { return 4; }
        public override int GetPower() { return _power; }
        public override bool IsAnalogueBrake() { return true; }
        public override float GetAnalogueBrake() { return 30.0f + _brake * 150.0f; }
        public override float GetAnalogueBrakeMinimum() { return 30.0f; }
        public override float GetAnalogueBrakeMaximum() { return 180.0f; }
        public override bool IsAnalogueBrakeEmergency() { return _emergency; }
        public override bool IsDisposed() { return _disposed; }
        public override void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (_form != null && !_form.IsDisposed) _form.Dispose();
        }
    }

    internal sealed class VirtualRyojoForm : Form
    {
        private readonly VirtualRyojoController _controller;
        private readonly RyojoPanel _panel;

        internal VirtualRyojoForm(VirtualRyojoController controller)
        {
            _controller = controller;
            Text = "仮想旅情コントローラー (DEBUG)";
            ClientSize = new Size(900, 570);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.None;
            _panel = new RyojoPanel(controller) { Dock = DockStyle.Fill };
            Controls.Add(_panel);
            Deactivate += delegate { _controller.ReleaseButtons(); };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                _controller.ReleaseButtons();
                Hide();
            }
            base.OnFormClosing(e);
        }
    }

    // Angles are measured clockwise from the right in screen coordinates.
    internal static class RyojoLeverMapping
    {
        internal static double BrakeAngle(byte raw)
        {
            return 150.0 * (0xD7 - Math.Max(0x23, Math.Min((int)raw, 0xD7))) / (0xD7 - 0x23);
        }

        internal static byte BrakeRaw(double angle)
        {
            angle = Math.Max(0, Math.Min(150, angle));
            return (byte)Math.Round(0x23 + (150 - angle) * (0xD7 - 0x23) / 150.0, MidpointRounding.AwayFromZero);
        }

        // A cursor above the dial is clamped to the nearest end of the arc.
        internal static double ClampArc(double angle, double minimum, double maximum)
        {
            if (angle < 0) angle += 360;
            if (angle <= maximum) return Math.Max(minimum, angle);
            double distanceToMax = angle - maximum;
            double distanceToMin = 360 - angle + minimum;
            return distanceToMax <= distanceToMin ? maximum : minimum;
        }
    }

    internal sealed class RyojoPanel : Panel
    {
        private static readonly Point PowerCenter = new Point(200, 178);
        private static readonly Point BrakeCenter = new Point(643, 178);
        private readonly VirtualRyojoController _controller;
        private byte _rawBrake = 0x23;
        private int _power;
        private int _dragging; // 1: power, 2: brake

        internal RyojoPanel(VirtualRyojoController controller)
        {
            _controller = controller;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(96, 206, 198);
            _controller.SetBrake(_rawBrake);
            AddButton("左", 4, 92, 342, 76, 34, Color.IndianRed);
            AddButton("右", 3, 230, 342, 76, 34, Color.IndianRed);
            AddButton("視点切替", 2, 395, 350, 85, 35, Color.DodgerBlue);
            AddButton("アナウンス", 1, 510, 350, 115, 45, Color.LightSeaGreen);
            AddButton("警笛", 0, 653, 350, 80, 40, Color.Gold);
            AddButton("↑", 8, 137, 413, 42, 33, Color.MediumPurple);
            AddButton("←", 11, 92, 448, 42, 33, Color.MediumPurple);
            AddButton("→", 9, 182, 448, 42, 33, Color.MediumPurple);
            AddButton("↓", 10, 137, 483, 42, 33, Color.MediumPurple);
            AddButton("SELECT", 5, 251, 418, 76, 32, Color.MediumPurple);
            AddButton("START", 6, 251, 472, 76, 32, Color.MediumPurple);
            AddButton("ペダル", 7, 653, 485, 90, 36, Color.FromArgb(213, 232, 228));
        }

        private void AddButton(string text, int index, int x, int y, int width, int height, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.SetBounds(x, y, width, height);
            button.BackColor = color;
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.MouseDown += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) _controller.SetButton(index, true); };
            button.MouseUp += delegate { _controller.SetButton(index, false); };
            button.MouseCaptureChanged += delegate { if (!button.Capture) _controller.SetButton(index, false); };
            button.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Space) _controller.SetButton(index, true); };
            button.KeyUp += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Space) _controller.SetButton(index, false); };
            button.LostFocus += delegate { _controller.SetButton(index, false); };
            Controls.Add(button);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush dark = new SolidBrush(Color.FromArgb(36, 48, 47)))
            using (SolidBrush text = new SolidBrush(Color.FromArgb(24, 76, 72)))
            using (SolidBrush white = new SolidBrush(Color.White))
            using (SolidBrush metal = new SolidBrush(Color.FromArgb(195, 204, 190)))
            using (SolidBrush wooden = new SolidBrush(Color.FromArgb(157, 98, 57)))
            using (SolidBrush grip = new SolidBrush(Color.FromArgb(22, 32, 32)))
            using (Pen yellow = new Pen(Color.FromArgb(245, 217, 53), 9))
            using (Pen powerPen = new Pen(Color.FromArgb(199, 208, 194), 17))
            using (Pen brakePen = new Pen(wooden.Color, 22))
            using (Font title = new Font(Font.FontFamily, 12, FontStyle.Bold))
            using (Font small = new Font(Font.FontFamily, 10))
            {
                g.FillRoundedRectangle(dark, new Rectangle(45, 30, 310, 282), 16);
                g.DrawString("力行", title, white, 60, 43);
                g.DrawArc(yellow, PowerCenter.X - 110, PowerCenter.Y - 110, 220, 220, 20, 140);
                for (int i = 0; i <= 4; i++)
                {
                    PointF p = PointAt(PowerCenter, 20 + i * 35, 130);
                    g.DrawString(i == 0 ? "切" : i.ToString(), small, white, p.X - 8, p.Y - 8);
                }
                g.FillEllipse(metal, PowerCenter.X - 51, PowerCenter.Y - 51, 102, 102);
                PointF powerEnd = PointAt(PowerCenter, 20 + _power * 35, 85);
                g.DrawLine(powerPen, PowerCenter, powerEnd);
                g.FillEllipse(grip, powerEnd.X - 18, powerEnd.Y - 18, 36, 36);
                g.FillEllipse(dark, PowerCenter.X - 10, PowerCenter.Y - 10, 20, 20);

                g.DrawString("ブレーキ", title, text, 504, 39);
                g.FillEllipse(dark, BrakeCenter.X - 133, BrakeCenter.Y - 133, 266, 266);
                g.DrawArc(yellow, BrakeCenter.X - 116, BrakeCenter.Y - 116, 232, 232, 0, 150);
                g.DrawString("減圧", small, white, 511, 264);
                g.DrawString("保ち", small, white, 635, 285);
                g.DrawString("加圧", small, white, 732, 245);
                g.DrawString("非常", small, white, 773, 170);
                g.FillEllipse(metal, BrakeCenter.X - 53, BrakeCenter.Y - 53, 106, 106);
                PointF brakeEnd = PointAt(BrakeCenter, RyojoLeverMapping.BrakeAngle(_rawBrake), 113);
                g.DrawLine(brakePen, BrakeCenter, brakeEnd);
                g.FillEllipse(metal, BrakeCenter.X - 18, BrakeCenter.Y - 18, 36, 36);
                g.FillEllipse(dark, BrakeCenter.X - 8, BrakeCenter.Y - 8, 16, 16);

                g.DrawString("扉開閉", title, text, 170, 318);
                g.DrawString("十字キー", small, text, 95, 390);
                g.DrawString("入力状態", title, text, 400, 424);
                g.DrawString(string.Format("力行 P{0}     生値 0x{1:X2}     角度 {2:0.0}°     非常 {3}",
                    _power, _rawBrake, _controller.GetAnalogueBrake(), _controller.IsAnalogueBrakeEmergency() ? "ON" : "OFF"), small, text, 400, 451);
                g.DrawString("レバーをドラッグして操作", small, text, 400, 510);
            }
        }

        private static PointF PointAt(Point center, double degrees, double distance)
        {
            double radians = degrees * Math.PI / 180.0;
            return new PointF((float)(center.X + Math.Cos(radians) * distance), (float)(center.Y + Math.Sin(radians) * distance));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (Distance(e.Location, PowerCenter) <= 145) _dragging = 1;
            else if (Distance(e.Location, BrakeCenter) <= 155) _dragging = 2;
            if (_dragging != 0) { Capture = true; MoveLever(e.Location); }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging != 0) MoveLever(e.Location);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left) { _dragging = 0; Capture = false; }
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture) _dragging = 0;
        }

        private static double Distance(Point a, Point b)
        {
            return Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
        }

        private void MoveLever(Point location)
        {
            Point center = _dragging == 1 ? PowerCenter : BrakeCenter;
            if (Distance(location, center) < 8) return;
            double angle = Math.Atan2(location.Y - center.Y, location.X - center.X) * 180 / Math.PI;
            if (_dragging == 1)
            {
                angle = RyojoLeverMapping.ClampArc(angle, 20, 160);
                _power = (int)Math.Round((angle - 20) / 35, MidpointRounding.AwayFromZero);
                _controller.SetPower(_power);
            }
            else
            {
                angle = RyojoLeverMapping.ClampArc(angle, 0, 150);
                _rawBrake = RyojoLeverMapping.BrakeRaw(angle);
                _controller.SetBrake(_rawBrake);
            }
            Invalidate();
        }
    }

    internal static class GraphicsExtensions
    {
        internal static void FillRoundedRectangle(this Graphics graphics, Brush brush, Rectangle bounds, int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int diameter = radius * 2;
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                graphics.FillPath(brush, path);
            }
        }
    }
}
#endif
