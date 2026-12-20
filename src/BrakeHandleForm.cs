using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using Kusaanko.Bvets.NumerousControllerInterface.Controller;

namespace Kusaanko.Bvets.NumerousControllerInterface
{
    internal sealed partial class BrakeHandleForm : Form
    {
        private readonly BrakeHandleSettings settings;
        private readonly NCIController controller;
        private readonly int serviceNotches;
        private readonly bool startup;
        private bool refreshing;

        internal BrakeHandleSettings Result { get { return settings; } }
        internal bool Remember { get { return rememberCheckBox.Checked; } }

        // WinForms デザイナー用。
        public BrakeHandleForm() : this(null, null, 0, false) { }

        internal BrakeHandleForm(BrakeHandleSettings source, NCIController input, int notches, bool onStart)
        {
            settings = (source ?? BrakeHandleSettings.CreateDefault()).Clone();
            controller = input;
            serviceNotches = Math.Max(0, notches);
            startup = onStart;
            if (controller != null) settings.ConvertLegacyAngles(controller.GetLegacyBrakeMinimum(), controller.GetLegacyBrakeMaximum());
            InitializeComponent();
            refreshing = true;
            ConfigureInputRange();
            modeComboBox.SelectedIndex = (int)settings.Mode >= 0 && (int)settings.Mode < 3 ? (int)settings.Mode : 0;
            askCheckBox.Checked = settings.AskAtStart;
            releaseNumeric.Value = Limit(releaseNumeric, InputValue(settings.ReleasePosition));
            fullNumeric.Value = Limit(fullNumeric, InputValue(settings.FullServicePosition));
            holdNumeric.Value = Limit(holdNumeric, InputValue(settings.HoldPosition));
            deadZoneNumeric.Value = Limit(deadZoneNumeric, settings.HoldDeadZone * InputSpan);
            applyNumeric.Value = Limit(applyNumeric, settings.ApplyRate);
            releaseRateNumeric.Value = Limit(releaseRateNumeric, settings.ReleaseRate);
            refreshing = false;
            if (startup)
            {
                Text = "ブレーキ操作の選択";
                askCheckBox.Visible = false;
                calibrationGroupBox.Visible = false;
                profileNameTextBox.ReadOnly = true;
                maxAngleNumeric.Enabled = false;
                notchCountNumeric.Enabled = false;
                uniformCheckBox.Enabled = false;
                currentAngleLabel.Visible = false;
                addButton.Visible = false;
                copyButton.Visible = false;
                deleteButton.Visible = false;
                captureColumn.Visible = false;
                angleColumn.ReadOnly = true;
                ClientSize = new System.Drawing.Size(ClientSize.Width, 515);
            }
            else
            {
                rememberCheckBox.Visible = false;
            }
            RefreshProfiles(settings.SelectedProfile);
            UpdateMode();
            inputTimer.Enabled = controller != null && !startup;
            UpdateCurrentAngle();
            UpdateHoldRange();
        }

        private static decimal Limit(NumericUpDown control, double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return control.Minimum;
            return (decimal)Math.Max((double)control.Minimum, Math.Min((double)control.Maximum, value));
        }

        private double InputMinimum { get { return 0; } }
        private double InputMaximum { get { return 1; } }
        private double InputSpan { get { return InputMaximum - InputMinimum; } }
        private double InputValue(double normalized) { return BrakeInputScale.ToInput(normalized, InputMinimum, InputMaximum); }
        private void ConfigureInputRange()
        {
            if (double.IsNaN(InputMinimum) || double.IsInfinity(InputMinimum) || double.IsNaN(InputMaximum) ||
                double.IsInfinity(InputMaximum) || InputMinimum >= InputMaximum || InputMinimum < -360 || InputMaximum > 360)
                throw new ArgumentException("アナログブレーキの入力範囲が無効です。");
            NumericUpDown[] positions = { releaseNumeric, fullNumeric, holdNumeric, deadZoneNumeric, maxAngleNumeric };
            foreach (NumericUpDown input in positions) { input.DecimalPlaces = 4; input.Increment = 0.01m; }
            maxAngleNumeric.Minimum = -360; maxAngleNumeric.Maximum = 360;
            positions = new NumericUpDown[] { releaseNumeric, fullNumeric, holdNumeric };
            foreach (NumericUpDown input in positions)
            {
                input.Minimum = (decimal)Math.Min(-360, InputMinimum);
                input.Maximum = (decimal)Math.Max(360, InputMaximum);
                input.Minimum = (decimal)InputMinimum;
                input.Maximum = (decimal)InputMaximum;
            }
            deadZoneNumeric.Maximum = (decimal)(InputSpan / 2);
        }

