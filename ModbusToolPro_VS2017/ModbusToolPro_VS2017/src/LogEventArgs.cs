using System;

namespace ModbusToolPro
{
    public enum LogLevel { Info, Tx, Rx, Error, Warning }

    public class LogEventArgs : EventArgs
    {
        public LogLevel Level     { get; private set; }
        public string   Message   { get; private set; }
        public DateTime Timestamp { get; private set; }

        public LogEventArgs(LogLevel level, string message)
        {
            Level     = level;
            Message   = message;
            Timestamp = DateTime.Now;
        }
    }
}
