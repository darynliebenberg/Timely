namespace Timely
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.MainPanel = new System.Windows.Forms.Panel();
            this.ControlsGroupBox = new System.Windows.Forms.GroupBox();
            this.PauseButton = new System.Windows.Forms.Button();
            this.StopButton = new System.Windows.Forms.Button();
            this.RecordButton = new System.Windows.Forms.Button();
            this.PreviewGroupBox = new System.Windows.Forms.GroupBox();
            this.PreviewPictureBox = new Timely.SmoothPictureBox();
            this.SettingsGroupBox = new System.Windows.Forms.GroupBox();
            this.CaptureRateCategory = new System.Windows.Forms.ComboBox();
            this.CaptureRateValue = new System.Windows.Forms.NumericUpDown();
            this.CaptureRateLabel = new System.Windows.Forms.Label();
            this.FrameRateInput = new System.Windows.Forms.NumericUpDown();
            this.FrameRateLabel = new System.Windows.Forms.Label();
            this.CaptureDeviceLabel = new System.Windows.Forms.Label();
            this.CaptureDeviceSelector = new System.Windows.Forms.ComboBox();
            this.PauseButtonFlashTimer = new System.Windows.Forms.Timer(this.components);
            this.InactivityTimer = new System.Windows.Forms.Timer(this.components);
            this.MainPanel.SuspendLayout();
            this.ControlsGroupBox.SuspendLayout();
            this.PreviewGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PreviewPictureBox)).BeginInit();
            this.SettingsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CaptureRateValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FrameRateInput)).BeginInit();
            this.SuspendLayout();
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.MainPanel.Controls.Add(this.ControlsGroupBox);
            this.MainPanel.Controls.Add(this.PreviewGroupBox);
            this.MainPanel.Controls.Add(this.SettingsGroupBox);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(668, 316);
            this.MainPanel.TabIndex = 3;
            // 
            // ControlsGroupBox
            // 
            this.ControlsGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ControlsGroupBox.Controls.Add(this.PauseButton);
            this.ControlsGroupBox.Controls.Add(this.StopButton);
            this.ControlsGroupBox.Controls.Add(this.RecordButton);
            this.ControlsGroupBox.ForeColor = System.Drawing.SystemColors.Window;
            this.ControlsGroupBox.Location = new System.Drawing.Point(268, 201);
            this.ControlsGroupBox.Name = "ControlsGroupBox";
            this.ControlsGroupBox.Size = new System.Drawing.Size(388, 107);
            this.ControlsGroupBox.TabIndex = 6;
            this.ControlsGroupBox.TabStop = false;
            this.ControlsGroupBox.Text = "Controls";
            // 
            // PauseButton
            // 
            this.PauseButton.BackgroundImage = global::Timely.Properties.Resources.PauseButton;
            this.PauseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PauseButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PauseButton.Enabled = false;
            this.PauseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PauseButton.Location = new System.Drawing.Point(150, 22);
            this.PauseButton.Name = "PauseButton";
            this.PauseButton.Size = new System.Drawing.Size(65, 65);
            this.PauseButton.TabIndex = 4;
            this.PauseButton.UseVisualStyleBackColor = true;
            this.PauseButton.Click += new System.EventHandler(this.PauseButton_Click);
            // 
            // StopButton
            // 
            this.StopButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("StopButton.BackgroundImage")));
            this.StopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.StopButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StopButton.Enabled = false;
            this.StopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StopButton.ForeColor = System.Drawing.Color.White;
            this.StopButton.Location = new System.Drawing.Point(249, 22);
            this.StopButton.Name = "StopButton";
            this.StopButton.Size = new System.Drawing.Size(65, 65);
            this.StopButton.TabIndex = 3;
            this.StopButton.UseVisualStyleBackColor = true;
            this.StopButton.Click += new System.EventHandler(this.StopButton_Click);
            // 
            // RecordButton
            // 
            this.RecordButton.BackgroundImage = global::Timely.Properties.Resources.RecordingButton;
            this.RecordButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.RecordButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RecordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RecordButton.Location = new System.Drawing.Point(51, 22);
            this.RecordButton.Name = "RecordButton";
            this.RecordButton.Size = new System.Drawing.Size(65, 65);
            this.RecordButton.TabIndex = 2;
            this.RecordButton.UseVisualStyleBackColor = true;
            this.RecordButton.Click += new System.EventHandler(this.RecordButton_Click);
            // 
            // PreviewGroupBox
            // 
            this.PreviewGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PreviewGroupBox.Controls.Add(this.PreviewPictureBox);
            this.PreviewGroupBox.ForeColor = System.Drawing.SystemColors.Window;
            this.PreviewGroupBox.Location = new System.Drawing.Point(12, 3);
            this.PreviewGroupBox.Name = "PreviewGroupBox";
            this.PreviewGroupBox.Size = new System.Drawing.Size(644, 192);
            this.PreviewGroupBox.TabIndex = 5;
            this.PreviewGroupBox.TabStop = false;
            this.PreviewGroupBox.Text = "Preview";
            // 
            // PreviewPictureBox
            // 
            this.PreviewPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.PreviewPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PreviewPictureBox.Location = new System.Drawing.Point(3, 16);
            this.PreviewPictureBox.Name = "PreviewPictureBox";
            this.PreviewPictureBox.Size = new System.Drawing.Size(638, 173);
            this.PreviewPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PreviewPictureBox.TabIndex = 7;
            this.PreviewPictureBox.TabStop = false;
            // 
            // SettingsGroupBox
            // 
            this.SettingsGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.SettingsGroupBox.Controls.Add(this.CaptureRateCategory);
            this.SettingsGroupBox.Controls.Add(this.CaptureRateValue);
            this.SettingsGroupBox.Controls.Add(this.CaptureRateLabel);
            this.SettingsGroupBox.Controls.Add(this.FrameRateInput);
            this.SettingsGroupBox.Controls.Add(this.FrameRateLabel);
            this.SettingsGroupBox.Controls.Add(this.CaptureDeviceLabel);
            this.SettingsGroupBox.Controls.Add(this.CaptureDeviceSelector);
            this.SettingsGroupBox.ForeColor = System.Drawing.SystemColors.Window;
            this.SettingsGroupBox.Location = new System.Drawing.Point(12, 201);
            this.SettingsGroupBox.Name = "SettingsGroupBox";
            this.SettingsGroupBox.Size = new System.Drawing.Size(250, 107);
            this.SettingsGroupBox.TabIndex = 3;
            this.SettingsGroupBox.TabStop = false;
            this.SettingsGroupBox.Text = "Settings";
            // 
            // CaptureRateCategory
            // 
            this.CaptureRateCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CaptureRateCategory.FormattingEnabled = true;
            this.CaptureRateCategory.Items.AddRange(new object[] {
            "Second(s)",
            "Minute(s)",
            "Hour(s)"});
            this.CaptureRateCategory.Location = new System.Drawing.Point(167, 71);
            this.CaptureRateCategory.MaxDropDownItems = 3;
            this.CaptureRateCategory.Name = "CaptureRateCategory";
            this.CaptureRateCategory.Size = new System.Drawing.Size(76, 21);
            this.CaptureRateCategory.TabIndex = 6;
            // 
            // CaptureRateValue
            // 
            this.CaptureRateValue.Location = new System.Drawing.Point(120, 72);
            this.CaptureRateValue.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.CaptureRateValue.Name = "CaptureRateValue";
            this.CaptureRateValue.Size = new System.Drawing.Size(41, 20);
            this.CaptureRateValue.TabIndex = 5;
            this.CaptureRateValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // CaptureRateLabel
            // 
            this.CaptureRateLabel.AutoSize = true;
            this.CaptureRateLabel.Location = new System.Drawing.Point(9, 74);
            this.CaptureRateLabel.Name = "CaptureRateLabel";
            this.CaptureRateLabel.Size = new System.Drawing.Size(109, 13);
            this.CaptureRateLabel.TabIndex = 4;
            this.CaptureRateLabel.Text = "Capture Frame Every:";
            // 
            // FrameRateInput
            // 
            this.FrameRateInput.Location = new System.Drawing.Point(120, 46);
            this.FrameRateInput.Name = "FrameRateInput";
            this.FrameRateInput.Size = new System.Drawing.Size(123, 20);
            this.FrameRateInput.TabIndex = 3;
            this.FrameRateInput.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // FrameRateLabel
            // 
            this.FrameRateLabel.AutoSize = true;
            this.FrameRateLabel.Location = new System.Drawing.Point(9, 48);
            this.FrameRateLabel.Name = "FrameRateLabel";
            this.FrameRateLabel.Size = new System.Drawing.Size(65, 13);
            this.FrameRateLabel.TabIndex = 2;
            this.FrameRateLabel.Text = "Frame Rate:";
            // 
            // CaptureDeviceLabel
            // 
            this.CaptureDeviceLabel.AutoSize = true;
            this.CaptureDeviceLabel.Location = new System.Drawing.Point(6, 22);
            this.CaptureDeviceLabel.Name = "CaptureDeviceLabel";
            this.CaptureDeviceLabel.Size = new System.Drawing.Size(84, 13);
            this.CaptureDeviceLabel.TabIndex = 1;
            this.CaptureDeviceLabel.Text = "Capture Device:";
            // 
            // CaptureDeviceSelector
            // 
            this.CaptureDeviceSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CaptureDeviceSelector.FormattingEnabled = true;
            this.CaptureDeviceSelector.Location = new System.Drawing.Point(120, 19);
            this.CaptureDeviceSelector.Name = "CaptureDeviceSelector";
            this.CaptureDeviceSelector.Size = new System.Drawing.Size(124, 21);
            this.CaptureDeviceSelector.TabIndex = 0;
            this.CaptureDeviceSelector.SelectedIndexChanged += new System.EventHandler(this.CaptureDeviceSelector_SelectedIndexChanged);
            // 
            // PauseButtonFlashTimer
            // 
            this.PauseButtonFlashTimer.Interval = 1000;
            this.PauseButtonFlashTimer.Tick += new System.EventHandler(this.PauseButtonFlashTimer_Tick);
            // 
            // InactivityTimer
            // 
            this.InactivityTimer.Interval = 60000;
            this.InactivityTimer.Tick += new System.EventHandler(this.InactivityTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(668, 316);
            this.Controls.Add(this.MainPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Timely";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.Deactivate += new System.EventHandler(this.MainForm_Deactivate);
            this.MainPanel.ResumeLayout(false);
            this.ControlsGroupBox.ResumeLayout(false);
            this.PreviewGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PreviewPictureBox)).EndInit();
            this.SettingsGroupBox.ResumeLayout(false);
            this.SettingsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CaptureRateValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FrameRateInput)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.GroupBox SettingsGroupBox;
        private System.Windows.Forms.Label CaptureDeviceLabel;
        private System.Windows.Forms.ComboBox CaptureDeviceSelector;
        private System.Windows.Forms.GroupBox PreviewGroupBox;
        private System.Windows.Forms.NumericUpDown FrameRateInput;
        private System.Windows.Forms.Label FrameRateLabel;
        private System.Windows.Forms.GroupBox ControlsGroupBox;
        private System.Windows.Forms.Button PauseButton;
        private System.Windows.Forms.Button StopButton;
        private System.Windows.Forms.Button RecordButton;
        private SmoothPictureBox PreviewPictureBox;
        private System.Windows.Forms.Timer PauseButtonFlashTimer;
        private System.Windows.Forms.ComboBox CaptureRateCategory;
        private System.Windows.Forms.NumericUpDown CaptureRateValue;
        private System.Windows.Forms.Label CaptureRateLabel;
        private System.Windows.Forms.Timer InactivityTimer;
    }
}