        private BrakeAngleProfile SelectedProfile
        {
            get { return profilesListBox.SelectedIndex < 0 ? null : settings.Profiles[profilesListBox.SelectedIndex]; }
        }

        private void RefreshProfiles(int selected)
        {
            refreshing = true;
            profilesListBox.Items.Clear();
            if (settings.Profiles != null)
                foreach (BrakeAngleProfile profile in settings.Profiles) profilesListBox.Items.Add(profile.Name);
            if (profilesListBox.Items.Count > 0)
                profilesListBox.SelectedIndex = Math.Max(0, Math.Min(selected, profilesListBox.Items.Count - 1));
            refreshing = false;
            LoadProfile();
        }

        private void LoadProfile()
        {
            if (refreshing) return;
            BrakeAngleProfile profile = SelectedProfile;
            refreshing = true;
            profileNameTextBox.Text = profile == null ? "" : profile.Name;
            maxAngleNumeric.Value = Limit(maxAngleNumeric, profile == null ? 1 : profile.MaximumAngle);
            bool uniform = profile == null || profile.Thresholds == null || profile.Thresholds.Count == 0;
            uniformCheckBox.Checked = uniform;
            notchCountLabel.Text = uniform ? "表示段数（参考）:" : "常用ノッチ段数:";
            int count = uniform ? (serviceNotches > 0 ? serviceNotches : 7) : profile.Thresholds.Count;
            notchCountNumeric.Value = Limit(notchCountNumeric, count);
            refreshing = false;
            RefreshGrid();
            UpdateCurrentAngle();
        }

        private void RefreshGrid()
        {
            if (refreshing) return;
            refreshing = true;
            angleGrid.Rows.Clear();
            BrakeAngleProfile profile = SelectedProfile;
            if (profile != null)
            {
                int count = (int)notchCountNumeric.Value;
                bool uniform = uniformCheckBox.Checked;
                for (int i = 0; i < count; i++)
                {
                    double angle = profile.GetThreshold(i + 1, count, (double)releaseNumeric.Value);
                    int row = angleGrid.Rows.Add("B" + (i + 1), Math.Round(angle, 4).ToString("0.####", CultureInfo.CurrentCulture), "現在位置を設定");
                    if (i == count - 1) angleGrid.Rows[row].HeaderCell.Value = "最大";
                }
                if (startup && !profile.IsValid(serviceNotches, (double)releaseNumeric.Value))
                    statusLabel.Text = "車両の常用段数とプロファイルが一致しません。";
                else
                    statusLabel.Text = uniform ? "車両の常用段数に合わせて均等に割り当てます。" : "開始位置を直接編集するか、現在位置を設定してください。";
            }
            angleColumn.ReadOnly = startup || uniformCheckBox.Checked;
            refreshing = false;
        }

        private void MaterializeProfile()
        {
            BrakeAngleProfile profile = SelectedProfile;
            if (profile == null || (profile.Thresholds != null && profile.Thresholds.Count > 0)) return;
            int count = (int)notchCountNumeric.Value;
            profile.Thresholds = new List<double>();
            double release = (double)releaseNumeric.Value;
            for (int i = 1; i <= count; i++) profile.Thresholds.Add(release + (profile.MaximumAngle - release) * i / count);
        }

