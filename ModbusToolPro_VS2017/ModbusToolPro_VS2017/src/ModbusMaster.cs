using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ModbusToolPro
{
    /// <summary>
    /// Modbus RTU 主机（Master）实现。
    /// 支持功能码：FC01~FC06、FC0F、FC10。
    /// </summary>
    public class ModbusMaster
    {
        private SerialPort _port;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        // 上一次发送完成的时间，用于帧间隔保护
        private DateTime _lastTxTime = DateTime.MinValue;

        // ── 轮询 ─────────────────────────────────────
        private CancellationTokenSource _pollCts;
        private Task _pollTask;

        // ── 统计 ─────────────────────────────────────
        public int TxCount    { get; private set; }
        public int RxCount    { get; private set; }
        public int ErrorCount { get; private set; }

        // ── 事件 ─────────────────────────────────────
        public event EventHandler<LogEventArgs>            LogMessage;
        public event EventHandler<MasterResponseEventArgs> ResponseReceived;

        public bool IsConnected => _port != null && _port.IsOpen;
        public bool IsPolling   => _pollTask != null && !_pollTask.IsCompleted;

        // ─────────────────────────────────────────────
        // 连接 / 断开
        // ─────────────────────────────────────────────

        public void Connect(string portName, int baudRate, int dataBits,
                            StopBits stopBits, Parity parity, int timeoutMs = 1000)
        {
            if (IsConnected) Disconnect();

            _port = new SerialPort(portName)
            {
                BaudRate     = baudRate,
                DataBits     = dataBits,
                StopBits     = stopBits,
                Parity       = parity,
                ReadTimeout  = timeoutMs,
                WriteTimeout = Math.Min(timeoutMs, 2000)
            };
            _port.Open();

            // 连接后先清空缓冲区，防止上次残留数据
            Thread.Sleep(50);
            _port.DiscardInBuffer();
            _port.DiscardOutBuffer();

            Log(LogLevel.Info,
                string.Format("串口已打开: {0}  {1},{2},{3},{4}  超时={5}ms",
                    portName, baudRate, dataBits, stopBits, parity, timeoutMs));
        }

        public void Disconnect()
        {
            StopPolling();
            if (_port != null && _port.IsOpen) { _port.Close(); _port.Dispose(); }
            _port = null;
            Log(LogLevel.Info, "串口已关闭");
        }

        // ─────────────────────────────────────────────
        // 底层收发（带互斥锁）
        // ─────────────────────────────────────────────

        /// <summary>
        /// 根据功能码和请求参数计算期望的响应帧长度。
        /// 返回 -1 表示长度不定（需按帧结束判断）。
        /// </summary>
        private static int GetExpectedResponseLength(byte[] request)
        {
            if (request == null || request.Length < 2) return -1;
            byte fc = request[1];
            switch (fc)
            {
                case 0x01:
                case 0x02:
                {
                    // 响应: SlaveId(1) + FC(1) + ByteCount(1) + Data(N) + CRC(2)
                    // quantity 在 request[4..5]
                    int qty = (request[4] << 8) | request[5];
                    int byteCount = (qty + 7) / 8;
                    return 5 + byteCount;
                }
                case 0x03:
                case 0x04:
                {
                    // 响应: SlaveId(1) + FC(1) + ByteCount(1) + Data(qty*2) + CRC(2)
                    int qty = (request[4] << 8) | request[5];
                    return 5 + qty * 2;
                }
                case 0x05:
                case 0x06:
                    // 响应: 原样回显请求帧（8字节）
                    return 8;
                case 0x0F:
                case 0x10:
                    // 响应: SlaveId(1) + FC(1) + StartAddr(2) + Qty(2) + CRC(2) = 8
                    return 8;
                default:
                    return -1;
            }
        }

        private byte[] SendAndReceive(byte[] request)
        {
            if (_port == null || !_port.IsOpen)
                throw new InvalidOperationException("串口未打开");

            _lock.Wait();
            try
            {
                // ── 帧间隔保护 ────────────────────────
                // Modbus RTU 规定帧间隔至少 3.5 个字符时间。
                // 以 9600bps 为例约 4ms，这里统一保留 10ms 以兼容低速设备。
                double msSinceLast = (DateTime.UtcNow - _lastTxTime).TotalMilliseconds;
                if (msSinceLast < 10)
                    Thread.Sleep((int)(10 - msSinceLast));

                // ── 清空缓冲区 ────────────────────────
                _port.DiscardInBuffer();
                _port.DiscardOutBuffer();

                // ── 发送请求 ──────────────────────────
                Log(LogLevel.Tx, ModbusHelper.ToHexString(request));
                _port.Write(request, 0, request.Length);
                TxCount++;
                _lastTxTime = DateTime.UtcNow;

                // ── 接收响应（固定长度优先）───────────
                int expectedLen = GetExpectedResponseLength(request);
                byte[] resp;

                if (expectedLen > 0)
                {
                    resp = ReadExact(expectedLen);
                }
                else
                {
                    // 长度不定：20ms 无新数据视为帧结束
                    resp = ReadUntilSilence(20);
                }

                if (resp == null || resp.Length == 0)
                {
                    ErrorCount++;
                    Log(LogLevel.Error, "超时：未收到响应");
                    return null;
                }

                RxCount++;
                Log(LogLevel.Rx, ModbusHelper.ToHexString(resp));
                return resp;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <summary>
        /// 精确读取指定字节数，超时返回已读到的内容（长度可能不足）。
        /// </summary>
        private byte[] ReadExact(int length)
        {
            byte[] buf     = new byte[length];
            int    total   = 0;
            var    deadline = DateTime.UtcNow.AddMilliseconds(_port.ReadTimeout);

            while (total < length && DateTime.UtcNow < deadline)
            {
                int available = _port.BytesToRead;
                if (available > 0)
                {
                    int toRead = Math.Min(available, length - total);
                    int n = _port.Read(buf, total, toRead);
                    total += n;
                }
                else
                {
                    Thread.Sleep(2);
                }
            }

            if (total == 0) return new byte[0];
            if (total < length)
            {
                // 收到的字节数不足，可能是异常响应帧（5字节）
                byte[] partial = new byte[total];
                Array.Copy(buf, partial, total);
                return partial;
            }
            return buf;
        }

        /// <summary>
        /// 读取直到总线静默超过 silenceMs 毫秒。
        /// </summary>
        private byte[] ReadUntilSilence(int silenceMs)
        {
            byte[] buf     = new byte[256];
            int    total   = 0;
            var    deadline = DateTime.UtcNow.AddMilliseconds(_port.ReadTimeout);

            while (DateTime.UtcNow < deadline)
            {
                if (_port.BytesToRead > 0)
                {
                    int n = _port.Read(buf, total, Math.Min(_port.BytesToRead, buf.Length - total));
                    total += n;
                    Thread.Sleep(silenceMs);
                    if (_port.BytesToRead == 0) break;
                }
                else
                {
                    Thread.Sleep(2);
                }
            }

            if (total == 0) return new byte[0];
            byte[] result = new byte[total];
            Array.Copy(buf, result, total);
            return result;
        }

        // ─────────────────────────────────────────────
        // 公开读写方法
        // ─────────────────────────────────────────────

        /// <summary>FC01 读线圈</summary>
        public bool[] ReadCoils(byte slaveId, ushort startAddr, ushort quantity)
        {
            var req  = ModbusHelper.BuildReadCoils(slaveId, startAddr, quantity);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x01)
                ? ModbusHelper.ParseCoilResponse(resp, quantity) : null;
        }

        /// <summary>FC02 读离散输入</summary>
        public bool[] ReadDiscreteInputs(byte slaveId, ushort startAddr, ushort quantity)
        {
            var req  = ModbusHelper.BuildReadDiscreteInputs(slaveId, startAddr, quantity);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x02)
                ? ModbusHelper.ParseCoilResponse(resp, quantity) : null;
        }

        /// <summary>FC03 读保持寄存器</summary>
        public ushort[] ReadHoldingRegisters(byte slaveId, ushort startAddr, ushort quantity)
        {
            var req  = ModbusHelper.BuildReadHoldingRegisters(slaveId, startAddr, quantity);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x03)
                ? ModbusHelper.ParseRegisterResponse(resp) : null;
        }

        /// <summary>FC04 读输入寄存器</summary>
        public ushort[] ReadInputRegisters(byte slaveId, ushort startAddr, ushort quantity)
        {
            var req  = ModbusHelper.BuildReadInputRegisters(slaveId, startAddr, quantity);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x04)
                ? ModbusHelper.ParseRegisterResponse(resp) : null;
        }

        /// <summary>FC05 写单线圈</summary>
        public bool WriteSingleCoil(byte slaveId, ushort coilAddr, bool value)
        {
            var req  = ModbusHelper.BuildWriteSingleCoil(slaveId, coilAddr, value);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x05);
        }

        /// <summary>FC06 写单寄存器</summary>
        public bool WriteSingleRegister(byte slaveId, ushort regAddr, ushort value)
        {
            var req  = ModbusHelper.BuildWriteSingleRegister(slaveId, regAddr, value);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x06);
        }

        /// <summary>FC0F 写多线圈</summary>
        public bool WriteMultipleCoils(byte slaveId, ushort startAddr, bool[] values)
        {
            var req  = ModbusHelper.BuildWriteMultipleCoils(slaveId, startAddr, values);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x0F);
        }

        /// <summary>FC10 写多寄存器</summary>
        public bool WriteMultipleRegisters(byte slaveId, ushort startAddr, ushort[] values)
        {
            var req  = ModbusHelper.BuildWriteMultipleRegisters(slaveId, startAddr, values);
            var resp = SendAndReceive(req);
            return CheckAndParse(resp, slaveId, 0x10);
        }

        // ─────────────────────────────────────────────
        // 轮询
        // ─────────────────────────────────────────────

        public void StartPolling(byte slaveId, byte fc, ushort startAddr, ushort quantity,
                                 int intervalMs, int maxCount = 0, Action onCompleted = null)
        {
            StopPolling();
            _pollCts  = new CancellationTokenSource();
            var token = _pollCts.Token;

            _pollTask = Task.Run(() =>
            {
                int round = 0;
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        object result = null;
                        switch (fc)
                        {
                            case 0x01: result = ReadCoils(slaveId, startAddr, quantity);            break;
                            case 0x02: result = ReadDiscreteInputs(slaveId, startAddr, quantity);   break;
                            case 0x03: result = ReadHoldingRegisters(slaveId, startAddr, quantity); break;
                            case 0x04: result = ReadInputRegisters(slaveId, startAddr, quantity);   break;
                        }
                        if (result != null)
                        {
                            var handler = ResponseReceived;
                            if (handler != null)
                                handler(this, new MasterResponseEventArgs(fc, startAddr, result));
                        }
                    }
                    catch (Exception ex)
                    {
                        Log(LogLevel.Error, "轮询异常: " + ex.Message);
                    }

                    round++;
                    if (maxCount > 0 && round >= maxCount) break;

                    int waited = 0;
                    while (waited < intervalMs && !token.IsCancellationRequested)
                    {
                        Thread.Sleep(Math.Min(50, intervalMs - waited));
                        waited += 50;
                    }
                }

                if (onCompleted != null) onCompleted();
            }, token);
        }

        public void StopPolling()
        {
            if (_pollCts != null) _pollCts.Cancel();
            try
            {
                if (_pollTask != null) _pollTask.Wait(TimeSpan.FromSeconds(5));
            }
            catch { }
            _pollCts  = null;
            _pollTask = null;
        }

        // ─────────────────────────────────────────────
        // 辅助
        // ─────────────────────────────────────────────

        private bool CheckAndParse(byte[] resp, byte slaveId, byte expectedFc)
        {
            if (resp == null || resp.Length == 0) return false;

            // 先检查异常响应（功能码最高位为 1）
            byte exCode;
            if (ModbusHelper.IsExceptionResponse(resp, out exCode))
            {
                ErrorCount++;
                Log(LogLevel.Error, "从机异常响应: " + ModbusHelper.GetExceptionDescription(exCode));
                return false;
            }

            // CRC 校验
            if (!ModbusHelper.VerifyCrc(resp))
            {
                ErrorCount++;
                Log(LogLevel.Error, "CRC 校验失败  收到: " + ModbusHelper.ToHexString(resp));
                return false;
            }

            // 站地址 + 功能码校验
            if (resp[0] != slaveId || resp[1] != expectedFc)
            {
                ErrorCount++;
                Log(LogLevel.Error,
                    string.Format("响应帧不匹配: 期望 站={0} FC={1:X2}，实际 站={2} FC={3:X2}  原始帧: {4}",
                        slaveId, expectedFc, resp[0], resp[1], ModbusHelper.ToHexString(resp)));
                return false;
            }

            return true;
        }

        private void Log(LogLevel level, string msg)
        {
            var handler = LogMessage;
            if (handler != null) handler(this, new LogEventArgs(level, msg));
        }
    }

    // ── 事件参数 ─────────────────────────────────────

    public class MasterResponseEventArgs : EventArgs
    {
        public byte   FunctionCode { get; private set; }
        public ushort StartAddress { get; private set; }
        public object Data         { get; private set; }

        public MasterResponseEventArgs(byte fc, ushort addr, object data)
        {
            FunctionCode = fc;
            StartAddress = addr;
            Data         = data;
        }
    }
}
