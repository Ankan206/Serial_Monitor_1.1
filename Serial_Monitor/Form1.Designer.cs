namespace Serial_Monitor
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblCPU = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblRAM = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblDisk = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnStopActivity = new System.Windows.Forms.Button();
            this.btnStartActivity = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.timerActivity = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.lblUsageTime = new System.Windows.Forms.Label();
            this.lblActivityTime = new System.Windows.Forms.Label();
            this.lblTotalRAM = new System.Windows.Forms.Label();
            this.lblUsedRAM = new System.Windows.Forms.Label();
            this.lblAvailableRAM = new System.Windows.Forms.Label();
            this.lblTotalDisk = new System.Windows.Forms.Label();
            this.lblUsedDisk = new System.Windows.Forms.Label();
            this.lblFreeDisk = new System.Windows.Forms.Label();
            this.progressDisk = new Serial_Monitor.ColoredProgressBar();
            this.progressRAM = new Serial_Monitor.ColoredProgressBar();
            this.progressCPU = new Serial_Monitor.ColoredProgressBar();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.progressCPU);
            this.groupBox1.Controls.Add(this.lblCPU);
            this.groupBox1.Location = new System.Drawing.Point(23, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(556, 72);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CPU Usage";
            // 
            // lblCPU
            // 
            this.lblCPU.AutoSize = true;
            this.lblCPU.Location = new System.Drawing.Point(413, 22);
            this.lblCPU.Name = "lblCPU";
            this.lblCPU.Size = new System.Drawing.Size(26, 16);
            this.lblCPU.TabIndex = 1;
            this.lblCPU.Text = "0%";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblAvailableRAM);
            this.groupBox2.Controls.Add(this.lblUsedRAM);
            this.groupBox2.Controls.Add(this.lblTotalRAM);
            this.groupBox2.Controls.Add(this.progressRAM);
            this.groupBox2.Controls.Add(this.lblRAM);
            this.groupBox2.Location = new System.Drawing.Point(23, 92);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(556, 93);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Memory Usage";
            // 
            // lblRAM
            // 
            this.lblRAM.AutoSize = true;
            this.lblRAM.Location = new System.Drawing.Point(413, 19);
            this.lblRAM.Name = "lblRAM";
            this.lblRAM.Size = new System.Drawing.Size(26, 16);
            this.lblRAM.TabIndex = 2;
            this.lblRAM.Text = "0%";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblFreeDisk);
            this.groupBox3.Controls.Add(this.lblUsedDisk);
            this.groupBox3.Controls.Add(this.lblTotalDisk);
            this.groupBox3.Controls.Add(this.progressDisk);
            this.groupBox3.Controls.Add(this.lblDisk);
            this.groupBox3.Location = new System.Drawing.Point(23, 191);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(556, 93);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Disk Usage (C)";
            // 
            // lblDisk
            // 
            this.lblDisk.AutoSize = true;
            this.lblDisk.Location = new System.Drawing.Point(412, 18);
            this.lblDisk.Name = "lblDisk";
            this.lblDisk.Size = new System.Drawing.Size(26, 16);
            this.lblDisk.TabIndex = 3;
            this.lblDisk.Text = "0%";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // numInterval
            // 
            this.numInterval.Location = new System.Drawing.Point(153, 311);
            this.numInterval.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(120, 22);
            this.numInterval.TabIndex = 3;
            this.numInterval.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(297, 305);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(89, 33);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(415, 305);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(89, 33);
            this.btnStop.TabIndex = 5;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lblActivityTime);
            this.groupBox4.Controls.Add(this.btnStopActivity);
            this.groupBox4.Controls.Add(this.btnStartActivity);
            this.groupBox4.Controls.Add(this.txtLog);
            this.groupBox4.Location = new System.Drawing.Point(23, 387);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(556, 227);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Activity Log";
            // 
            // btnStopActivity
            // 
            this.btnStopActivity.Location = new System.Drawing.Point(248, 18);
            this.btnStopActivity.Name = "btnStopActivity";
            this.btnStopActivity.Size = new System.Drawing.Size(89, 33);
            this.btnStopActivity.TabIndex = 6;
            this.btnStopActivity.Text = "Stop";
            this.btnStopActivity.UseVisualStyleBackColor = true;
            this.btnStopActivity.Click += new System.EventHandler(this.btnStopActivity_Click);
            // 
            // btnStartActivity
            // 
            this.btnStartActivity.Location = new System.Drawing.Point(113, 18);
            this.btnStartActivity.Name = "btnStartActivity";
            this.btnStartActivity.Size = new System.Drawing.Size(89, 33);
            this.btnStartActivity.TabIndex = 5;
            this.btnStartActivity.Text = "Start";
            this.btnStartActivity.UseVisualStyleBackColor = true;
            this.btnStartActivity.Click += new System.EventHandler(this.btnStartActivity_Click);
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.Location = new System.Drawing.Point(20, 57);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(522, 147);
            this.txtLog.TabIndex = 0;
            // 
            // timerActivity
            // 
            this.timerActivity.Interval = 1000;
            this.timerActivity.Tick += new System.EventHandler(this.timerActivity_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 315);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Time Interval (ms)";
            // 
            // lblUsageTime
            // 
            this.lblUsageTime.AutoSize = true;
            this.lblUsageTime.Location = new System.Drawing.Point(29, 343);
            this.lblUsageTime.Name = "lblUsageTime";
            this.lblUsageTime.Size = new System.Drawing.Size(136, 16);
            this.lblUsageTime.TabIndex = 8;
            this.lblUsageTime.Text = "Usage Time: 00:00:00";
            // 
            // lblActivityTime
            // 
            this.lblActivityTime.AutoSize = true;
            this.lblActivityTime.Location = new System.Drawing.Point(374, 26);
            this.lblActivityTime.Name = "lblActivityTime";
            this.lblActivityTime.Size = new System.Drawing.Size(137, 16);
            this.lblActivityTime.TabIndex = 9;
            this.lblActivityTime.Text = "Activity Time: 00:00:00";
            // 
            // lblTotalRAM
            // 
            this.lblTotalRAM.AutoSize = true;
            this.lblTotalRAM.Location = new System.Drawing.Point(30, 64);
            this.lblTotalRAM.Name = "lblTotalRAM";
            this.lblTotalRAM.Size = new System.Drawing.Size(74, 16);
            this.lblTotalRAM.TabIndex = 9;
            this.lblTotalRAM.Text = "Total RAM:";
            // 
            // lblUsedRAM
            // 
            this.lblUsedRAM.AutoSize = true;
            this.lblUsedRAM.Location = new System.Drawing.Point(207, 64);
            this.lblUsedRAM.Name = "lblUsedRAM";
            this.lblUsedRAM.Size = new System.Drawing.Size(43, 16);
            this.lblUsedRAM.TabIndex = 10;
            this.lblUsedRAM.Text = "Used:";
            // 
            // lblAvailableRAM
            // 
            this.lblAvailableRAM.AutoSize = true;
            this.lblAvailableRAM.Location = new System.Drawing.Point(374, 64);
            this.lblAvailableRAM.Name = "lblAvailableRAM";
            this.lblAvailableRAM.Size = new System.Drawing.Size(67, 16);
            this.lblAvailableRAM.TabIndex = 11;
            this.lblAvailableRAM.Text = "Available:";
            // 
            // lblTotalDisk
            // 
            this.lblTotalDisk.AutoSize = true;
            this.lblTotalDisk.Location = new System.Drawing.Point(30, 61);
            this.lblTotalDisk.Name = "lblTotalDisk";
            this.lblTotalDisk.Size = new System.Drawing.Size(94, 16);
            this.lblTotalDisk.TabIndex = 10;
            this.lblTotalDisk.Text = "Disk (C:) Total:";
            // 
            // lblUsedDisk
            // 
            this.lblUsedDisk.AutoSize = true;
            this.lblUsedDisk.Location = new System.Drawing.Point(207, 61);
            this.lblUsedDisk.Name = "lblUsedDisk";
            this.lblUsedDisk.Size = new System.Drawing.Size(43, 16);
            this.lblUsedDisk.TabIndex = 11;
            this.lblUsedDisk.Text = "Used:";
            // 
            // lblFreeDisk
            // 
            this.lblFreeDisk.AutoSize = true;
            this.lblFreeDisk.Location = new System.Drawing.Point(374, 61);
            this.lblFreeDisk.Name = "lblFreeDisk";
            this.lblFreeDisk.Size = new System.Drawing.Size(67, 16);
            this.lblFreeDisk.TabIndex = 12;
            this.lblFreeDisk.Text = "Available:";
            // 
            // progressDisk
            // 
            this.progressDisk.Location = new System.Drawing.Point(124, 20);
            this.progressDisk.Name = "progressDisk";
            this.progressDisk.Size = new System.Drawing.Size(281, 32);
            this.progressDisk.TabIndex = 4;
            // 
            // progressRAM
            // 
            this.progressRAM.Location = new System.Drawing.Point(124, 20);
            this.progressRAM.Name = "progressRAM";
            this.progressRAM.Size = new System.Drawing.Size(281, 32);
            this.progressRAM.TabIndex = 3;
            // 
            // progressCPU
            // 
            this.progressCPU.Location = new System.Drawing.Point(125, 22);
            this.progressCPU.Name = "progressCPU";
            this.progressCPU.Size = new System.Drawing.Size(281, 32);
            this.progressCPU.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(591, 646);
            this.Controls.Add(this.lblUsageTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.numInterval);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Serial Monitor 1.1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblCPU;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblRAM;
        
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblDisk;
        
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        
        private System.Windows.Forms.ColorDialog colorDialog1;
        private ColoredProgressBar progressCPU;
        private ColoredProgressBar progressRAM;
        private ColoredProgressBar progressDisk;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnStopActivity;
        private System.Windows.Forms.Button btnStartActivity;
        private System.Windows.Forms.Timer timerActivity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblActivityTime;
        private System.Windows.Forms.Label lblUsageTime;
        private System.Windows.Forms.Label lblAvailableRAM;
        private System.Windows.Forms.Label lblUsedRAM;
        private System.Windows.Forms.Label lblTotalRAM;
        private System.Windows.Forms.Label lblTotalDisk;
        private System.Windows.Forms.Label lblFreeDisk;
        private System.Windows.Forms.Label lblUsedDisk;
    }
}

