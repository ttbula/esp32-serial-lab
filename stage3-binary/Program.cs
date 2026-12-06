using System.IO.Ports;

var port = new SerialPort(args.Length > 0 ? args[0] : "COM3", 115200);
port.Open();

var state = State.Sync1;
var buf = new byte[300];
int got = 0, total = 0, good = 0, bad = 0;

while (true)
{
    int b = port.ReadByte();
    switch (state)
    {
        case State.Sync1:
            if (b == 0xAA) state = State.Sync2;
            break;

        case State.Sync2:
            if (b == 0x55) state = State.Len;
            else if (b != 0xAA) state = State.Sync1;
            break;

        case State.Len:
            buf[0] = (byte)b;
            total = b + 4;
            got = 1;
            state = State.Body;
            break;

        case State.Body:
            buf[got++] = (byte)b;
            if (got < total) break;

            int len = buf[0];
            ushort expected = (ushort)(buf[len + 2] | (buf[len + 3] << 8));
            ushort actual = Crc16(buf.AsSpan(0, len + 2));
            if (expected == actual)
            {
                good++;
                if (buf[1] == 0x01 && len == 6)
                {
                    uint ms = BitConverter.ToUInt32(buf, 2);
                    ushort raw = BitConverter.ToUInt16(buf, 6);
                    Console.WriteLine($"{ms,8} ms  {raw,4}  good={good} bad={bad}");
                }
            }
            else
            {
                bad++;
            }
            state = State.Sync1;
            break;
    }
}

static ushort Crc16(ReadOnlySpan<byte> data)
{
    ushort crc = 0xFFFF;
    foreach (var x in data)
    {
        crc ^= (ushort)(x << 8);
        for (int i = 0; i < 8; i++)
            crc = (crc & 0x8000) != 0
                ? (ushort)((crc << 1) ^ 0x1021)
                : (ushort)(crc << 1);
    }
    return crc;
}

enum State { Sync1, Sync2, Len, Body }