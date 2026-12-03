using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms;

namespace GudangMonitorApp;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length == 2 && args[0] == "--self-test")
        {
            try
            {
                using var form = new MonitorForm();
                form.SelfTest();
                File.WriteAllText(args[1], "PASS: WinForms controls, simulated input, validation, threshold and CSV");
                return 0;
            }
            catch (Exception ex)
            {
                File.WriteAllText(args[1], "FAIL: " + ex);
                return 1;
            }
        }
        Application.Run(new MonitorForm());
        return 0;
    }
}

public sealed class MonitorForm : Form
{
    private readonly ComboBox cmbPort = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
    private readonly Button btnConnect = new() { Text = "Connect", AutoSize = true };
    private readonly Button btnStartLogging = new() { Text = "Start Logging", AutoSize = true };
    private readonly Button btnRefresh = new() { Text = "Refresh COM", AutoSize = true };
    private readonly Button btnSimulate = new() { Text = "Simulasi", AutoSize = true };
    private readonly Label lblSuhu = new() { Text = "-- °C", AutoSize = true, Font = new Font("Segoe UI", 28) };
    private readonly Label lblStatus = new() { Text = "Terputus", AutoSize = true };
    private readonly TextBox txtLog = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
    private readonly NumericUpDown threshold = new() { Minimum = -50, Maximum = 150, DecimalPlaces = 1, Value = 40, Width = 75 };
    private readonly System.Windows.Forms.Timer simulation = new() { Interval = 2000 };
    private SerialPort? serial;
    private string? csvPath;
    private string pending = "";

