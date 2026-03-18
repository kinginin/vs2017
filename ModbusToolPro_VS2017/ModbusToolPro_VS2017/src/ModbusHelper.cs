using System;

namespace ModbusToolPro
{
    /// <summary>
    /// Modbus RTU 协议辅助工具类，提供 CRC 计算、帧构建与解析功能。
    /// </summary>
    public static class ModbusHelper
    {
        // ─────────────────────────────────────────────
        // CRC-16 / Modbus
        // ─────────────────────────────────────────────

        /// <summary>计算 Modbus CRC-16，返回低字节在前的 2 字节数组。</summary>
        public static byte[] CalculateCrc(byte[] data, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < length; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0) { crc >>= 1; crc ^= 0xA001; }
                    else crc >>= 1;
                }
            }
            return new byte[] { (byte)(crc & 0xFF), (byte)((crc >> 8) & 0xFF) };
        }

        /// <summary>校验帧的 CRC（最后两字节为 CRC，低字节在前）。</summary>
        public static bool VerifyCrc(byte[] data)
        {
            if (data == null || data.Length < 4) return false;
            byte[] expected = CalculateCrc(data, data.Length - 2);
            return data[data.Length - 2] == expected[0] && data[data.Length - 1] == expected[1];
        }

        /// <summary>将字节数组转换为十六进制字符串（空格分隔）。</summary>
        public static string ToHexString(byte[] data)
        {
            if (data == null || data.Length == 0) return string.Empty;
            return BitConverter.ToString(data).Replace("-", " ");
        }

        // ─────────────────────────────────────────────
        // Master 请求帧构建
        // ─────────────────────────────────────────────

        /// <summary>FC01 读线圈（0x01）</summary>
        public static byte[] BuildReadCoils(byte slaveId, ushort startAddr, ushort quantity)
        {
            return BuildReadRequest(slaveId, 0x01, startAddr, quantity);
        }

        /// <summary>FC02 读离散输入（0x02）</summary>
        public static byte[] BuildReadDiscreteInputs(byte slaveId, ushort startAddr, ushort quantity)
        {
            return BuildReadRequest(slaveId, 0x02, startAddr, quantity);
        }

        /// <summary>FC03 读保持寄存器（0x03）</summary>
        public static byte[] BuildReadHoldingRegisters(byte slaveId, ushort startAddr, ushort quantity)
        {
            return BuildReadRequest(slaveId, 0x03, startAddr, quantity);
        }

        /// <summary>FC04 读输入寄存器（0x04）</summary>
        public static byte[] BuildReadInputRegisters(byte slaveId, ushort startAddr, ushort quantity)
        {
            return BuildReadRequest(slaveId, 0x04, startAddr, quantity);
        }

        private static byte[] BuildReadRequest(byte slaveId, byte fc, ushort startAddr, ushort quantity)
        {
            byte[] frame = new byte[8];
            frame[0] = slaveId;
            frame[1] = fc;
            frame[2] = (byte)(startAddr >> 8);
            frame[3] = (byte)(startAddr & 0xFF);
            frame[4] = (byte)(quantity >> 8);
            frame[5] = (byte)(quantity & 0xFF);
            byte[] crc = CalculateCrc(frame, 6);
            frame[6] = crc[0];
            frame[7] = crc[1];
            return frame;
        }

        /// <summary>FC05 写单线圈（0x05）。value=true → 0xFF00，false → 0x0000</summary>
        public static byte[] BuildWriteSingleCoil(byte slaveId, ushort coilAddr, bool value)
        {
            byte[] frame = new byte[8];
            frame[0] = slaveId;
            frame[1] = 0x05;
            frame[2] = (byte)(coilAddr >> 8);
            frame[3] = (byte)(coilAddr & 0xFF);
            frame[4] = value ? (byte)0xFF : (byte)0x00;
            frame[5] = 0x00;
            byte[] crc = CalculateCrc(frame, 6);
            frame[6] = crc[0];
            frame[7] = crc[1];
            return frame;
        }

        /// <summary>FC06 写单寄存器（0x06）</summary>
        public static byte[] BuildWriteSingleRegister(byte slaveId, ushort regAddr, ushort value)
        {
            byte[] frame = new byte[8];
            frame[0] = slaveId;
            frame[1] = 0x06;
            frame[2] = (byte)(regAddr >> 8);
            frame[3] = (byte)(regAddr & 0xFF);
            frame[4] = (byte)(value >> 8);
            frame[5] = (byte)(value & 0xFF);
            byte[] crc = CalculateCrc(frame, 6);
            frame[6] = crc[0];
            frame[7] = crc[1];
            return frame;
        }

        /// <summary>FC15 写多线圈（0x0F）</summary>
        public static byte[] BuildWriteMultipleCoils(byte slaveId, ushort startAddr, bool[] values)
        {
            int quantity = values.Length;
            int byteCount = (quantity + 7) / 8;
            byte[] coilBytes = new byte[byteCount];
            for (int i = 0; i < quantity; i++)
                if (values[i]) coilBytes[i / 8] |= (byte)(1 << (i % 8));

            byte[] frame = new byte[7 + byteCount + 2];
            frame[0] = slaveId;
            frame[1] = 0x0F;
            frame[2] = (byte)(startAddr >> 8);
            frame[3] = (byte)(startAddr & 0xFF);
            frame[4] = (byte)(quantity >> 8);
            frame[5] = (byte)(quantity & 0xFF);
            frame[6] = (byte)byteCount;
            Array.Copy(coilBytes, 0, frame, 7, byteCount);
            byte[] crc = CalculateCrc(frame, 7 + byteCount);
            frame[7 + byteCount] = crc[0];
            frame[8 + byteCount] = crc[1];
            return frame;
        }

        /// <summary>FC16 写多寄存器（0x10）</summary>
        public static byte[] BuildWriteMultipleRegisters(byte slaveId, ushort startAddr, ushort[] values)
        {
            int quantity = values.Length;
            int byteCount = quantity * 2;
            byte[] frame = new byte[7 + byteCount + 2];
            frame[0] = slaveId;
            frame[1] = 0x10;
            frame[2] = (byte)(startAddr >> 8);
            frame[3] = (byte)(startAddr & 0xFF);
            frame[4] = (byte)(quantity >> 8);
            frame[5] = (byte)(quantity & 0xFF);
            frame[6] = (byte)byteCount;
            for (int i = 0; i < quantity; i++)
            {
                frame[7 + i * 2] = (byte)(values[i] >> 8);
                frame[8 + i * 2] = (byte)(values[i] & 0xFF);
            }
            byte[] crc = CalculateCrc(frame, 7 + byteCount);
            frame[7 + byteCount] = crc[0];
            frame[8 + byteCount] = crc[1];
            return frame;
        }

        // ─────────────────────────────────────────────
        // 响应解析
        // ─────────────────────────────────────────────

        /// <summary>解析 FC01/FC02 响应，返回线圈/离散量布尔数组。</summary>
        public static bool[] ParseCoilResponse(byte[] response, int expectedQuantity)
        {
            if (response == null || response.Length < 5) return null;
            if (!VerifyCrc(response)) return null;
            bool[] result = new bool[expectedQuantity];
            for (int i = 0; i < expectedQuantity; i++)
            {
                int byteIndex = i / 8;
                int bitIndex  = i % 8;
                if (3 + byteIndex < response.Length - 2)
                    result[i] = (response[3 + byteIndex] & (1 << bitIndex)) != 0;
            }
            return result;
        }

        /// <summary>解析 FC03/FC04 响应，返回寄存器 ushort 数组。</summary>
        public static ushort[] ParseRegisterResponse(byte[] response)
        {
            if (response == null || response.Length < 5) return null;
            if (!VerifyCrc(response)) return null;
            int byteCount = response[2];
            int regCount  = byteCount / 2;
            ushort[] result = new ushort[regCount];
            for (int i = 0; i < regCount; i++)
                result[i] = (ushort)((response[3 + i * 2] << 8) | response[4 + i * 2]);
            return result;
        }

        /// <summary>判断响应是否为 Modbus 异常响应（功能码最高位为 1）。</summary>
        public static bool IsExceptionResponse(byte[] response, out byte exceptionCode)
        {
            exceptionCode = 0;
            if (response == null || response.Length < 3) return false;
            if ((response[1] & 0x80) != 0)
            {
                exceptionCode = response[2];
                return true;
            }
            return false;
        }

        /// <summary>将 Modbus 异常码转换为可读描述。</summary>
        public static string GetExceptionDescription(byte code)
        {
            switch (code)
            {
                case 0x01: return "非法功能码";
                case 0x02: return "非法数据地址";
                case 0x03: return "非法数据值";
                case 0x04: return "从站设备故障";
                case 0x05: return "确认（长时间处理）";
                case 0x06: return "从站设备忙";
                case 0x08: return "存储奇偶性差错";
                case 0x0A: return "不可用网关路径";
                case 0x0B: return "网关目标设备响应失败";
                default:   return string.Format("未知异常码 0x{0:X2}", code);
            }
        }
    }
}
