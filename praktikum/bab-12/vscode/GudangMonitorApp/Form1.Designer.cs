namespace GudangMonitorApp;
partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        lblSuhu = new Label();
        cmbPort = new ComboBox();
        btnConnect = new Button();
        btnStartLogging = new Button();
        txtLog = new TextBox();
        lblPort = new Label();
        lblStatus = new Label();
        btnRefresh = new Button();
        SuspendLayout();
        lblPort.AutoSize = true;
        lblPort.Location = new Point(24, 20);
        lblPort.Name = "lblPort";
        lblPort.Text = "Port COM";
        cmbPort.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPort.FormattingEnabled = true;
        cmbPort.Location = new Point(24, 43);
        cmbPort.Name = "cmbPort";
        cmbPort.Size = new Size(180, 28);
        cmbPort.TabIndex = 0;
        btnConnect.Location = new Point(220, 41);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(120, 32);
        btnConnect.TabIndex = 1;
        btnConnect.Text = "Hubungkan";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        btnStartLogging.Enabled = false;
        btnStartLogging.Location = new Point(356, 41);
        btnStartLogging.Name = "btnStartLogging";
        btnStartLogging.Size = new Size(130, 32);
        btnStartLogging.TabIndex = 2;
        btnStartLogging.Text = "Mulai Logging";
        btnStartLogging.UseVisualStyleBackColor = true;
        btnStartLogging.Click += btnStartLogging_Click;
        btnRefresh.Location = new Point(220, 5);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(120, 30);
        btnRefresh.Text = "Refresh COM";
        btnRefresh.Click += btnRefresh_Click;
        lblSuhu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblSuhu.Location = new Point(24, 91);
        lblSuhu.Name = "lblSuhu";
        lblSuhu.Size = new Size(230, 38);
        lblSuhu.Text = "Suhu: -- °C";
        lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblStatus.Location = new Point(260, 96);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(226, 30);
        lblStatus.Text = "Status: Menunggu";
        txtLog.Location = new Point(24, 145);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(462, 240);
        txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtLog.TabIndex = 3;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(514, 409);
        MinimumSize = new Size(530, 448);
        Controls.Add(txtLog);
        Controls.Add(lblStatus);
        Controls.Add(lblSuhu);
        Controls.Add(btnStartLogging);
        Controls.Add(btnConnect);
        Controls.Add(cmbPort);
        Controls.Add(lblPort);
        Controls.Add(btnRefresh);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gudang Monitor - Suhu ESP32 (VS Code)";
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion
    private Label lblSuhu = null!;
    private ComboBox cmbPort = null!;
    private Button btnConnect = null!;
    private Button btnStartLogging = null!;
    private TextBox txtLog = null!;
    private Label lblPort = null!;
    private Label lblStatus = null!;
    private Button btnRefresh = null!;
}
