using System;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModbusToolPro
{
    public partial class MainForm : Form
    {
        // ── 核心对象 ──────────────────────────────────
        private readonly ModbusMaster _master = new ModbusMaster();

        // ── 功能码映射 ────────────────────────────────
        private static readonly byte[] FcMap = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x0F, 0x10 };

        // ── 轮询计数 ──────────────────────────────────
        private int _pollRound = 0;

        public MainForm()
        {
            InitializeComponent();
            LoadPorts();

            _master.LogMessage       += OnLog;
            _master.ResponseReceived += OnMasterResponse;
        }

        // ─────────────────────────────────────────────
        // 串口列表
        // ─────────────────────────────────────────────

        private void LoadPorts()
        {
            cmbPort.Items.Clear();
            var ports = SerialPort.GetPortNames().OrderBy(p => p).ToArray();
            if (ports.Length > 0)
            {
                cmbPort.Items.AddRange(ports);
                cmbPort.SelectedIndex = 0;
            }
            else
            {
                cmbPort.Items.Add("（无可用串口）");
                cmbPort.SelectedIndex = 0;
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPorts();
            AddLog(LogLevel.Info, "串口列表已刷新");
        }

        // ─────────────────────────────────────────────
        // 连接 / 断开
        // ─────────────────────────────────────────────

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (_master.IsConnected)
                Disconnect();
            else
                Connect();
        }

        private void Connect()
        {
            try
            {
                string port   = cmbPort.SelectedItem != null ? cmbPort.SelectedItem.ToString() : "COM1";
                int    baud   = int.Parse(cmbBaud.SelectedItem != null ? cmbBaud.SelectedItem.ToString() : "9600");
                int    data   = int.Parse(cmbData.SelectedItem != null ? cmbData.SelectedItem.ToString() : "8");
                var    stop   = (StopBits)Enum.Parse(typeof(StopBits), cmbStop.SelectedItem != null ? cmbStop.SelectedItem.ToString() : "One");
                var    parity = (Parity)Enum.Parse(typeof(Parity), cmbParity.SelectedItem != null ? cmbParity.SelectedItem.ToString() : "None");
                int    t;
                int    timeout = int.TryParse(txtTimeout.Text, out t) ? Math.Max(100, t) : 1000;

                _master.Connect(port, baud, data, stop, parity, timeout);
                SetConnectedUI(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("连接失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Disconnect()
        {
            _master.Disconnect();
            SetConnectedUI(false);
        }

        private void SetConnectedUI(bool connected)
        {
            btnConnect.Text      = connected ? "断开" : "连接";
            btnConnect.BackColor = connected
                ? Color.FromArgb(180, 30, 30)
                : Color.FromArgb(0, 122, 204);
            lblStatus.Text      = connected ? "● 已连接" : "● 未连接";
            lblStatus.ForeColor = connected ? Color.Green : Color.Gray;

            cmbPort.Enabled    = !connected;
            cmbBaud.Enabled    = !connected;
            cmbData.Enabled    = !connected;
            cmbStop.Enabled    = !connected;
            cmbParity.Enabled  = !connected;
            txtTimeout.Enabled = !connected;
            btnRefresh.Enabled = !connected;

            tsslState.Text = connected ? "已连接" : "未连接";
            if (!connected)
            {
                if (_master.IsPolling) StopPoll();
                tsslPoll.Text = "轮询: 停止";
            }
        }

        // ─────────────────────────────────────────────
        // 功能码切换
        // ─────────────────────────────────────────────

        private void CmbFc_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmbFc.SelectedIndex;
            bool isWrite  = idx >= 4;
            bool isMulti  = idx == 6 || idx == 7;   // FC0F / FC10
            bool isSingle = idx == 4 || idx == 5;   // FC05 / FC06

            txtValue.Enabled = isWrite;
            txtQty.Enabled   = !isSingle;
            if (isSingle) txtQty.Text = "1";

            // 提示写入格式
            if (isMulti)
                lblValue.Text = idx == 6
                    ? "写入值(逗号分隔,0/1):"
                    : "写入值(逗号分隔,十进制):";
            else if (idx == 4)
                lblValue.Text = "写入值(0=OFF,1=ON):";
            else
                lblValue.Text = "写入值:";
        }

        // ─────────────────────────────────────────────
        // 单次发送
        // ─────────────────────────────────────────────

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (!CheckConnected()) return;

            try
            {
                byte   slaveId;
                byte   fc;
                ushort addr;
                ushort qty;
                string valStr;
                ParseParams(out slaveId, out fc, out addr, out qty, out valStr);

                Task.Run(() =>
                {
                    ExecuteCommand(slaveId, fc, addr, qty, valStr);
                    UpdateStatusBar();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("参数错误：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        // 轮询
        // ─────────────────────────────────────────────

        private void BtnPoll_Click(object sender, EventArgs e)
        {
            if (!_master.IsPolling)
            {
                if (!CheckConnected()) return;

                byte fc = FcMap[cmbFc.SelectedIndex];
                if (fc > 0x04)
                {
                    MessageBox.Show("轮询仅支持读操作（FC01 ~ FC04）", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    byte   slaveId;
                    byte   fcIgnore;
                    ushort addr;
                    ushort qty;
                    string valStr;
                    ParseParams(out slaveId, out fcIgnore, out addr, out qty, out valStr);

                    int iv;
                    int interval = int.TryParse(txtPollInterval.Text, out iv) ? Math.Max(100, iv) : 1000;
                    int mc;
                    int maxCount = int.TryParse(txtPollCount.Text, out mc) ? mc : 0;

                    _pollRound = 0;
                    _master.StartPolling(slaveId, fc, addr, qty, interval, maxCount, OnPollStopped);

                    btnPoll.Text      = "停止轮询";
                    btnPoll.BackColor = Color.FromArgb(180, 60, 0);
                    tsslPoll.Text     = "轮询: 运行中";
                    AddLog(LogLevel.Info,
                        string.Format("轮询启动 — FC{0:X2} 站={1} 地址={2} 数量={3} 间隔={4}ms{5}",
                            fc, slaveId, addr, qty, interval,
                            maxCount > 0 ? " 最大" + maxCount + "次" : " 无限次"));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("参数错误：" + ex.Message, "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                StopPoll();
            }
        }

        private void StopPoll()
        {
            _master.StopPolling();
            if (btnPoll.InvokeRequired)
                btnPoll.Invoke(new Action(ResetPollUI));
            else
                ResetPollUI();
        }

        private void ResetPollUI()
        {
            btnPoll.Text      = "开始轮询";
            btnPoll.BackColor = Color.FromArgb(0, 100, 180);
            tsslPoll.Text     = string.Format("轮询: 停止（共 {0} 次）", _pollRound);
        }

        private void OnPollStopped()
        {
            if (InvokeRequired) { Invoke(new Action(OnPollStopped)); return; }
            AddLog(LogLevel.Info, string.Format("轮询已完成，共执行 {0} 次", _pollRound));
            ResetPollUI();
        }

        // ─────────────────────────────────────────────
        // 执行命令（在后台线程调用）
        // ─────────────────────────────────────────────

        private void ExecuteCommand(byte slaveId, byte fc, ushort addr, ushort qty, string valStr)
        {
            try
            {
                switch (fc)
                {
                    case 0x01:
                    {
                        var r = _master.ReadCoils(slaveId, addr, qty);
                        if (r != null) ShowCoilResult(addr, r, "线圈 (FC01)");
                        break;
                    }
                    case 0x02:
                    {
                        var r = _master.ReadDiscreteInputs(slaveId, addr, qty);
                        if (r != null) ShowCoilResult(addr, r, "离散输入 (FC02)");
                        break;
                    }
                    case 0x03:
                    {
                        var r = _master.ReadHoldingRegisters(slaveId, addr, qty);
                        if (r != null) ShowRegisterResult(addr, r, "保持寄存器 (FC03)");
                        break;
                    }
                    case 0x04:
                    {
                        var r = _master.ReadInputRegisters(slaveId, addr, qty);
                        if (r != null) ShowRegisterResult(addr, r, "输入寄存器 (FC04)");
                        break;
                    }
                    case 0x05:
                    {
                        bool val = valStr == "1" || valStr.Equals("true", StringComparison.OrdinalIgnoreCase)
                                                 || valStr.Equals("on",   StringComparison.OrdinalIgnoreCase);
                        bool ok = _master.WriteSingleCoil(slaveId, addr, val);
                        AddLog(ok ? LogLevel.Info : LogLevel.Error,
                               ok ? string.Format("FC05 写线圈[{0}] = {1} 成功", addr, val ? "ON" : "OFF")
                                  : "FC05 写线圈失败");
                        break;
                    }
                    case 0x06:
                    {
                        ushort val = ParseUshort(valStr, 0);
                        bool ok = _master.WriteSingleRegister(slaveId, addr, val);
                        AddLog(ok ? LogLevel.Info : LogLevel.Error,
                               ok ? string.Format("FC06 写寄存器[{0}] = {1} (0x{2:X4}) 成功", addr, val, val)
                                  : "FC06 写寄存器失败");
                        break;
                    }
                    case 0x0F:
                    {
                        bool[] vals = valStr.Split(',')
                            .Select(p => p.Trim() == "1" || p.Trim().Equals("true", StringComparison.OrdinalIgnoreCase))
                            .ToArray();
                        bool ok = _master.WriteMultipleCoils(slaveId, addr, vals);
                        AddLog(ok ? LogLevel.Info : LogLevel.Error,
                               ok ? string.Format("FC0F 写多线圈 [{0}~{1}] 成功", addr, addr + vals.Length - 1)
                                  : "FC0F 写多线圈失败");
                        break;
                    }
                    case 0x10:
                    {
                        ushort[] vals = valStr.Split(',')
                            .Select(p => ParseUshort(p.Trim(), 0))
                            .ToArray();
                        bool ok = _master.WriteMultipleRegisters(slaveId, addr, vals);
                        AddLog(ok ? LogLevel.Info : LogLevel.Error,
                               ok ? string.Format("FC10 写多寄存器 [{0}~{1}] 成功", addr, addr + vals.Length - 1)
                                  : "FC10 写多寄存器失败");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog(LogLevel.Error, "命令执行异常: " + ex.Message);
            }
        }

        // ─────────────────────────────────────────────
        // 响应回调（轮询时由 ModbusMaster 触发）
        // ─────────────────────────────────────────────

        private void OnMasterResponse(object sender, MasterResponseEventArgs e)
        {
            _pollRound++;
            if (e.Data is ushort[])
                ShowRegisterResult(e.StartAddress, (ushort[])e.Data, string.Format("FC{0:X2} 第{1}次", e.FunctionCode, _pollRound));
            else if (e.Data is bool[])
                ShowCoilResult(e.StartAddress, (bool[])e.Data, string.Format("FC{0:X2} 第{1}次", e.FunctionCode, _pollRound));

            if (statusStrip.InvokeRequired)
                statusStrip.Invoke(new Action(UpdateStatusBar));
            else
                UpdateStatusBar();

            Control parent = tsslPoll.GetCurrentParent();
            if (parent != null && parent.InvokeRequired)
            {
                int round = _pollRound;
                parent.Invoke(new Action(() => tsslPoll.Text = string.Format("轮询: 第 {0} 次", round)));
            }
            else
            {
                tsslPoll.Text = string.Format("轮询: 第 {0} 次", _pollRound);
            }
        }

        // ─────────────────────────────────────────────
        // 结果显示
        // ─────────────────────────────────────────────

        private void ShowRegisterResult(ushort startAddr, ushort[] values, string title)
        {
            if (dgvResult.InvokeRequired)
            {
                dgvResult.Invoke(new Action(() => ShowRegisterResult(startAddr, values, title)));
                return;
            }

            dgvResult.Columns.Clear();
            dgvResult.Rows.Clear();
            AddCol("addr",  "地址");
            AddCol("dec",   "十进制");
            AddCol("hex",   "十六进制");
            AddCol("bin",   "二进制");
            AddCol("float", "浮点(32位高低字)");

            for (int i = 0; i < values.Length; i++)
            {
                ushort v = values[i];
                string floatStr = "";
                if (i + 1 < values.Length)
                {
                    byte[] fb = BitConverter.GetBytes((uint)((values[i] << 16) | values[i + 1]));
                    if (!BitConverter.IsLittleEndian) Array.Reverse(fb);
                    floatStr = BitConverter.ToSingle(fb, 0).ToString("G6");
                }
                dgvResult.Rows.Add(
                    (startAddr + i).ToString(),
                    v.ToString(),
                    string.Format("0x{0:X4}", v),
                    Convert.ToString(v, 2).PadLeft(16, '0'),
                    floatStr
                );
            }

            lblResultInfo.Text = string.Format("{0}  |  起始地址: {1}  |  共 {2} 个寄存器  |  {3:HH:mm:ss.fff}",
                title, startAddr, values.Length, DateTime.Now);

            if (chkAutoScroll.Checked && dgvResult.Rows.Count > 0)
                dgvResult.FirstDisplayedScrollingRowIndex = 0;
        }

        private void ShowCoilResult(ushort startAddr, bool[] values, string title)
        {
            if (dgvResult.InvokeRequired)
            {
                dgvResult.Invoke(new Action(() => ShowCoilResult(startAddr, values, title)));
                return;
            }

            dgvResult.Columns.Clear();
            dgvResult.Rows.Clear();
            AddCol("addr", "地址");
            AddCol("val",  "值");
            AddCol("desc", "描述");

            for (int i = 0; i < values.Length; i++)
                dgvResult.Rows.Add(
                    (startAddr + i).ToString(),
                    values[i] ? "1" : "0",
                    values[i] ? "ON" : "OFF"
                );

            lblResultInfo.Text = string.Format("{0}  |  起始地址: {1}  |  共 {2} 个  |  {3:HH:mm:ss.fff}",
                title, startAddr, values.Length, DateTime.Now);
        }

        private void AddCol(string name, string header)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name       = name,
                HeaderText = header,
                SortMode   = DataGridViewColumnSortMode.NotSortable
            };
            dgvResult.Columns.Add(col);
        }

        // ─────────────────────────────────────────────
        // 日志
        // ─────────────────────────────────────────────

        private void OnLog(object sender, LogEventArgs e)
        {
            AddLog(e.Level, e.Message);
        }

        private void AddLog(LogLevel level, string message)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => AddLog(level, message)));
                return;
            }

            string ts = DateTime.Now.ToString("HH:mm:ss.fff");
            string prefix;
            Color  color;
            switch (level)
            {
                case LogLevel.Tx:      prefix = "→ TX "; color = Color.Cyan;                    break;
                case LogLevel.Rx:      prefix = "← RX "; color = Color.LightGreen;              break;
                case LogLevel.Error:   prefix = "✗ ERR"; color = Color.OrangeRed;               break;
                case LogLevel.Warning: prefix = "⚠ WRN"; color = Color.Yellow;                  break;
                default:               prefix = "  INF"; color = Color.FromArgb(180, 220, 180); break;
            }

            rtbLog.SelectionStart  = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor  = Color.FromArgb(100, 100, 100);
            rtbLog.AppendText(string.Format("[{0}] ", ts));
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(string.Format("{0}  {1}\n", prefix, message));
            rtbLog.ScrollToCaret();

            // 超过 3000 行时裁剪前 1000 行
            if (rtbLog.Lines.Length > 3000)
            {
                rtbLog.Select(0, rtbLog.GetFirstCharIndexFromLine(1000));
                rtbLog.SelectedText = "";
            }
        }

        private void BtnClearLog_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
        }

        private void BtnSaveLog_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog
            {
                Filter   = "文本文件|*.txt|所有文件|*.*",
                FileName = string.Format("ModbusLog_{0:yyyyMMdd_HHmmss}.txt", DateTime.Now)
            })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(dlg.FileName, rtbLog.Text, Encoding.UTF8);
                    AddLog(LogLevel.Info, "日志已保存: " + dlg.FileName);
                }
            }
        }

        // ─────────────────────────────────────────────
        // 状态栏
        // ─────────────────────────────────────────────

        private void UpdateStatusBar()
        {
            tsslTx.Text  = "TX: "  + _master.TxCount;
            tsslRx.Text  = "RX: "  + _master.RxCount;
            tsslErr.Text = "ERR: " + _master.ErrorCount;
        }

        // ─────────────────────────────────────────────
        // 窗体关闭
        // ─────────────────────────────────────────────

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _master.Disconnect();
            base.OnFormClosing(e);
        }

        // ─────────────────────────────────────────────
        // 工具方法
        // ─────────────────────────────────────────────

        private bool CheckConnected()
        {
            if (_master.IsConnected) return true;
            MessageBox.Show("请先连接串口", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void ParseParams(out byte slaveId, out byte fc, out ushort addr, out ushort qty, out string valStr)
        {
            slaveId = ParseByte(txtSlaveId.Text, 1);
            fc      = FcMap[cmbFc.SelectedIndex];
            addr    = ParseUshort(txtAddr.Text, 0);
            qty     = ParseUshort(txtQty.Text, 1);
            valStr  = txtValue.Text.Trim();
        }

        private static byte ParseByte(string s, byte def)
        {
            byte v;
            return byte.TryParse(s, out v) ? v : def;
        }

        private static ushort ParseUshort(string s, ushort def)
        {
            ushort v;
            return ushort.TryParse(s, out v) ? v : def;
        }
    }
}
