using System.IO.Ports;
using ScottPlot.WinForms;

namespace PotGraph;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new GraphForm(args.Length > 0 ? args[0] : "COM3"));
    }
}

class GraphForm : Form
{
    readonly FormsPlot plot = new() { Dock = DockStyle.Fill };
    readonly ScottPlot.Plottables.DataStreamer streamer;
    readonly SerialPort port;
    readonly System.Windows.Forms.Timer timer = new() { Interval = 30 };
    string buffer = "";

    public GraphForm(string portName)
    {
        Text = "Pot reading";
        Width = 900;
        Height = 500;
        Controls.Add(plot);

        streamer = plot.Plot.Add.DataStreamer(500);
        streamer.ViewScrollLeft();
        streamer.ManageAxisLimits = false;
        plot.Plot.Axes.SetLimits(0, 500, 0, 4095);
        plot.Plot.Title("Pot reading (raw ADC)");

        port = new SerialPort(portName, 115200);
        port.Open();

        timer.Tick += (_, _) => ReadAvailable();
        timer.Start();
        FormClosing += (_, _) => { timer.Stop(); port.Close(); };
    }

    void ReadAvailable()
    {
        buffer += port.ReadExisting();
        bool updated = false;
        int nl;
        while ((nl = buffer.IndexOf('\n')) >= 0)
        {
            var parts = buffer[..nl].Trim().Split(',');
            buffer = buffer[(nl + 1)..];
            if (parts.Length == 3 && parts[0] == "P"
                && int.TryParse(parts[2], out var raw))
            {
                streamer.Add(raw);
                updated = true;
            }
        }
        if (updated) plot.Refresh();
    }
}