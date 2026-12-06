using System.IO.Ports;

var port = new SerialPort(args.Length > 0 ? args[0] : "COM3", 115200)
{
    NewLine = "\n"
};
port.Open();

while (true)
{
    var parts = port.ReadLine().Trim().Split(',');
    if (parts.Length == 3 && parts[0] == "P"
        && uint.TryParse(parts[1], out var ms)
        && int.TryParse(parts[2], out var raw))
    {
        Console.WriteLine($"{ms,8} ms  {raw,4}  ({raw / 4095.0 * 3.3:F2} V)");
    }
}