        private void profilesListBox_SelectedIndexChanged(object sender, EventArgs e) { LoadProfile(); }
        private void modeComboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdateMode(); }
        private void UpdateMode()
        {
            bool angle = modeComboBox.SelectedIndex == (int)BrakeHandleMode.Angle;
            profileGroupBox.Enabled = angle;
            modeHelpLabel.Text = modeComboBox.SelectedIndex == (int)BrakeHandleMode.ManualLap
                ? "保持位置を境に、加圧・減圧している時間で制動指令が変化します。" : "非常位置はコントローラーから別に判定します。";
        }
        private void profileNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (refreshing || startup || SelectedProfile == null) return;
            int index = profilesListBox.SelectedIndex;
            settings.Profiles[index].Name = profileNameTextBox.Text;
            refreshing = true;
            profilesListBox.Items[index] = profileNameTextBox.Text;
            profilesListBox.SelectedIndex = index;
            refreshing = false;
        }
        private void maxAngleNumeric_ValueChanged(object sender, EventArgs e)
        {
            if (refreshing || startup || SelectedProfile == null) return;
            SelectedProfile.MaximumAngle = (double)maxAngleNumeric.Value;
            RefreshGrid(); UpdateCurrentAngle();
        }
        private void uniformCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (refreshing || startup || SelectedProfile == null) return;
            if (uniformCheckBox.Checked)
            {
                if (SelectedProfile.Thresholds != null && SelectedProfile.Thresholds.Count > 0 &&
                    MessageBox.Show(this, "個別に設定した位置を破棄し、均等割り当てに変更しますか？", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                { refreshing = true; uniformCheckBox.Checked = false; refreshing = false; return; }
                SelectedProfile.Thresholds = new List<double>();
            }
            else MaterializeProfile();
            notchCountLabel.Text = uniformCheckBox.Checked ? "表示段数（参考）:" : "常用ノッチ段数:";
            RefreshGrid();
        }
        private void notchCountNumeric_ValueChanged(object sender, EventArgs e)
        {
            if (refreshing || startup || SelectedProfile == null) return;
            if (!uniformCheckBox.Checked)
            {
                List<double> values = SelectedProfile.Thresholds;
                int count = (int)notchCountNumeric.Value;
                while (values.Count > count) values.RemoveAt(values.Count - 1);
                while (values.Count < count)
                {
                    double start = (double)releaseNumeric.Value, widest = 0;
                    int insertAt = values.Count;
                    for (int i = 0; i <= values.Count; i++)
                    {
                        double end = i == values.Count ? SelectedProfile.MaximumAngle : values[i];
                        if (end - start > widest) { widest = end - start; insertAt = i; }
                        start = end;
                    }
                    double lower = insertAt == 0 ? (double)releaseNumeric.Value : values[insertAt - 1];
                    double upper = insertAt == values.Count ? SelectedProfile.MaximumAngle : values[insertAt];
                    values.Insert(insertAt, (lower + upper) / 2);
                }
            }
            RefreshGrid();
        }
        private void angleGrid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (startup || refreshing || e.ColumnIndex != angleColumn.Index || uniformCheckBox.Checked) return;
            double angle;
            if (!double.TryParse(Convert.ToString(e.FormattedValue), NumberStyles.Float, CultureInfo.CurrentCulture, out angle) ||
                double.IsNaN(angle) || double.IsInfinity(angle) || angle < -360 || angle > SelectedProfile.MaximumAngle)
            { angleGrid.Rows[e.RowIndex].ErrorText = "常用最大位置以下の数値を入力してください。"; e.Cancel = true; }
            else angleGrid.Rows[e.RowIndex].ErrorText = "";
        }
        private void angleGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (startup || refreshing || e.RowIndex < 0 || e.ColumnIndex != angleColumn.Index || uniformCheckBox.Checked) return;
            double angle;
            if (double.TryParse(Convert.ToString(angleGrid.Rows[e.RowIndex].Cells[angleColumn.Index].Value), NumberStyles.Float, CultureInfo.CurrentCulture, out angle))
                SelectedProfile.Thresholds[e.RowIndex] = angle;
        }
        private void angleGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (startup || e.RowIndex < 0 || e.ColumnIndex != captureColumn.Index || SelectedProfile == null) return;
            double angle;
            if (!TryCurrentAngle(out angle)) { MessageBox.Show(this, "コントローラーの入力と校正値を確認してください。非常位置では取得できません。", Text); return; }
            angle = Math.Round(angle, 4);
            if (angle > SelectedProfile.MaximumAngle) maxAngleNumeric.Value = Limit(maxAngleNumeric, angle);
            if (uniformCheckBox.Checked)
            {
                MaterializeProfile(); refreshing = true; uniformCheckBox.Checked = false; refreshing = false;
                notchCountLabel.Text = "常用ノッチ段数:";
            }
            SelectedProfile.Thresholds[e.RowIndex] = angle;
            RefreshGrid();
        }
        private bool TryCurrentAngle(out double angle)
        {
            angle = 0;
            if (controller == null || !controller.IsAnalogueBrake() || controller.IsAnalogueBrakeEmergency()) return false;
            return BrakeInputScale.TryNormalize(controller.GetAnalogueBrake(), controller.GetAnalogueBrakeMinimum(), controller.GetAnalogueBrakeMaximum(), out angle);
        }
        private void UpdateCurrentAngle()
        {
            if (startup) return;
            double angle, normalized;
            if (controller != null && !controller.IsAnalogueBrakeEmergency() &&
                BrakeInputScale.TryNormalize(controller.GetAnalogueBrake(), controller.GetAnalogueBrakeMinimum(), controller.GetAnalogueBrakeMaximum(), out normalized) && TryCurrentAngle(out angle))
                currentAngleLabel.Text = "入力位置: " + angle.ToString("0.####");
            else currentAngleLabel.Text = "入力位置: 取得できません";
            UpdateHoldRange();
        }
        private void UpdateHoldRange()
        {
            double center = (double)holdNumeric.Value;
            double width = (double)deadZoneNumeric.Value;
            double lower = Math.Max(InputMinimum, center - width);
            double upper = Math.Min(InputMaximum, center + width);
            holdRangeLabel.Text = "保ちの範囲: " + lower.ToString("0.####") + " ～ " + upper.ToString("0.####");
            if (controller == null || !controller.IsAnalogueBrake())
            {
                holdInputLabel.Text = "現在入力: 取得できません";
                return;
            }
            if (controller.IsAnalogueBrakeEmergency())
            {
                holdInputLabel.Text = "現在入力: 非常";
                return;
            }
            double normalized;
            if (!BrakeInputScale.TryNormalize(controller.GetAnalogueBrake(), controller.GetAnalogueBrakeMinimum(), controller.GetAnalogueBrakeMaximum(), out normalized))
            {
                holdInputLabel.Text = "現在入力: 取得できません";
                return;
            }
            double input = normalized;
            string operation = input < center - width ? "減圧" : input > center + width ? "加圧" : "保ち";
            holdInputLabel.Text = "現在入力: " + input.ToString("0.####") + "（" + operation + "）";
        }
        private void inputTimer_Tick(object sender, EventArgs e) { UpdateCurrentAngle(); }
        private void calibrationNumeric_ValueChanged(object sender, EventArgs e) { if (!refreshing) RefreshGrid(); UpdateCurrentAngle(); }
        private void holdRange_ValueChanged(object sender, EventArgs e) { UpdateHoldRange(); }
        private void addButton_Click(object sender, EventArgs e)
        {
            if (settings.Profiles == null) settings.Profiles = new List<BrakeAngleProfile>();
            settings.Profiles.Add(new BrakeAngleProfile { Name = "新規プロファイル", MaximumAngle = (double)fullNumeric.Value, UsesPositions = true });
            RefreshProfiles(settings.Profiles.Count - 1);
        }
        private void copyButton_Click(object sender, EventArgs e)
        {
            if (SelectedProfile == null) return;
            BrakeAngleProfile profile = SelectedProfile.Clone(); profile.Name += " のコピー";
            settings.Profiles.Add(profile); RefreshProfiles(settings.Profiles.Count - 1);
        }
        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (SelectedProfile == null || settings.Profiles.Count <= 1) return;
            if (MessageBox.Show(this, "選択したプロファイルを削除しますか？", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int index = profilesListBox.SelectedIndex; settings.Profiles.RemoveAt(index); RefreshProfiles(index);
        }
        private void captureCalibration_Click(object sender, EventArgs e)
        {
            if (controller == null || !controller.IsAnalogueBrake() || controller.IsAnalogueBrakeEmergency())
            { MessageBox.Show(this, "非常位置以外でコントローラーの入力を確認してください。", Text); return; }
            double normalized;
            if (!BrakeInputScale.TryNormalize(controller.GetAnalogueBrake(), controller.GetAnalogueBrakeMinimum(), controller.GetAnalogueBrakeMaximum(), out normalized)) return;
            double value = normalized;
            NumericUpDown target = sender == captureReleaseButton ? releaseNumeric : sender == captureFullButton ? fullNumeric : holdNumeric;
            target.Value = Limit(target, value);
        }
        private void captureHoldBoundary_Click(object sender, EventArgs e)
        {
            if (controller == null || !controller.IsAnalogueBrake() || controller.IsAnalogueBrakeEmergency())
            { MessageBox.Show(this, "非常位置以外でコントローラーの入力を確認してください。", Text); return; }
            double normalized;
            if (!BrakeInputScale.TryNormalize(controller.GetAnalogueBrake(), controller.GetAnalogueBrakeMinimum(), controller.GetAnalogueBrakeMaximum(), out normalized)) return;
            double value = normalized;
            decimal captured = Math.Round((decimal)value, 4, MidpointRounding.AwayFromZero);
            decimal center = holdNumeric.Value;
            decimal width = deadZoneNumeric.Value;
            decimal lower = sender == captureHoldLowerButton ? captured : Math.Max((decimal)InputMinimum, center - width);
            decimal upper = sender == captureHoldUpperButton ? captured : Math.Min((decimal)InputMaximum, center + width);
            decimal newCenter = Math.Round((lower + upper) / 2, 4, MidpointRounding.AwayFromZero);
            // 丸めで取得した境界が保ちの範囲外にならないよう、幅は切り上げる。
            decimal newWidth = Math.Ceiling(Math.Max(newCenter - lower, upper - newCenter) * 10000) / 10000;
            if (lower >= upper || newWidth > deadZoneNumeric.Maximum)
            { MessageBox.Show(this, "保ちの下限が上限より小さくなるように取得してください。", Text); return; }
            holdNumeric.Value = newCenter;
            deadZoneNumeric.Value = newWidth;
        }
        private void okButton_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren() || !angleGrid.EndEdit()) return;
            if (!startup)
            {
                if (fullNumeric.Value <= releaseNumeric.Value) { MessageBox.Show(this, "常用最大位置は切位置より大きくしてください。", Text); return; }
                for (int i = 0; i < settings.Profiles.Count; i++)
                {
                    BrakeAngleProfile p = settings.Profiles[i];
                    int count = p.Thresholds == null || p.Thresholds.Count == 0 ? 1 : p.Thresholds.Count;
                    if (string.IsNullOrEmpty(p.Name) || p.Name.Trim().Length == 0 || !p.IsValid(count, (double)releaseNumeric.Value))
                    { RefreshProfiles(i); MessageBox.Show(this, "プロファイル名と、昇順の開始位置を確認してください。", Text); return; }
                }
            }
            if (modeComboBox.SelectedIndex == (int)BrakeHandleMode.Angle && (SelectedProfile == null || (serviceNotches > 0 && !SelectedProfile.IsValid(serviceNotches, (double)releaseNumeric.Value))))
            { MessageBox.Show(this, "車両の常用段数に対応するプロファイルを選択してください。", Text); return; }
            settings.Mode = (BrakeHandleMode)modeComboBox.SelectedIndex;
            settings.SelectedProfile = Math.Max(0, profilesListBox.SelectedIndex);
            if (!startup)
            {
                double release, full, hold;
                if (!BrakeInputScale.TryNormalize((double)releaseNumeric.Value, InputMinimum, InputMaximum, out release) ||
                    !BrakeInputScale.TryNormalize((double)fullNumeric.Value, InputMinimum, InputMaximum, out full) ||
                    !BrakeInputScale.TryNormalize((double)holdNumeric.Value, InputMinimum, InputMaximum, out hold)) return;
                settings.AskAtStart = askCheckBox.Checked; settings.ReleasePosition = release; settings.FullServicePosition = full;
                settings.HoldPosition = hold; settings.HoldDeadZone = (double)deadZoneNumeric.Value / InputSpan;
                settings.ApplyRate = (double)applyNumeric.Value; settings.ReleaseRate = (double)releaseRateNumeric.Value;
            }
            DialogResult = DialogResult.OK; Close();
        }
    }
}
