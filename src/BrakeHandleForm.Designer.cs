namespace Kusaanko.Bvets.NumerousControllerInterface
{
    partial class BrakeHandleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.modeLabel = new System.Windows.Forms.Label();
            this.modeComboBox = new System.Windows.Forms.ComboBox();
            this.modeHelpLabel = new System.Windows.Forms.Label();
            this.profileGroupBox = new System.Windows.Forms.GroupBox();
            this.profilesLabel = new System.Windows.Forms.Label();
            this.profilesListBox = new System.Windows.Forms.ListBox();
            this.addButton = new System.Windows.Forms.Button();
            this.copyButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.profileNameLabel = new System.Windows.Forms.Label();
            this.profileNameTextBox = new System.Windows.Forms.TextBox();
            this.maxAngleLabel = new System.Windows.Forms.Label();
            this.maxAngleNumeric = new System.Windows.Forms.NumericUpDown();
            this.degreesLabel = new System.Windows.Forms.Label();
            this.notchCountLabel = new System.Windows.Forms.Label();
            this.notchCountNumeric = new System.Windows.Forms.NumericUpDown();
            this.uniformCheckBox = new System.Windows.Forms.CheckBox();
            this.currentAngleLabel = new System.Windows.Forms.Label();
            this.angleGrid = new System.Windows.Forms.DataGridView();
            this.notchColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.angleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.captureColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.statusLabel = new System.Windows.Forms.Label();
            this.askCheckBox = new System.Windows.Forms.CheckBox();
            this.rememberCheckBox = new System.Windows.Forms.CheckBox();
            this.calibrationGroupBox = new System.Windows.Forms.GroupBox();
            this.releaseLabel = new System.Windows.Forms.Label();
            this.releaseNumeric = new System.Windows.Forms.NumericUpDown();
            this.captureReleaseButton = new System.Windows.Forms.Button();
            this.fullLabel = new System.Windows.Forms.Label();
            this.fullNumeric = new System.Windows.Forms.NumericUpDown();
            this.captureFullButton = new System.Windows.Forms.Button();
            this.holdLabel = new System.Windows.Forms.Label();
            this.holdNumeric = new System.Windows.Forms.NumericUpDown();
            this.captureHoldButton = new System.Windows.Forms.Button();
            this.deadZoneLabel = new System.Windows.Forms.Label();
            this.deadZoneNumeric = new System.Windows.Forms.NumericUpDown();
            this.holdRangeLabel = new System.Windows.Forms.Label();
            this.holdInputLabel = new System.Windows.Forms.Label();
            this.captureHoldLowerButton = new System.Windows.Forms.Button();
            this.captureHoldUpperButton = new System.Windows.Forms.Button();
            this.applyLabel = new System.Windows.Forms.Label();
            this.applyNumeric = new System.Windows.Forms.NumericUpDown();
            this.releaseRateLabel = new System.Windows.Forms.Label();
            this.releaseRateNumeric = new System.Windows.Forms.NumericUpDown();
            this.calibrationHelpLabel = new System.Windows.Forms.Label();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.inputTimer = new System.Windows.Forms.Timer(this.components);
            this.profileGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxAngleNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.notchCountNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.angleGrid)).BeginInit();
            this.calibrationGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.releaseNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fullNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.holdNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deadZoneNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.applyNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.releaseRateNumeric)).BeginInit();
            this.SuspendLayout();
            // 
            // modeLabel
            // 
            this.modeLabel.Location = new System.Drawing.Point(12, 16);
            this.modeLabel.Name = "modeLabel";
            this.modeLabel.Size = new System.Drawing.Size(75, 20);
            this.modeLabel.TabIndex = 0;
            this.modeLabel.Text = "操作方式:";
            // 
            // modeComboBox
            // 
            this.modeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.modeComboBox.Items.AddRange(new object[] {
            "従来の角度指定",
            "角度プロファイル",
            "加圧・保持・減圧"});
            this.modeComboBox.Location = new System.Drawing.Point(90, 13);
            this.modeComboBox.Name = "modeComboBox";
            this.modeComboBox.Size = new System.Drawing.Size(220, 23);
            this.modeComboBox.TabIndex = 1;
            this.modeComboBox.SelectedIndexChanged += new System.EventHandler(this.modeComboBox_SelectedIndexChanged);
            // 
            // modeHelpLabel
            // 
            this.modeHelpLabel.Location = new System.Drawing.Point(330, 16);
            this.modeHelpLabel.Name = "modeHelpLabel";
            this.modeHelpLabel.Size = new System.Drawing.Size(550, 22);
            this.modeHelpLabel.TabIndex = 2;
            // 
            // profileGroupBox
            // 
            this.profileGroupBox.Controls.Add(this.profilesLabel);
            this.profileGroupBox.Controls.Add(this.profilesListBox);
            this.profileGroupBox.Controls.Add(this.addButton);
            this.profileGroupBox.Controls.Add(this.copyButton);
            this.profileGroupBox.Controls.Add(this.deleteButton);
            this.profileGroupBox.Controls.Add(this.profileNameLabel);
            this.profileGroupBox.Controls.Add(this.profileNameTextBox);
            this.profileGroupBox.Controls.Add(this.maxAngleLabel);
            this.profileGroupBox.Controls.Add(this.maxAngleNumeric);
            this.profileGroupBox.Controls.Add(this.degreesLabel);
            this.profileGroupBox.Controls.Add(this.notchCountLabel);
            this.profileGroupBox.Controls.Add(this.notchCountNumeric);
            this.profileGroupBox.Controls.Add(this.uniformCheckBox);
            this.profileGroupBox.Controls.Add(this.currentAngleLabel);
            this.profileGroupBox.Controls.Add(this.angleGrid);
            this.profileGroupBox.Controls.Add(this.statusLabel);
            this.profileGroupBox.Location = new System.Drawing.Point(12, 48);
            this.profileGroupBox.Name = "profileGroupBox";
            this.profileGroupBox.Size = new System.Drawing.Size(856, 382);
            this.profileGroupBox.TabIndex = 3;
            this.profileGroupBox.TabStop = false;
            this.profileGroupBox.Text = "角度プロファイル";
            // 
            // profilesLabel
            // 
            this.profilesLabel.Location = new System.Drawing.Point(12, 23);
            this.profilesLabel.Name = "profilesLabel";
            this.profilesLabel.Size = new System.Drawing.Size(220, 20);
            this.profilesLabel.TabIndex = 0;
            this.profilesLabel.Text = "プロファイル:";
            // 
            // profilesListBox
            // 
            this.profilesListBox.ItemHeight = 15;
            this.profilesListBox.Location = new System.Drawing.Point(12, 45);
            this.profilesListBox.Name = "profilesListBox";
            this.profilesListBox.Size = new System.Drawing.Size(240, 184);
            this.profilesListBox.TabIndex = 1;
            this.profilesListBox.SelectedIndexChanged += new System.EventHandler(this.profilesListBox_SelectedIndexChanged);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(12, 238);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(72, 25);
            this.addButton.TabIndex = 2;
            this.addButton.Text = "新規";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // copyButton
            // 
            this.copyButton.Location = new System.Drawing.Point(90, 238);
            this.copyButton.Name = "copyButton";
            this.copyButton.Size = new System.Drawing.Size(72, 25);
            this.copyButton.TabIndex = 3;
            this.copyButton.Text = "複製";
            this.copyButton.UseVisualStyleBackColor = true;
            this.copyButton.Click += new System.EventHandler(this.copyButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(168, 238);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(84, 25);
            this.deleteButton.TabIndex = 4;
            this.deleteButton.Text = "削除";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // profileNameLabel
            // 
            this.profileNameLabel.Location = new System.Drawing.Point(270, 23);
            this.profileNameLabel.Name = "profileNameLabel";
            this.profileNameLabel.Size = new System.Drawing.Size(52, 20);
            this.profileNameLabel.TabIndex = 5;
            this.profileNameLabel.Text = "名前:";
            // 
            // profileNameTextBox
            // 
            this.profileNameTextBox.Location = new System.Drawing.Point(325, 20);
            this.profileNameTextBox.Name = "profileNameTextBox";
            this.profileNameTextBox.Size = new System.Drawing.Size(240, 22);
            this.profileNameTextBox.TabIndex = 6;
            this.profileNameTextBox.TextChanged += new System.EventHandler(this.profileNameTextBox_TextChanged);
            // 
            // maxAngleLabel
            // 
            this.maxAngleLabel.Location = new System.Drawing.Point(575, 23);
            this.maxAngleLabel.Name = "maxAngleLabel";
            this.maxAngleLabel.Size = new System.Drawing.Size(95, 20);
            this.maxAngleLabel.TabIndex = 7;
            this.maxAngleLabel.Text = "常用最大角度:";
            // 
            // maxAngleNumeric
            // 
            this.maxAngleNumeric.DecimalPlaces = 2;
            this.maxAngleNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.maxAngleNumeric.Location = new System.Drawing.Point(675, 20);
            this.maxAngleNumeric.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.maxAngleNumeric.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.maxAngleNumeric.Name = "maxAngleNumeric";
            this.maxAngleNumeric.Size = new System.Drawing.Size(85, 22);
            this.maxAngleNumeric.TabIndex = 8;
            this.maxAngleNumeric.ValueChanged += new System.EventHandler(this.maxAngleNumeric_ValueChanged);
            // 
            // degreesLabel
            // 
            this.degreesLabel.Location = new System.Drawing.Point(765, 23);
            this.degreesLabel.Name = "degreesLabel";
            this.degreesLabel.Size = new System.Drawing.Size(20, 20);
            this.degreesLabel.TabIndex = 9;
            this.degreesLabel.Text = "°";
            // 
            // notchCountLabel
            // 
            this.notchCountLabel.Location = new System.Drawing.Point(270, 57);
            this.notchCountLabel.Name = "notchCountLabel";
            this.notchCountLabel.Size = new System.Drawing.Size(112, 20);
            this.notchCountLabel.TabIndex = 10;
            this.notchCountLabel.Text = "常用ノッチ段数:";
            // 
            // notchCountNumeric
            // 
            this.notchCountNumeric.Location = new System.Drawing.Point(385, 54);
            this.notchCountNumeric.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.notchCountNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.notchCountNumeric.Name = "notchCountNumeric";
            this.notchCountNumeric.Size = new System.Drawing.Size(65, 22);
            this.notchCountNumeric.TabIndex = 11;
            this.notchCountNumeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.notchCountNumeric.ValueChanged += new System.EventHandler(this.notchCountNumeric_ValueChanged);
            // 
            // uniformCheckBox
            // 
            this.uniformCheckBox.Location = new System.Drawing.Point(465, 54);
            this.uniformCheckBox.Name = "uniformCheckBox";
            this.uniformCheckBox.Size = new System.Drawing.Size(340, 24);
            this.uniformCheckBox.TabIndex = 12;
            this.uniformCheckBox.Text = "車両の段数に合わせて均等に割り当て";
            this.uniformCheckBox.CheckedChanged += new System.EventHandler(this.uniformCheckBox_CheckedChanged);
            // 
            // currentAngleLabel
            // 
            this.currentAngleLabel.Location = new System.Drawing.Point(270, 84);
            this.currentAngleLabel.Name = "currentAngleLabel";
            this.currentAngleLabel.Size = new System.Drawing.Size(530, 20);
            this.currentAngleLabel.TabIndex = 13;
            this.currentAngleLabel.Text = "現在角度: 取得できません";
            // 
            // angleGrid
            // 
            this.angleGrid.AllowUserToAddRows = false;
            this.angleGrid.AllowUserToDeleteRows = false;
            this.angleGrid.AllowUserToResizeRows = false;
            this.angleGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.angleGrid.ColumnHeadersHeight = 29;
            this.angleGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.notchColumn,
            this.angleColumn,
            this.captureColumn});
            this.angleGrid.Location = new System.Drawing.Point(270, 109);
            this.angleGrid.Name = "angleGrid";
            this.angleGrid.RowHeadersWidth = 50;
            this.angleGrid.Size = new System.Drawing.Size(565, 220);
            this.angleGrid.TabIndex = 14;
            this.angleGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.angleGrid_CellContentClick);
            this.angleGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.angleGrid_CellEndEdit);
            this.angleGrid.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.angleGrid_CellValidating);
            // 
            // notchColumn
            // 
            this.notchColumn.HeaderText = "ノッチ";
            this.notchColumn.MinimumWidth = 6;
            this.notchColumn.Name = "notchColumn";
            this.notchColumn.ReadOnly = true;
            // 
            // angleColumn
            // 
            this.angleColumn.HeaderText = "開始角度 (°)";
            this.angleColumn.MinimumWidth = 6;
            this.angleColumn.Name = "angleColumn";
            // 
            // captureColumn
            // 
            this.captureColumn.HeaderText = "現在位置";
            this.captureColumn.MinimumWidth = 6;
            this.captureColumn.Name = "captureColumn";
            // 
            // statusLabel
            // 
            this.statusLabel.Location = new System.Drawing.Point(270, 336);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(560, 38);
            this.statusLabel.TabIndex = 15;
            // 
            // askCheckBox
            // 
            this.askCheckBox.Location = new System.Drawing.Point(14, 440);
            this.askCheckBox.Name = "askCheckBox";
            this.askCheckBox.Size = new System.Drawing.Size(310, 24);
            this.askCheckBox.TabIndex = 4;
            this.askCheckBox.Text = "車両開始時に操作方法を選択する";
            // 
            // rememberCheckBox
            // 
            this.rememberCheckBox.Location = new System.Drawing.Point(14, 440);
            this.rememberCheckBox.Name = "rememberCheckBox";
            this.rememberCheckBox.Size = new System.Drawing.Size(310, 24);
            this.rememberCheckBox.TabIndex = 5;
            this.rememberCheckBox.Text = "今回の選択をデフォルトにする";
            // 
            // calibrationGroupBox
            // 
            this.calibrationGroupBox.Controls.Add(this.releaseLabel);
            this.calibrationGroupBox.Controls.Add(this.releaseNumeric);
            this.calibrationGroupBox.Controls.Add(this.captureReleaseButton);
            this.calibrationGroupBox.Controls.Add(this.fullLabel);
            this.calibrationGroupBox.Controls.Add(this.fullNumeric);
            this.calibrationGroupBox.Controls.Add(this.captureFullButton);
            this.calibrationGroupBox.Controls.Add(this.holdLabel);
            this.calibrationGroupBox.Controls.Add(this.holdNumeric);
            this.calibrationGroupBox.Controls.Add(this.captureHoldButton);
            this.calibrationGroupBox.Controls.Add(this.deadZoneLabel);
            this.calibrationGroupBox.Controls.Add(this.deadZoneNumeric);
            this.calibrationGroupBox.Controls.Add(this.holdRangeLabel);
            this.calibrationGroupBox.Controls.Add(this.holdInputLabel);
            this.calibrationGroupBox.Controls.Add(this.captureHoldLowerButton);
            this.calibrationGroupBox.Controls.Add(this.captureHoldUpperButton);
            this.calibrationGroupBox.Controls.Add(this.applyLabel);
            this.calibrationGroupBox.Controls.Add(this.applyNumeric);
            this.calibrationGroupBox.Controls.Add(this.releaseRateLabel);
            this.calibrationGroupBox.Controls.Add(this.releaseRateNumeric);
            this.calibrationGroupBox.Controls.Add(this.calibrationHelpLabel);
            this.calibrationGroupBox.Location = new System.Drawing.Point(12, 475);
            this.calibrationGroupBox.Name = "calibrationGroupBox";
            this.calibrationGroupBox.Size = new System.Drawing.Size(856, 160);
            this.calibrationGroupBox.TabIndex = 6;
            this.calibrationGroupBox.TabStop = false;
            this.calibrationGroupBox.Text = "入力の校正・変化速度";
            // 
            // releaseLabel
            // 
            this.releaseLabel.Location = new System.Drawing.Point(12, 28);
            this.releaseLabel.Name = "releaseLabel";
            this.releaseLabel.Size = new System.Drawing.Size(100, 20);
            this.releaseLabel.TabIndex = 0;
            this.releaseLabel.Text = "切位置 (°):";
            // 
            // releaseNumeric
            // 
            this.releaseNumeric.DecimalPlaces = 2;
            this.releaseNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.releaseNumeric.Location = new System.Drawing.Point(115, 25);
            this.releaseNumeric.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.releaseNumeric.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.releaseNumeric.Name = "releaseNumeric";
            this.releaseNumeric.Size = new System.Drawing.Size(80, 22);
            this.releaseNumeric.TabIndex = 1;
            this.releaseNumeric.ValueChanged += new System.EventHandler(this.calibrationNumeric_ValueChanged);
            // 
            // captureReleaseButton
            // 
            this.captureReleaseButton.Location = new System.Drawing.Point(205, 24);
            this.captureReleaseButton.Name = "captureReleaseButton";
            this.captureReleaseButton.Size = new System.Drawing.Size(110, 25);
            this.captureReleaseButton.TabIndex = 2;
            this.captureReleaseButton.Text = "現在値を取得";
            this.captureReleaseButton.UseVisualStyleBackColor = true;
            this.captureReleaseButton.Click += new System.EventHandler(this.captureCalibration_Click);
            // 
            // fullLabel
            // 
            this.fullLabel.Location = new System.Drawing.Point(12, 61);
            this.fullLabel.Name = "fullLabel";
            this.fullLabel.Size = new System.Drawing.Size(100, 20);
            this.fullLabel.TabIndex = 3;
            this.fullLabel.Text = "常用最大 (°):";
            // 
            // fullNumeric
            // 
            this.fullNumeric.DecimalPlaces = 2;
            this.fullNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.fullNumeric.Location = new System.Drawing.Point(115, 58);
            this.fullNumeric.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.fullNumeric.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.fullNumeric.Name = "fullNumeric";
            this.fullNumeric.Size = new System.Drawing.Size(80, 22);
            this.fullNumeric.TabIndex = 4;
            this.fullNumeric.ValueChanged += new System.EventHandler(this.calibrationNumeric_ValueChanged);
            // 
            // captureFullButton
            // 
            this.captureFullButton.Location = new System.Drawing.Point(205, 57);
            this.captureFullButton.Name = "captureFullButton";
            this.captureFullButton.Size = new System.Drawing.Size(110, 25);
            this.captureFullButton.TabIndex = 5;
            this.captureFullButton.Text = "現在値を取得";
            this.captureFullButton.UseVisualStyleBackColor = true;
            this.captureFullButton.Click += new System.EventHandler(this.captureCalibration_Click);
            // 
            // holdLabel
            // 
            this.holdLabel.Location = new System.Drawing.Point(12, 94);
            this.holdLabel.Name = "holdLabel";
            this.holdLabel.Size = new System.Drawing.Size(100, 20);
            this.holdLabel.TabIndex = 6;
            this.holdLabel.Text = "保持位置 (°):";
            // 
            // holdNumeric
            // 
            this.holdNumeric.DecimalPlaces = 2;
            this.holdNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.holdNumeric.Location = new System.Drawing.Point(115, 91);
            this.holdNumeric.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.holdNumeric.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.holdNumeric.Name = "holdNumeric";
            this.holdNumeric.Size = new System.Drawing.Size(80, 22);
            this.holdNumeric.TabIndex = 7;
            this.holdNumeric.ValueChanged += new System.EventHandler(this.holdRange_ValueChanged);
            // 
            // captureHoldButton
            // 
            this.captureHoldButton.Location = new System.Drawing.Point(205, 90);
            this.captureHoldButton.Name = "captureHoldButton";
            this.captureHoldButton.Size = new System.Drawing.Size(110, 25);
            this.captureHoldButton.TabIndex = 8;
            this.captureHoldButton.Text = "現在値を取得";
            this.captureHoldButton.UseVisualStyleBackColor = true;
            this.captureHoldButton.Click += new System.EventHandler(this.captureCalibration_Click);
            // 
            // deadZoneLabel
            // 
            this.deadZoneLabel.Location = new System.Drawing.Point(360, 28);
            this.deadZoneLabel.Name = "deadZoneLabel";
            this.deadZoneLabel.Size = new System.Drawing.Size(110, 20);
            this.deadZoneLabel.TabIndex = 9;
            this.deadZoneLabel.Text = "保持不感帯 (°):";
            // 
            // deadZoneNumeric
            // 
            this.deadZoneNumeric.DecimalPlaces = 2;
            this.deadZoneNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.deadZoneNumeric.Location = new System.Drawing.Point(480, 25);
            this.deadZoneNumeric.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.deadZoneNumeric.Name = "deadZoneNumeric";
            this.deadZoneNumeric.Size = new System.Drawing.Size(80, 22);
            this.deadZoneNumeric.TabIndex = 10;
            this.deadZoneNumeric.ValueChanged += new System.EventHandler(this.holdRange_ValueChanged);
            // 
            // holdRangeLabel
            // 
            this.holdRangeLabel.Location = new System.Drawing.Point(580, 28);
            this.holdRangeLabel.Name = "holdRangeLabel";
            this.holdRangeLabel.Size = new System.Drawing.Size(260, 20);
            this.holdRangeLabel.TabIndex = 11;
            this.holdRangeLabel.Text = "保ちの範囲:";
            // 
            // holdInputLabel
            // 
            this.holdInputLabel.Location = new System.Drawing.Point(580, 61);
            this.holdInputLabel.Name = "holdInputLabel";
            this.holdInputLabel.Size = new System.Drawing.Size(260, 44);
            this.holdInputLabel.TabIndex = 12;
            this.holdInputLabel.Text = "現在入力: 取得できません";
            // 
            // captureHoldLowerButton
            // 
            this.captureHoldLowerButton.Location = new System.Drawing.Point(580, 108);
            this.captureHoldLowerButton.Name = "captureHoldLowerButton";
            this.captureHoldLowerButton.Size = new System.Drawing.Size(125, 25);
            this.captureHoldLowerButton.TabIndex = 13;
            this.captureHoldLowerButton.Text = "保ち下限を取得";
            this.captureHoldLowerButton.UseVisualStyleBackColor = true;
            this.captureHoldLowerButton.Click += new System.EventHandler(this.captureHoldBoundary_Click);
            // 
            // captureHoldUpperButton
            // 
            this.captureHoldUpperButton.Location = new System.Drawing.Point(715, 108);
            this.captureHoldUpperButton.Name = "captureHoldUpperButton";
            this.captureHoldUpperButton.Size = new System.Drawing.Size(125, 25);
            this.captureHoldUpperButton.TabIndex = 14;
            this.captureHoldUpperButton.Text = "保ち上限を取得";
            this.captureHoldUpperButton.UseVisualStyleBackColor = true;
            this.captureHoldUpperButton.Click += new System.EventHandler(this.captureHoldBoundary_Click);
            // 
            // applyLabel
            // 
            this.applyLabel.Location = new System.Drawing.Point(360, 61);
            this.applyLabel.Name = "applyLabel";
            this.applyLabel.Size = new System.Drawing.Size(110, 20);
            this.applyLabel.TabIndex = 15;
            this.applyLabel.Text = "加圧速度 / 秒:";
            // 
            // applyNumeric
            // 
            this.applyNumeric.DecimalPlaces = 2;
            this.applyNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.applyNumeric.Location = new System.Drawing.Point(480, 58);
            this.applyNumeric.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.applyNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.applyNumeric.Name = "applyNumeric";
            this.applyNumeric.Size = new System.Drawing.Size(80, 22);
            this.applyNumeric.TabIndex = 16;
            this.applyNumeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // releaseRateLabel
            // 
            this.releaseRateLabel.Location = new System.Drawing.Point(360, 94);
            this.releaseRateLabel.Name = "releaseRateLabel";
            this.releaseRateLabel.Size = new System.Drawing.Size(110, 20);
            this.releaseRateLabel.TabIndex = 17;
            this.releaseRateLabel.Text = "減圧速度 / 秒:";
            // 
            // releaseRateNumeric
            // 
            this.releaseRateNumeric.DecimalPlaces = 2;
            this.releaseRateNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.releaseRateNumeric.Location = new System.Drawing.Point(480, 91);
            this.releaseRateNumeric.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.releaseRateNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.releaseRateNumeric.Name = "releaseRateNumeric";
            this.releaseRateNumeric.Size = new System.Drawing.Size(80, 22);
            this.releaseRateNumeric.TabIndex = 18;
            this.releaseRateNumeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // calibrationHelpLabel
            // 
            this.calibrationHelpLabel.Location = new System.Drawing.Point(12, 129);
            this.calibrationHelpLabel.Name = "calibrationHelpLabel";
            this.calibrationHelpLabel.Size = new System.Drawing.Size(780, 20);
            this.calibrationHelpLabel.TabIndex = 19;
            this.calibrationHelpLabel.Text = "入力値はハンドル角度です。現在値は非常位置以外で取得してください。";
            // 
            // okButton
            // 
            this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.okButton.Location = new System.Drawing.Point(680, 650);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(88, 27);
            this.okButton.TabIndex = 7;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(778, 650);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(90, 27);
            this.cancelButton.TabIndex = 8;
            this.cancelButton.Text = "キャンセル";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // inputTimer
            // 
            this.inputTimer.Interval = 200;
            this.inputTimer.Tick += new System.EventHandler(this.inputTimer_Tick);
            // 
            // BrakeHandleForm
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(880, 690);
            this.Controls.Add(this.modeLabel);
            this.Controls.Add(this.modeComboBox);
            this.Controls.Add(this.modeHelpLabel);
            this.Controls.Add(this.profileGroupBox);
            this.Controls.Add(this.askCheckBox);
            this.Controls.Add(this.rememberCheckBox);
            this.Controls.Add(this.calibrationGroupBox);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.cancelButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BrakeHandleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ブレーキハンドル設定";
            this.profileGroupBox.ResumeLayout(false);
            this.profileGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxAngleNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.notchCountNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.angleGrid)).EndInit();
            this.calibrationGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.releaseNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fullNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.holdNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deadZoneNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.applyNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.releaseRateNumeric)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Timer inputTimer;
        private System.Windows.Forms.DataGridViewTextBoxColumn notchColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn angleColumn;
        private System.Windows.Forms.DataGridViewButtonColumn captureColumn;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.ComboBox modeComboBox;
        private System.Windows.Forms.Label modeHelpLabel;
        private System.Windows.Forms.GroupBox profileGroupBox;
        private System.Windows.Forms.Label profilesLabel;
        private System.Windows.Forms.ListBox profilesListBox;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button copyButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Label profileNameLabel;
        private System.Windows.Forms.TextBox profileNameTextBox;
        private System.Windows.Forms.Label maxAngleLabel;
        private System.Windows.Forms.NumericUpDown maxAngleNumeric;
        private System.Windows.Forms.Label degreesLabel;
        private System.Windows.Forms.Label notchCountLabel;
        private System.Windows.Forms.NumericUpDown notchCountNumeric;
        private System.Windows.Forms.CheckBox uniformCheckBox;
        private System.Windows.Forms.Label currentAngleLabel;
        private System.Windows.Forms.DataGridView angleGrid;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.CheckBox askCheckBox;
        private System.Windows.Forms.CheckBox rememberCheckBox;
        private System.Windows.Forms.GroupBox calibrationGroupBox;
        private System.Windows.Forms.Label releaseLabel;
        private System.Windows.Forms.NumericUpDown releaseNumeric;
        private System.Windows.Forms.Button captureReleaseButton;
        private System.Windows.Forms.Label fullLabel;
        private System.Windows.Forms.NumericUpDown fullNumeric;
        private System.Windows.Forms.Button captureFullButton;
        private System.Windows.Forms.Label holdLabel;
        private System.Windows.Forms.NumericUpDown holdNumeric;
        private System.Windows.Forms.Button captureHoldButton;
        private System.Windows.Forms.Label deadZoneLabel;
        private System.Windows.Forms.NumericUpDown deadZoneNumeric;
        private System.Windows.Forms.Label holdRangeLabel;
        private System.Windows.Forms.Label holdInputLabel;
        private System.Windows.Forms.Button captureHoldLowerButton;
        private System.Windows.Forms.Button captureHoldUpperButton;
        private System.Windows.Forms.Label applyLabel;
        private System.Windows.Forms.NumericUpDown applyNumeric;
        private System.Windows.Forms.Label releaseRateLabel;
        private System.Windows.Forms.NumericUpDown releaseRateNumeric;
        private System.Windows.Forms.Label calibrationHelpLabel;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
