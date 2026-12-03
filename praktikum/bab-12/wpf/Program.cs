using System;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;

namespace GudangMonitorWpf;
internal static class Program
{
    [STAThread] static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--self-test")
        {
            try
            {
                if (!MonitorWindow.TryTemperature("Suhu: 39.99", out var v) || v != 39.99 ||
                    MonitorWindow.TryTemperature("Suhu: NaN", out _) || MonitorWindow.TryTemperature("Suhu: 999", out _))
                    throw new Exception("Parser failed");
                var app = new Application();
                var win = new MonitorWindow();
                win.SelfTest();
                win.Close();
                File.WriteAllText(args[1], "PASS: WPF parser, controls, threshold and CSV");
                return 0;
            }
            catch (Exception ex) { File.WriteAllText(args[1], "FAIL: " + ex); return 1; }
        }
        return new Application().Run(new MonitorWindow());
    }
}
public sealed class MonitorWindow : Window
{
    readonly ComboBox ports = new() { Width = 100, Margin = new Thickness(4) };
    readonly Button connect = new() { Content = "Connect", Margin = new Thickness(4) };
    readonly Button refresh = new() { Content = "Refresh COM", Margin = new Thickness(4) };
    readonly Button simulate = new() { Content = "Simulasi", Margin = new Thickness(4) };
    readonly Button logging = new() { Content = "Start Logging", Margin = new Thickness(4) };
    readonly TextBox threshold = new() { Text = "40", Width = 65, Margin = new Thickness(4) };
    readonly TextBlock status = new() { Text = "Terputus", TextWrapping = TextWrapping.Wrap };
    readonly TextBlock temperature = new() { Text = "-- °C", FontSize = 32 };
    readonly TextBox history = new() { IsReadOnly = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(2) };
    SerialPort? serial;
    string pending = "";
    bool discard;
    string? csv;
    public MonitorWindow()
    {
        Title = "GudangMonitorApp — WPF"; Width = 780; Height = 500; MinWidth = 420; MinHeight = 300;
        var layout = new DockPanel { Margin = new Thickness(12) };
        var top = new StackPanel();
        var bar = new WrapPanel();
        foreach (var c in new UIElement[]{ports,refresh,connect,simulate,new TextBlock{Text="Ambang contoh °C",Margin=new Thickness(4)},threshold,logging}) bar.Children.Add(c);
        top.Children.Add(bar); top.Children.Add(temperature); top.Children.Add(status);
        DockPanel.SetDock(top,Dock.Top); layout.Children.Add(top);layout.Children.Add(history);Content=layout;
        refresh.Click += (_,_)=>RefreshPorts();connect.Click += (_,_)=>ToggleSerial();
        simulate.Click += (_,_)=>{if(timer.IsEnabled){StopSimulation();status.Text="Simulasi berhenti";}else{CloseSerial();timer.Start();simulate.Content="Stop simulasi";Receive("Suhu: 36.2","simulasi");}};
        timer.Tick += (_,_)=>Receive("Suhu: "+(30+Random.Shared.NextDouble()*15).ToString("F2",CultureInfo.InvariantCulture),"simulasi");
        logging.Click += (_,_)=>ToggleLogging();
        Loaded += (_,_)=>RefreshPorts();Closing += (_,_)=>{StopSimulation();CloseSerial();};
    }
    void RefreshPorts()
    {
        if(serial!=null)return;
        try{ports.ItemsSource=SerialPort.GetPortNames().OrderBy(x=>x).ToArray();ports.SelectedIndex=ports.Items.Count>0?0:-1;if(ports.Items.Count==0)status.Text="COM tidak ditemukan.";}
        catch(Exception ex){status.Text="COM: "+ex.Message;}
    }
    void StopSimulation(){timer.Stop();simulate.Content="Simulasi";}
    void ToggleSerial()
    {
        if(serial!=null){CloseSerial();return;}
        if(ports.SelectedItem is not string name){status.Text="Pilih COM.";return;}
        StopSimulation();
        try{serial=new SerialPort(name,9600);pending="";discard=false;serial.DataReceived+=OnData;serial.Open();connect.Content="Disconnect";ports.IsEnabled=refresh.IsEnabled=false;status.Text="Terhubung "+name;}
        catch(Exception ex){CloseSerial();status.Text="Koneksi gagal: "+ex.Message;}
    }
    void OnData(object sender,SerialDataReceivedEventArgs e)
    {
        if(sender is not SerialPort p)return;
        try{string chunk=p.ReadExisting();Dispatcher.BeginInvoke(new Action(()=>{if(serial!=p)return;foreach(char ch in chunk){if(ch=='\n'){if(!discard&&pending.Trim().Length>0)Receive(pending,"serial");pending="";discard=false;}else if(!discard){pending+=ch;if(pending.Length>1024){discard=true;pending="";status.Text="Baris terlalu panjang.";}}}}));}
        catch(Exception ex){if(!Dispatcher.HasShutdownStarted)Dispatcher.BeginInvoke(new Action(()=>{if(serial==p){CloseSerial();status.Text="Serial gagal: "+ex.Message;}}));}
    }
    void CloseSerial(){var p=serial;serial=null;pending="";discard=false;if(p!=null){p.DataReceived-=OnData;try{p.Dispose();}catch(IOException){}}connect.Content="Connect";ports.IsEnabled=refresh.IsEnabled=true;status.Text="Terputus";temperature.Text="-- °C";}
    public static bool TryTemperature(string line,out double value){line=line.Trim();value=0;return line.StartsWith("Suhu:",StringComparison.OrdinalIgnoreCase)&&double.TryParse(line[5..].Trim(),NumberStyles.Float,CultureInfo.InvariantCulture,out value)&&double.IsFinite(value)&&value>=-50&&value<=150;}
    void Receive(string line,string source)
    {
        if(!TryTemperature(line,out double v)||!double.TryParse(threshold.Text,NumberStyles.Float,CultureInfo.InvariantCulture,out double t)||!double.IsFinite(t)||t< -50||t>150){status.Text="Data/ambang tidak valid.";return;}
        string label=v>=t?"bahaya":"normal",val=v.ToString("G",CultureInfo.InvariantCulture),stamp=DateTimeOffset.Now.ToString("O",CultureInfo.InvariantCulture);
        temperature.Text=val+" °C";status.Text=source+" | "+label;
        history.AppendText(stamp+" | "+val+" | "+label+Environment.NewLine);if(history.Text.Length>60000)history.Text=history.Text[^30000..];history.ScrollToEnd();
        if(csv!=null)try{File.AppendAllText(csv,string.Join(",",stamp,val,label,t.ToString("G",CultureInfo.InvariantCulture),source)+"\r\n");}catch(Exception ex){csv=null;logging.Content="Start Logging";status.Text="CSV gagal: "+ex.Message;}
    }
    void ToggleLogging()
    {
        if(csv!=null){csv=null;logging.Content="Start Logging";return;}
        var dialog=new SaveFileDialog{Filter="CSV (*.csv)|*.csv",FileName="data_suhu_wpf.csv"};
        if(dialog.ShowDialog(this)!=true)return;
        try{File.WriteAllText(dialog.FileName,"timestamp,suhu_celsius,label,ambang_celsius,sumber\r\n");csv=dialog.FileName;logging.Content="Stop Logging";}catch(Exception ex){status.Text="CSV gagal: "+ex.Message;}
    }
    internal void SelfTest()
    {
        string path=Path.GetTempFileName();
        try{csv=path;Receive("Suhu: 39.99","simulasi");if(!status.Text.Contains("normal"))throw new Exception("Normal failed");Receive("Suhu: 40","simulasi");if(!status.Text.Contains("bahaya"))throw new Exception("Boundary failed");Receive("BAD","simulasi");var lines=File.ReadAllLines(path);if(lines.Length!=2||!lines[0].Contains(",39.99,normal,40,simulasi")||!lines[1].Contains(",40,bahaya,40,simulasi"))throw new Exception("CSV failed");}finally{csv=null;File.Delete(path);}
    }
}
