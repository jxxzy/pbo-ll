using System.IO.Ports;
using System.Globalization;
using System.Text;
namespace GudangMonitorApp;

public partial class Form1 : Form
{
    private SerialPort? serial;
    private readonly StringBuilder receiveBuffer = new();
    private bool discardLine, isLogging;
    // Nilai contoh dari project pengguna, bukan standar keselamatan.
    private const double DangerTemperature = 37.5;
    private string? csvPath;
    public Form1() => InitializeComponent();
    private void Form1_Load(object? sender, EventArgs e) => RefreshPortList();
    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshPortList();
    private void RefreshPortList()
    {
        if (serial != null) return;
        try
        {
            cmbPort.Items.Clear();
            cmbPort.Items.AddRange(SerialPort.GetPortNames().OrderBy(x => x).ToArray());
            if (cmbPort.Items.Count > 0) cmbPort.SelectedIndex = 0;
            else AppendLog("Tidak ada COM port. Sambungkan ESP32 dan klik Refresh COM.");
        }
        catch (Exception ex) { AppendLog("Deteksi COM gagal: " + ex.Message); }
    }
    private void btnConnect_Click(object? sender, EventArgs e)
    {
        if (serial != null) { Disconnect(); return; }
        if (cmbPort.SelectedItem is not string name) { AppendLog("Pilih port COM terlebih dahulu."); return; }
        try
        {
            var p = new SerialPort(name, 9600, Parity.None, 8, StopBits.One) { ReadTimeout = 500, WriteTimeout = 500 };
            serial = p;
            receiveBuffer.Clear(); discardLine = false;
            p.DataReceived += Serial_DataReceived;
            p.Open();
            cmbPort.Enabled = btnRefresh.Enabled = false;
            btnConnect.Text = "Putuskan";
            btnStartLogging.Enabled = true;
            AppendLog($"Terhubung ke {name} pada 9600 baud.");
        }
        catch (Exception ex) { Disconnect(); AppendLog("Koneksi gagal: " + ex.Message); }
    }
    private void Serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (sender is not SerialPort p) return;
        try
        {
            string chunk = p.ReadExisting();
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(() =>
            {
                if (serial != p) return;
                foreach (char c in chunk)
                {
                    if (c == '\n')
                    {
                        if (!discardLine && receiveBuffer.Length > 0) ProcessTemperatureLine(receiveBuffer.ToString().Trim());
                        receiveBuffer.Clear(); discardLine = false;
                    }
                    else if (!discardLine)
                    {
                        receiveBuffer.Append(c);
                        if (receiveBuffer.Length > 1024) { receiveBuffer.Clear(); discardLine = true; AppendLog("Baris terlalu panjang, ditolak."); }
                    }
                }
            }));
        }
        catch (Exception ex)
        {
            try { if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(() => { if (serial == p) { Disconnect(); AppendLog("Error serial: " + ex.Message); } })); }
            catch (InvalidOperationException) { }
        }
    }
    private void ProcessTemperatureLine(string data)
    {
        if (!TryParseTemperature(data, out double temperature)) { AppendLog("Data tidak dikenali: " + data); return; }
        string status = temperature >= DangerTemperature ? "BAHAYA" : "NORMAL";
        string value = temperature.ToString("G", CultureInfo.InvariantCulture);
        lblSuhu.Text = $"Suhu: {value} °C";
        lblStatus.Text = $"Status: {status}";
        lblStatus.ForeColor = status == "BAHAYA" ? Color.Red : Color.Green;
        AppendLog($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Suhu: {value} °C - {status}");
        if (isLogging) WriteCsvRow(temperature, status);
    }
    internal static bool TryParseTemperature(string data, out double temperature)
    {
        temperature = 0; data = data.Trim();
        return data.StartsWith("Suhu:", StringComparison.OrdinalIgnoreCase)
            && double.TryParse(data[5..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out temperature)
            && double.IsFinite(temperature) && temperature >= -50 && temperature <= 150;
    }
    private void btnStartLogging_Click(object? sender, EventArgs e)
    {
        if (isLogging) { StopLogging(); AppendLog("Logging dihentikan."); return; }
        if (serial == null) return;
        using var dialog = new SaveFileDialog { FileName = "data_suhu.csv", Filter = "CSV (*.csv)|*.csv", OverwritePrompt = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { StartLogging(dialog.FileName); AppendLog("Logging aktif: " + csvPath); }
        catch (Exception ex) { StopLogging(); AppendLog("Gagal membuka CSV: " + ex.Message); }
    }
    private void StartLogging(string path)
    {
        File.WriteAllText(path, "timestamp,temperature_c,status" + Environment.NewLine, new UTF8Encoding(false));
        csvPath = path; isLogging = true; btnStartLogging.Text = "Hentikan Logging";
    }
    private void StopLogging()
    {
        isLogging = false; csvPath = null; btnStartLogging.Text = "Mulai Logging";
    }
    private void WriteCsvRow(double temperature, string status)
    {
        if (csvPath == null) return;
        try { File.AppendAllText(csvPath, $"{DateTimeOffset.Now:O},{temperature.ToString("G", CultureInfo.InvariantCulture)},{status}{Environment.NewLine}", new UTF8Encoding(false)); }
        catch (Exception ex) { StopLogging(); AppendLog("Gagal menulis CSV: " + ex.Message); }
    }
    private void AppendLog(string message)
    {
        txtLog.AppendText(message + Environment.NewLine);
        if (txtLog.TextLength > 60000) txtLog.Text = txtLog.Text[^30000..];
        txtLog.SelectionStart = txtLog.TextLength; txtLog.ScrollToCaret();
    }
    private void Disconnect()
    {
        var p = serial; serial = null;
        if (p != null)
        {
            p.DataReceived -= Serial_DataReceived;
            try { p.Dispose(); } catch (Exception ex) { AppendLog("Penutupan COM: " + ex.Message); }
        }
        receiveBuffer.Clear(); discardLine = false; StopLogging();
        cmbPort.Enabled = btnRefresh.Enabled = true;
        btnConnect.Text = "Hubungkan"; btnStartLogging.Enabled = false;
        lblSuhu.Text = "Suhu: -- °C"; lblStatus.Text = "Status: Menunggu"; lblStatus.ForeColor = SystemColors.ControlText;
        AppendLog("Koneksi serial diputus.");
    }
    private void Form1_FormClosing(object? sender, FormClosingEventArgs e) => Disconnect();
    internal void SelfTest()
    {
        string path = Path.GetTempFileName();
        try
        {
            StartLogging(path);
            ProcessTemperatureLine("Suhu: 37.49");
            if (lblStatus.Text != "Status: NORMAL") throw new Exception("Normal");
            ProcessTemperatureLine("Suhu: 37.5");
            if (lblStatus.Text != "Status: BAHAYA") throw new Exception("Boundary");
            foreach (string line in new[]{"BAD", "Other: 39", "Suhu: NaN", "Suhu: 999"}) ProcessTemperatureLine(line);
            StopLogging(); ProcessTemperatureLine("Suhu: 36.2");
            var lines = File.ReadAllLines(path);
            if (lines.Length != 3 || lines[0] != "timestamp,temperature_c,status" || !lines[1].EndsWith(",37.49,NORMAL") || !lines[2].EndsWith(",37.5,BAHAYA"))
                throw new Exception("CSV validation");
        }
        finally { StopLogging(); File.Delete(path); }
    }
}
