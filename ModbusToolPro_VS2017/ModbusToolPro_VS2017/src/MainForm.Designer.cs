namespace ModbusToolPro
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── 串口配置区 ────────────────────────────────
        private System.Windows.Forms.GroupBox grpSerial;
        private System.Windows.Forms.Label    lblPort;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Button   btnRefresh;
        private System.Windows.Forms.Label    lblBaud;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Label    lblData;
        private System.Windows.Forms.ComboBox cmbData;
        private System.Windows.Forms.Label    lblStop;
        private System.Windows.Forms.ComboBox cmbStop;
        private System.Windows.Forms.Label    lblParity;
        private System.Windows.Forms.ComboBox cmbParity;
        private System.Windows.Forms.Label    lblTimeout;
        private System.Windows.Forms.TextBox  txtTimeout;
        private System.Windows.Forms.Button   btnConnect;
        private System.Windows.Forms.Label    lblStatus;

        // ── 命令区 ────────────────────────────────────
        private System.Windows.Forms.GroupBox grpCmd;
        private System.Windows.Forms.Label    lblSlaveId;
        private System.Windows.Forms.TextBox  txtSlaveId;
        private System.Windows.Forms.Label    lblFc;
        private System.Windows.Forms.ComboBox cmbFc;
        private System.Windows.Forms.Label    lblAddr;
        private System.Windows.Forms.TextBox  txtAddr;
        private System.Windows.Forms.Label    lblQty;
        private System.Windows.Forms.TextBox  txtQty;
        private System.Windows.Forms.Label    lblValue;
        private System.Windows.Forms.TextBox  txtValue;
        private System.Windows.Forms.Button   btnSend;

        // ── 轮询区 ────────────────────────────────────
        private System.Windows.Forms.GroupBox grpPoll;
        private System.Windows.Forms.Label    lblPollInterval;
        private System.Windows.Forms.TextBox  txtPollInterval;
        private System.Windows.Forms.Label    lblPollCount;
        private System.Windows.Forms.TextBox  txtPollCount;
        private System.Windows.Forms.CheckBox chkAutoScroll;
        private System.Windows.Forms.Button   btnPoll;

        // ── 结果区 ────────────────────────────────────
        private System.Windows.Forms.GroupBox          grpResult;
        private System.Windows.Forms.DataGridView      dgvResult;
        private System.Windows.Forms.Label             lblResultInfo;

        // ── 日志区 ────────────────────────────────────
        private System.Windows.Forms.GroupBox    grpLog;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Button      btnClearLog;
        private System.Windows.Forms.Button      btnSaveLog;
        private System.Windows.Forms.CheckBox    chkHex;

        // ── 状态栏 ────────────────────────────────────
        private System.Windows.Forms.StatusStrip          statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslState;
        private System.Windows.Forms.ToolStripStatusLabel tsslTx;
        private System.Windows.Forms.ToolStripStatusLabel tsslRx;
        private System.Windows.Forms.ToolStripStatusLabel tsslErr;
        private System.Windows.Forms.ToolStripStatusLabel tsslPoll;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // 实例化
            this.grpSerial      = new System.Windows.Forms.GroupBox();
            this.lblPort        = new System.Windows.Forms.Label();
            this.cmbPort        = new System.Windows.Forms.ComboBox();
            this.btnRefresh     = new System.Windows.Forms.Button();
            this.lblBaud        = new System.Windows.Forms.Label();
            this.cmbBaud        = new System.Windows.Forms.ComboBox();
            this.lblData        = new System.Windows.Forms.Label();
            this.cmbData        = new System.Windows.Forms.ComboBox();
            this.lblStop        = new System.Windows.Forms.Label();
            this.cmbStop        = new System.Windows.Forms.ComboBox();
            this.lblParity      = new System.Windows.Forms.Label();
            this.cmbParity      = new System.Windows.Forms.ComboBox();
            this.lblTimeout     = new System.Windows.Forms.Label();
            this.txtTimeout     = new System.Windows.Forms.TextBox();
            this.btnConnect     = new System.Windows.Forms.Button();
            this.lblStatus      = new System.Windows.Forms.Label();

            this.grpCmd         = new System.Windows.Forms.GroupBox();
            this.lblSlaveId     = new System.Windows.Forms.Label();
            this.txtSlaveId     = new System.Windows.Forms.TextBox();
            this.lblFc          = new System.Windows.Forms.Label();
            this.cmbFc          = new System.Windows.Forms.ComboBox();
            this.lblAddr        = new System.Windows.Forms.Label();
            this.txtAddr        = new System.Windows.Forms.TextBox();
            this.lblQty         = new System.Windows.Forms.Label();
            this.txtQty         = new System.Windows.Forms.TextBox();
            this.lblValue       = new System.Windows.Forms.Label();
            this.txtValue       = new System.Windows.Forms.TextBox();
            this.btnSend        = new System.Windows.Forms.Button();

            this.grpPoll        = new System.Windows.Forms.GroupBox();
            this.lblPollInterval = new System.Windows.Forms.Label();
            this.txtPollInterval = new System.Windows.Forms.TextBox();
            this.lblPollCount   = new System.Windows.Forms.Label();
            this.txtPollCount   = new System.Windows.Forms.TextBox();
            this.chkAutoScroll  = new System.Windows.Forms.CheckBox();
            this.btnPoll        = new System.Windows.Forms.Button();

            this.grpResult      = new System.Windows.Forms.GroupBox();
            this.dgvResult      = new System.Windows.Forms.DataGridView();
            this.lblResultInfo  = new System.Windows.Forms.Label();

            this.grpLog         = new System.Windows.Forms.GroupBox();
            this.rtbLog         = new System.Windows.Forms.RichTextBox();
            this.btnClearLog    = new System.Windows.Forms.Button();
            this.btnSaveLog     = new System.Windows.Forms.Button();
            this.chkHex         = new System.Windows.Forms.CheckBox();

            this.statusStrip    = new System.Windows.Forms.StatusStrip();
            this.tsslState      = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslTx         = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslRx         = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslErr        = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslPoll       = new System.Windows.Forms.ToolStripStatusLabel();

            // SuspendLayout
            this.grpSerial.SuspendLayout();
            this.grpCmd.SuspendLayout();
            this.grpPoll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvResult).BeginInit();
            this.grpResult.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            // ══════════════════════════════════════════
            // grpSerial  (8, 8) 980×90
            // ══════════════════════════════════════════
            this.grpSerial.Controls.Add(this.lblPort);
            this.grpSerial.Controls.Add(this.cmbPort);
            this.grpSerial.Controls.Add(this.btnRefresh);
            this.grpSerial.Controls.Add(this.lblBaud);
            this.grpSerial.Controls.Add(this.cmbBaud);
            this.grpSerial.Controls.Add(this.lblData);
            this.grpSerial.Controls.Add(this.cmbData);
            this.grpSerial.Controls.Add(this.lblStop);
            this.grpSerial.Controls.Add(this.cmbStop);
            this.grpSerial.Controls.Add(this.lblParity);
            this.grpSerial.Controls.Add(this.cmbParity);
            this.grpSerial.Controls.Add(this.lblTimeout);
            this.grpSerial.Controls.Add(this.txtTimeout);
            this.grpSerial.Controls.Add(this.btnConnect);
            this.grpSerial.Controls.Add(this.lblStatus);
            this.grpSerial.Location = new System.Drawing.Point(8, 8);
            this.grpSerial.Name = "grpSerial";
            this.grpSerial.Size = new System.Drawing.Size(980, 90);
            this.grpSerial.TabIndex = 0;
            this.grpSerial.TabStop = false;
            this.grpSerial.Text = "串口配置";

            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(12, 22);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "串口:";

            this.cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPort.FormattingEnabled = true;
            this.cmbPort.Location = new System.Drawing.Point(12, 54);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(100, 25);
            this.cmbPort.TabIndex = 0;

            this.btnRefresh.Location = new System.Drawing.Point(116, 53);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(28, 26);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "↻";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(154, 22);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Text = "波特率:";

            this.cmbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaud.FormattingEnabled = true;
            this.cmbBaud.Items.AddRange(new object[] { "1200","2400","4800","9600","19200","38400","57600","115200" });
            this.cmbBaud.Location = new System.Drawing.Point(154, 54);
            this.cmbBaud.Name = "cmbBaud";
            this.cmbBaud.Size = new System.Drawing.Size(100, 25);
            this.cmbBaud.TabIndex = 2;
            this.cmbBaud.SelectedIndex = 3;

            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(264, 22);
            this.lblData.Name = "lblData";
            this.lblData.Text = "数据位:";

            this.cmbData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbData.FormattingEnabled = true;
            this.cmbData.Items.AddRange(new object[] { "7", "8" });
            this.cmbData.Location = new System.Drawing.Point(264, 54);
            this.cmbData.Name = "cmbData";
            this.cmbData.Size = new System.Drawing.Size(55, 25);
            this.cmbData.TabIndex = 3;
            this.cmbData.SelectedIndex = 1;

            this.lblStop.AutoSize = true;
            this.lblStop.Location = new System.Drawing.Point(329, 22);
            this.lblStop.Name = "lblStop";
            this.lblStop.Text = "停止位:";

            this.cmbStop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStop.FormattingEnabled = true;
            this.cmbStop.Items.AddRange(new object[] { "None","One","Two","OnePointFive" });
            this.cmbStop.Location = new System.Drawing.Point(329, 54);
            this.cmbStop.Name = "cmbStop";
            this.cmbStop.Size = new System.Drawing.Size(90, 25);
            this.cmbStop.TabIndex = 4;
            this.cmbStop.SelectedIndex = 1;

            this.lblParity.AutoSize = true;
            this.lblParity.Location = new System.Drawing.Point(429, 22);
            this.lblParity.Name = "lblParity";
            this.lblParity.Text = "校验位:";

            this.cmbParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParity.FormattingEnabled = true;
            this.cmbParity.Items.AddRange(new object[] { "None","Odd","Even","Mark","Space" });
            this.cmbParity.Location = new System.Drawing.Point(429, 54);
            this.cmbParity.Name = "cmbParity";
            this.cmbParity.Size = new System.Drawing.Size(80, 25);
            this.cmbParity.TabIndex = 5;
            this.cmbParity.SelectedIndex = 0;

            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new System.Drawing.Point(519, 22);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Text = "超时(ms):";

            this.txtTimeout.Location = new System.Drawing.Point(519, 54);
            this.txtTimeout.Name = "txtTimeout";
            this.txtTimeout.Size = new System.Drawing.Size(65, 23);
            this.txtTimeout.TabIndex = 6;
            this.txtTimeout.Text = "1000";

            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(620, 16);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(120, 62);
            this.btnConnect.TabIndex = 7;
            this.btnConnect.Text = "连接";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.BtnConnect_Click);

            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(752, 36);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(210, 22);
            this.lblStatus.Text = "● 未连接";

            // ══════════════════════════════════════════
            // grpCmd  (8, 104) 980×90
            // ══════════════════════════════════════════
            this.grpCmd.Controls.Add(this.lblSlaveId);
            this.grpCmd.Controls.Add(this.txtSlaveId);
            this.grpCmd.Controls.Add(this.lblFc);
            this.grpCmd.Controls.Add(this.cmbFc);
            this.grpCmd.Controls.Add(this.lblAddr);
            this.grpCmd.Controls.Add(this.txtAddr);
            this.grpCmd.Controls.Add(this.lblQty);
            this.grpCmd.Controls.Add(this.txtQty);
            this.grpCmd.Controls.Add(this.lblValue);
            this.grpCmd.Controls.Add(this.txtValue);
            this.grpCmd.Controls.Add(this.btnSend);
            this.grpCmd.Location = new System.Drawing.Point(8, 104);
            this.grpCmd.Name = "grpCmd";
            this.grpCmd.Size = new System.Drawing.Size(980, 82);
            this.grpCmd.TabIndex = 1;
            this.grpCmd.TabStop = false;
            this.grpCmd.Text = "发送命令";

            this.lblSlaveId.AutoSize = true;
            this.lblSlaveId.Location = new System.Drawing.Point(10, 20);
            this.lblSlaveId.Name = "lblSlaveId";
            this.lblSlaveId.Text = "站地址:";

            this.txtSlaveId.Location = new System.Drawing.Point(10, 48);
            this.txtSlaveId.Name = "txtSlaveId";
            this.txtSlaveId.Size = new System.Drawing.Size(50, 23);
            this.txtSlaveId.TabIndex = 0;
            this.txtSlaveId.Text = "1";

            this.lblFc.AutoSize = true;
            this.lblFc.Location = new System.Drawing.Point(70, 20);
            this.lblFc.Name = "lblFc";
            this.lblFc.Text = "功能码:";

            this.cmbFc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFc.FormattingEnabled = true;
            this.cmbFc.Items.AddRange(new object[] {
                "FC01 - 读线圈",
                "FC02 - 读离散输入",
                "FC03 - 读保持寄存器",
                "FC04 - 读输入寄存器",
                "FC05 - 写单线圈",
                "FC06 - 写单寄存器",
                "FC0F - 写多线圈",
                "FC10 - 写多寄存器"
            });
            this.cmbFc.Location = new System.Drawing.Point(70, 48);
            this.cmbFc.Name = "cmbFc";
            this.cmbFc.Size = new System.Drawing.Size(190, 25);
            this.cmbFc.TabIndex = 1;
            this.cmbFc.SelectedIndex = 2;
            this.cmbFc.SelectedIndexChanged += new System.EventHandler(this.CmbFc_SelectedIndexChanged);

            this.lblAddr.AutoSize = true;
            this.lblAddr.Location = new System.Drawing.Point(270, 20);
            this.lblAddr.Name = "lblAddr";
            this.lblAddr.Text = "起始地址:";

            this.txtAddr.Location = new System.Drawing.Point(270, 48);
            this.txtAddr.Name = "txtAddr";
            this.txtAddr.Size = new System.Drawing.Size(65, 23);
            this.txtAddr.TabIndex = 2;
            this.txtAddr.Text = "0";

            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(345, 20);
            this.lblQty.Name = "lblQty";
            this.lblQty.Text = "数量:";

            this.txtQty.Location = new System.Drawing.Point(345, 48);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(55, 23);
            this.txtQty.TabIndex = 3;
            this.txtQty.Text = "10";

            this.lblValue.AutoSize = true;
            this.lblValue.Location = new System.Drawing.Point(410, 20);
            this.lblValue.Name = "lblValue";
            this.lblValue.Text = "写入值:";

            this.txtValue.Enabled = false;
            this.txtValue.Location = new System.Drawing.Point(410, 48);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(200, 23);
            this.txtValue.TabIndex = 4;
            this.txtValue.Text = "0";

            this.btnSend.BackColor = System.Drawing.Color.FromArgb(0, 150, 0);
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(625, 14);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(90, 56);
            this.btnSend.TabIndex = 5;
            this.btnSend.Text = "发送";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.BtnSend_Click);

            // ══════════════════════════════════════════
            // grpPoll  (8, 192) 980×60
            // ══════════════════════════════════════════
            this.grpPoll.Controls.Add(this.lblPollInterval);
            this.grpPoll.Controls.Add(this.txtPollInterval);
            this.grpPoll.Controls.Add(this.lblPollCount);
            this.grpPoll.Controls.Add(this.txtPollCount);
            this.grpPoll.Controls.Add(this.chkAutoScroll);
            this.grpPoll.Controls.Add(this.btnPoll);
            this.grpPoll.Location = new System.Drawing.Point(8, 192);
            this.grpPoll.Name = "grpPoll";
            this.grpPoll.Size = new System.Drawing.Size(980, 58);
            this.grpPoll.TabIndex = 2;
            this.grpPoll.TabStop = false;
            this.grpPoll.Text = "轮询设置（使用上方命令参数，仅支持读操作）";

            this.lblPollInterval.AutoSize = true;
            this.lblPollInterval.Location = new System.Drawing.Point(10, 22);
            this.lblPollInterval.Name = "lblPollInterval";
            this.lblPollInterval.Text = "间隔(ms):";

            this.txtPollInterval.Location = new System.Drawing.Point(72, 19);
            this.txtPollInterval.Name = "txtPollInterval";
            this.txtPollInterval.Size = new System.Drawing.Size(70, 23);
            this.txtPollInterval.TabIndex = 0;
            this.txtPollInterval.Text = "1000";

            this.lblPollCount.AutoSize = true;
            this.lblPollCount.Location = new System.Drawing.Point(152, 22);
            this.lblPollCount.Name = "lblPollCount";
            this.lblPollCount.Text = "次数(0=无限):";

            this.txtPollCount.Location = new System.Drawing.Point(240, 19);
            this.txtPollCount.Name = "txtPollCount";
            this.txtPollCount.Size = new System.Drawing.Size(60, 23);
            this.txtPollCount.TabIndex = 1;
            this.txtPollCount.Text = "0";

            this.chkAutoScroll.AutoSize = true;
            this.chkAutoScroll.Checked = true;
            this.chkAutoScroll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoScroll.Location = new System.Drawing.Point(315, 21);
            this.chkAutoScroll.Name = "chkAutoScroll";
            this.chkAutoScroll.Size = new System.Drawing.Size(100, 21);
            this.chkAutoScroll.TabIndex = 2;
            this.chkAutoScroll.Text = "结果自动滚动";
            this.chkAutoScroll.UseVisualStyleBackColor = true;

            this.btnPoll.BackColor = System.Drawing.Color.FromArgb(0, 100, 180);
            this.btnPoll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPoll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPoll.ForeColor = System.Drawing.Color.White;
            this.btnPoll.Location = new System.Drawing.Point(430, 10);
            this.btnPoll.Name = "btnPoll";
            this.btnPoll.Size = new System.Drawing.Size(110, 38);
            this.btnPoll.TabIndex = 3;
            this.btnPoll.Text = "开始轮询";
            this.btnPoll.UseVisualStyleBackColor = false;
            this.btnPoll.Click += new System.EventHandler(this.BtnPoll_Click);

            // ══════════════════════════════════════════
            // grpResult  (8, 256) 980×310
            // ══════════════════════════════════════════
            this.grpResult.Controls.Add(this.dgvResult);
            this.grpResult.Controls.Add(this.lblResultInfo);
            this.grpResult.Location = new System.Drawing.Point(8, 256);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(980, 310);
            this.grpResult.TabIndex = 3;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "响应数据";

            this.lblResultInfo.AutoSize = true;
            this.lblResultInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblResultInfo.Location = new System.Drawing.Point(10, 22);
            this.lblResultInfo.Name = "lblResultInfo";
            this.lblResultInfo.Text = "等待发送命令…";

            this.dgvResult.AllowUserToAddRows = false;
            this.dgvResult.AllowUserToDeleteRows = false;
            this.dgvResult.BackgroundColor = System.Drawing.Color.White;
            this.dgvResult.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResult.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.dgvResult.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.dgvResult.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 250, 255);
            this.dgvResult.Location = new System.Drawing.Point(6, 40);
            this.dgvResult.Name = "dgvResult";
            this.dgvResult.ReadOnly = true;
            this.dgvResult.RowHeadersVisible = false;
            this.dgvResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResult.Size = new System.Drawing.Size(966, 262);
            this.dgvResult.TabIndex = 0;

            // ══════════════════════════════════════════
            // grpLog  (8, 572) 980×180
            // ══════════════════════════════════════════
            this.grpLog.Controls.Add(this.rtbLog);
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Controls.Add(this.btnSaveLog);
            this.grpLog.Controls.Add(this.chkHex);
            this.grpLog.Location = new System.Drawing.Point(8, 572);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(980, 178);
            this.grpLog.TabIndex = 4;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "通讯日志";

            this.rtbLog.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbLog.ForeColor = System.Drawing.Color.Lime;
            this.rtbLog.Location = new System.Drawing.Point(8, 22);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbLog.Size = new System.Drawing.Size(880, 148);
            this.rtbLog.TabIndex = 0;
            this.rtbLog.Text = "";
            this.rtbLog.WordWrap = false;

            this.btnClearLog.Location = new System.Drawing.Point(898, 22);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(74, 30);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "清空";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.BtnClearLog_Click);

            this.btnSaveLog.Location = new System.Drawing.Point(898, 60);
            this.btnSaveLog.Name = "btnSaveLog";
            this.btnSaveLog.Size = new System.Drawing.Size(74, 30);
            this.btnSaveLog.TabIndex = 2;
            this.btnSaveLog.Text = "保存日志";
            this.btnSaveLog.UseVisualStyleBackColor = true;
            this.btnSaveLog.Click += new System.EventHandler(this.BtnSaveLog_Click);

            this.chkHex.AutoSize = true;
            this.chkHex.Checked = true;
            this.chkHex.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHex.Location = new System.Drawing.Point(898, 100);
            this.chkHex.Name = "chkHex";
            this.chkHex.Size = new System.Drawing.Size(80, 21);
            this.chkHex.TabIndex = 3;
            this.chkHex.Text = "显示HEX";
            this.chkHex.UseVisualStyleBackColor = true;

            // ══════════════════════════════════════════
            // statusStrip
            // ══════════════════════════════════════════
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsslState,
                new System.Windows.Forms.ToolStripSeparator(),
                this.tsslTx,
                new System.Windows.Forms.ToolStripSeparator(),
                this.tsslRx,
                new System.Windows.Forms.ToolStripSeparator(),
                this.tsslErr,
                new System.Windows.Forms.ToolStripSeparator(),
                this.tsslPoll
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 757);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(998, 22);
            this.statusStrip.TabIndex = 5;

            this.tsslState.Name = "tsslState";
            this.tsslState.Text = "未连接";

            this.tsslTx.Name = "tsslTx";
            this.tsslTx.Text = "TX: 0";

            this.tsslRx.Name = "tsslRx";
            this.tsslRx.Text = "RX: 0";

            this.tsslErr.Name = "tsslErr";
            this.tsslErr.Text = "ERR: 0";

            this.tsslPoll.Name = "tsslPoll";
            this.tsslPoll.Text = "轮询: 停止";

            // ══════════════════════════════════════════
            // MainForm
            // ══════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(998, 779);
            this.Controls.Add(this.grpSerial);
            this.Controls.Add(this.grpCmd);
            this.Controls.Add(this.grpPoll);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.statusStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modbus RTU 主机调试工具";

            // ResumeLayout
            this.grpSerial.ResumeLayout(false);
            this.grpSerial.PerformLayout();
            this.grpCmd.ResumeLayout(false);
            this.grpCmd.PerformLayout();
            this.grpPoll.ResumeLayout(false);
            this.grpPoll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvResult).EndInit();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
