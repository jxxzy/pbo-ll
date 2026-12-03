namespace GudangMonitorApp;
static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length == 2 && args[0] == "--self-test")
        {
            try { using var form = new Form1(); form.SelfTest(); File.WriteAllText(args[1], "PASS: Form1 threshold, parser and CSV"); return 0; }
            catch (Exception ex) { File.WriteAllText(args[1], "FAIL: " + ex); return 1; }
        }
        Application.Run(new Form1());
        return 0;
    }
}