    public MonitorForm()
    {
        Text = "GudangMonitorApp - ESP32";
        Width = 820; Height = 520; MinimumSize = new Size(560, 350);
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12), WrapContents = true };
        top.Controls.AddRange(new Control[] { cmbPort, btnRefresh, btnConnect, btnSimulate,
            new Label { Text = "Ambang contoh °C:", AutoSize = true }, threshold, btnStartLogging, lblSuhu, lblStatus });
        Controls.Add(txtLog); Controls.Add(top);
        Load += Form1_Load;
        btnRefresh.Click += (_, _) => RefreshPorts();
        btnConnect.Click += btnConnect_Click;
        btnSimulate.Click += (_, _) => ToggleSimulation();
        btnStartLogging.Click += (_, _) => ToggleLogging();
        simulation.Tick += (_, _) => ReceiveLine("Suhu: " + (30 + Random.Shared.NextDouble() * 15).ToString("F1", CultureInfo.InvariantCulture), "simulasi");
        FormClosing += (_, _) => { simulation.Stop(); CloseSerial(); };
        FormClosed += (_, _) => simulation.Dispose();
    }

    private void Form1_Load(object? sender, EventArgs e) => RefreshPorts();

    private void RefreshPorts()
    {
        if (serial != null) return;
        cmbPort.Items.Clear();
        try { cmbPort.Items.AddRange(SerialPort.GetPortNames().OrderBy(x => x).ToArray()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        { lblStatus.Text = "Gagal mendeteksi COM: " + ex.Message; return; }
        if (cmbPort.Items.Count > 0) cmbPort.SelectedIndex = 0;
        else lblStatus.Text = simulation.Enabled ? "Simulasi aktif" : "Tidak ada COM port; gunakan simulasi atau sambungkan ESP32.";
    }

    private void btnConnect_Click(object? sender, EventArgs e)
    {
        if (serial != null) { CloseSerial(); return; }
        if (cmbPort.SelectedItem is not string portName) { lblStatus.Text = "Pilih COM port dahulu."; return; }
        simulation.Stop(); btnSimulate.Text = "Simulasi";
        var candidate = new SerialPort(portName, 9600) { NewLine = "\n", ReadTimeout = 500 };
        try
        {
            pending = "";
            serial = candidate;
            candidate.DataReceived += Serial_DataReceived;
            candidate.Open();
            btnConnect.Text = "Disconnect"; lblStatus.Text = "Terhubung " + portName;
            cmbPort.Enabled = btnRefresh.Enabled = false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
            CloseSerial(); lblStatus.Text = "Gagal koneksi: " + ex.Message;
        }
    }

    private void Serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (sender is not SerialPort port) return;
        try
        {
            string chunk = port.ReadExisting();
            if (chunk.Length == 0 || !IsHandleCreated || IsDisposed) return;
            BeginInvoke((Action)(() =>
            {
                if (serial != port) return;
                pending += chunk;
                int split;
                while ((split = pending.IndexOf('\n')) >= 0)
                {
                    string line = pending[..split].Trim();
                    pending = pending[(split + 1)..];
                    ReceiveLine(line, "serial");
                }
                if (pending.Length > 4096) { pending = ""; lblStatus.Text = "Data serial terlalu panjang / newline hilang."; }
            }));
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed && IsHandleCreated)
            {
                try { BeginInvoke((Action)(() => { if (serial == port) { CloseSerial(); lblStatus.Text = "Serial terputus: " + ex.Message; } })); }
                catch (InvalidOperationException) { }
            }
        }
    }

    private void CloseSerial()
    {
        var port = serial; serial = null; pending = "";
        if (port != null)
        {
            port.DataReceived -= Serial_DataReceived;
            try { port.Dispose(); } catch (IOException) { }
        }
        btnConnect.Text = "Connect"; cmbPort.Enabled = btnRefresh.Enabled = true;
        lblStatus.Text = "Terputus"; lblSuhu.Text = "-- °C";
    }

    private void ToggleSimulation()
    {
        if (simulation.Enabled) { simulation.Stop(); btnSimulate.Text = "Simulasi"; lblStatus.Text = "Simulasi berhenti"; lblSuhu.Text = "-- °C"; return; }
        CloseSerial(); simulation.Start(); btnSimulate.Text = "Stop simulasi";
        ReceiveLine("Suhu: 36.2", "simulasi");
    }

    private void ToggleLogging()
    {
        if (csvPath != null) { csvPath = null; btnStartLogging.Text = "Start Logging"; return; }
        using var dialog = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "data_suhu.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(dialog.FileName, "timestamp,suhu_celsius,label,ambang_celsius,sumber\r\n");
            csvPath = dialog.FileName; btnStartLogging.Text = "Stop Logging";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { lblStatus.Text = "Gagal membuat CSV: " + ex.Message; }
    }

    internal void SelfTest()
    {
        string path = Path.Combine(Path.GetTempPath(), "pbo12-" + Guid.NewGuid() + ".csv");
        try
        {
            File.WriteAllText(path, "timestamp,suhu_celsius,label,ambang_celsius,sumber\r\n");
            csvPath = path;
            ReceiveLine("Suhu: 36.2", "simulasi");
            if (!lblSuhu.Text.Contains("36.2") || !lblStatus.Text.Contains("normal")) throw new Exception("Normal sample failed");
            ReceiveLine("Suhu: 39.99", "simulasi");
            if (!lblStatus.Text.Contains("normal")) throw new Exception("Precision sample failed");
            ReceiveLine("Suhu: 40", "simulasi");
            if (!lblStatus.Text.Contains("bahaya")) throw new Exception("Boundary failed");
            foreach (string invalid in new[] { "bad", "Suhu: NaN", "Suhu: 999", "Suhu: 36,2", "Suhu: " })
                ReceiveLine(invalid, "simulasi");
            var lines = File.ReadAllLines(path);
            if (lines.Length != 4 || !lines[1].Contains(",36.2,normal,40,simulasi") || !lines[2].Contains(",39.99,normal,40,simulasi") || !lines[3].Contains(",40,bahaya,40,simulasi"))
                throw new Exception("CSV or invalid data validation failed");
            ToggleSimulation();
            if (!simulation.Enabled) throw new Exception("Simulation did not start");
            ToggleSimulation();
            if (simulation.Enabled) throw new Exception("Simulation did not stop");
            CloseSerial();
            if (lblSuhu.Text != "-- °C") throw new Exception("Disconnect reset failed");
        }
        finally { simulation.Stop(); csvPath = null; File.Delete(path); }
    }

    private void ReceiveLine(string line, string source)
    {
        if (!line.StartsWith("Suhu:", StringComparison.OrdinalIgnoreCase) ||
            !double.TryParse(line[5..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
            !double.IsFinite(value) || value < -50 || value > 150)
        {
            lblStatus.Text = "Format tidak valid: " + line;
            return;
        }
        string temperature = value.ToString("G", CultureInfo.InvariantCulture);
        string label = value >= (double)threshold.Value ? "bahaya" : "normal";
        string timestamp = DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture);
        lblSuhu.Text = temperature + " °C";
        lblSuhu.ForeColor = label == "bahaya" ? Color.Firebrick : Color.ForestGreen;
        lblStatus.Text = source + " | " + label;
        txtLog.AppendText(timestamp + " | " + temperature + " °C | " + label + " | " + source + Environment.NewLine);
        if (txtLog.TextLength > 60000) txtLog.Text = txtLog.Text[^30000..];
        if (csvPath != null)
        {
            try { File.AppendAllText(csvPath, string.Join(",", timestamp, temperature, label, threshold.Value.ToString(CultureInfo.InvariantCulture), source) + "\r\n"); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { csvPath = null; btnStartLogging.Text = "Start Logging"; lblStatus.Text = "Logging berhenti: " + ex.Message; }
        }
    }
}
