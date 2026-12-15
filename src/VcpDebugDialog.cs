using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DellMonitorControl
{
    internal class VcpDebugDialog : Form
    {
        private readonly MonitorInfo _monitor;
        private readonly AppConfig _config;
        private readonly Action _onConfigSaved;

        private TextBox _txtVcpCode;
        private TextBox _txtVcpVal;
        private Label _lblVcpResult;
        private TextBox _txtSwapVideoVal;
        private TextBox _txtSwapUsbVal;
        private TextBox _txtCaps;

        public VcpDebugDialog(MonitorInfo monitor, AppConfig config, Action onConfigSaved)
        {
            _monitor = monitor;
            _config = config;
            _onConfigSaved = onConfigSaved;
            InitializeUi();
            LoadMonitorDetails();
        }

        private void InitializeUi()
        {
            Text = L.T("dlg.debug.title");
            Size = new Size(560, 560);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.BgWindow;
            ForeColor = Theme.TextPrimary;
            Font = Theme.CreateFont(9f, FontStyle.Regular);

            int pad = 18;
            int w = ClientSize.Width - pad * 2;
            int y = 14;

            Label lblTitle = new Label();
            lblTitle.Text = _monitor != null ? L.F("dlg.debug.current_mon", _monitor.ModelName, _monitor.DeviceName) : L.T("dlg.debug.no_mon");
            lblTitle.Font = Theme.CreateFont(10f, FontStyle.Bold);
            lblTitle.ForeColor = Theme.AccentCyan;
            lblTitle.Location = new Point(pad, y);
            lblTitle.Size = new Size(w, 24);
            Controls.Add(lblTitle);
            y += 30;

            Label lblCapsTitle = new Label();
            lblCapsTitle.Text = L.T("dlg.debug.caps_label");
            lblCapsTitle.ForeColor = Theme.TextSecondary;
            lblCapsTitle.Location = new Point(pad, y);
            lblCapsTitle.Size = new Size(w, 20);
            Controls.Add(lblCapsTitle);
            y += 22;

            _txtCaps = new TextBox();
            _txtCaps.Multiline = true;
            _txtCaps.ReadOnly = true;
            _txtCaps.ScrollBars = ScrollBars.Vertical;
            _txtCaps.Location = new Point(pad, y);
            _txtCaps.Size = new Size(w, 200);
            _txtCaps.BackColor = Theme.BgInput;
            _txtCaps.ForeColor = Theme.TextPrimary;
            _txtCaps.BorderStyle = BorderStyle.FixedSingle;
            _txtCaps.Font = new Font("Consolas", 8.8f);
            Controls.Add(_txtCaps);
            y += 214;

            // Raw VCP Read/Write Box
            RoundedPanel pnlRaw = new RoundedPanel();
            pnlRaw.Location = new Point(pad, y);
            pnlRaw.Size = new Size(w, 108);
            Controls.Add(pnlRaw);

            Label lblRawTitle = new Label();
            lblRawTitle.Text = L.T("dlg.debug.raw_title");
            lblRawTitle.Font = Theme.CreateFont(9f, FontStyle.Bold);
            lblRawTitle.ForeColor = Theme.TextPrimary;
            lblRawTitle.Location = new Point(12, 10);
            lblRawTitle.Size = new Size(w - 24, 20);
            pnlRaw.Controls.Add(lblRawTitle);

            Label lblCode = new Label();
            lblCode.Text = L.T("dlg.debug.vcp_code");
            lblCode.ForeColor = Theme.TextSecondary;
            lblCode.Location = new Point(12, 42);
            lblCode.Size = new Size(56, 20);
            pnlRaw.Controls.Add(lblCode);

            _txtVcpCode = new TextBox();
            _txtVcpCode.Text = "0x60";
            _txtVcpCode.Location = new Point(70, 38);
            _txtVcpCode.Size = new Size(72, 24);
            _txtVcpCode.BackColor = Theme.BgInput;
            _txtVcpCode.ForeColor = Theme.TextPrimary;
            _txtVcpCode.BorderStyle = BorderStyle.FixedSingle;
            pnlRaw.Controls.Add(_txtVcpCode);

            Label lblVal = new Label();
            lblVal.Text = L.T("dlg.debug.vcp_val");
            lblVal.ForeColor = Theme.TextSecondary;
            lblVal.Location = new Point(148, 42);
            lblVal.Size = new Size(44, 20);
            pnlRaw.Controls.Add(lblVal);

            _txtVcpVal = new TextBox();
            _txtVcpVal.Text = "0x1B";
            _txtVcpVal.Location = new Point(194, 38);
            _txtVcpVal.Size = new Size(84, 24);
            _txtVcpVal.BackColor = Theme.BgInput;
            _txtVcpVal.ForeColor = Theme.TextPrimary;
            _txtVcpVal.BorderStyle = BorderStyle.FixedSingle;
            pnlRaw.Controls.Add(_txtVcpVal);

            PillButton btnRead = new PillButton();
            btnRead.Text = L.T("dlg.debug.read");
            btnRead.Location = new Point(290, 35);
            btnRead.Size = new Size(84, 30);
            btnRead.Click += OnReadVcpClick;
            pnlRaw.Controls.Add(btnRead);

            PillButton btnWrite = new PillButton();
            btnWrite.Text = L.T("dlg.debug.write");
            btnWrite.IsAccent = true;
            btnWrite.Location = new Point(384, 35);
            btnWrite.Size = new Size(96, 30);
            btnWrite.Click += OnWriteVcpClick;
            pnlRaw.Controls.Add(btnWrite);

            _lblVcpResult = new Label();
            _lblVcpResult.Text = L.T("dlg.debug.raw_warn");
            _lblVcpResult.ForeColor = Theme.TextSecondary;
            _lblVcpResult.Location = new Point(12, 76);
            _lblVcpResult.Size = new Size(w - 24, 22);
            pnlRaw.Controls.Add(_lblVcpResult);
            y += 120;

            // Swap payload config
            RoundedPanel pnlSwap = new RoundedPanel();
            pnlSwap.Location = new Point(pad, y);
            pnlSwap.Size = new Size(w, 96);
            Controls.Add(pnlSwap);

            Label lblSwapTitle = new Label();
            lblSwapTitle.Text = L.T("dlg.debug.swap_title");
            lblSwapTitle.Font = Theme.CreateFont(9f, FontStyle.Bold);
            lblSwapTitle.ForeColor = Theme.TextPrimary;
            lblSwapTitle.Location = new Point(12, 10);
            lblSwapTitle.Size = new Size(w - 24, 20);
            pnlSwap.Controls.Add(lblSwapTitle);

            Label lblSV = new Label();
            lblSV.Text = L.T("dlg.debug.swap_video");
            lblSV.ForeColor = Theme.TextSecondary;
            lblSV.Location = new Point(12, 46);
            lblSV.Size = new Size(118, 20);
            pnlSwap.Controls.Add(lblSV);

            _txtSwapVideoVal = new TextBox();
            _txtSwapVideoVal.Text = string.Format("0x{0:X4}", _config.SwapVideoValue);
            _txtSwapVideoVal.Location = new Point(132, 42);
            _txtSwapVideoVal.Size = new Size(76, 24);
            _txtSwapVideoVal.BackColor = Theme.BgInput;
            _txtSwapVideoVal.ForeColor = Theme.TextPrimary;
            _txtSwapVideoVal.BorderStyle = BorderStyle.FixedSingle;
            pnlSwap.Controls.Add(_txtSwapVideoVal);

            Label lblSU = new Label();
            lblSU.Text = L.T("dlg.debug.swap_usb");
            lblSU.ForeColor = Theme.TextSecondary;
            lblSU.Location = new Point(216, 46);
            lblSU.Size = new Size(112, 20);
            pnlSwap.Controls.Add(lblSU);

            _txtSwapUsbVal = new TextBox();
            _txtSwapUsbVal.Text = string.Format("0x{0:X4}", _config.SwapUsbValue);
            _txtSwapUsbVal.Location = new Point(330, 42);
            _txtSwapUsbVal.Size = new Size(76, 24);
            _txtSwapUsbVal.BackColor = Theme.BgInput;
            _txtSwapUsbVal.ForeColor = Theme.TextPrimary;
            _txtSwapUsbVal.BorderStyle = BorderStyle.FixedSingle;
            pnlSwap.Controls.Add(_txtSwapUsbVal);

            PillButton btnSaveSwap = new PillButton();
            btnSaveSwap.Text = L.T("dlg.preset.save");
            btnSaveSwap.Location = new Point(420, 39);
            btnSaveSwap.Size = new Size(82, 30);
            btnSaveSwap.Click += OnSaveSwapClick;
            pnlSwap.Controls.Add(btnSaveSwap);
            y += 108;

            PillButton btnClose = new PillButton();
            btnClose.Text = L.T("dlg.debug.close");
            btnClose.Location = new Point(pad + w - 90, y);
            btnClose.Size = new Size(90, 32);
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DarkTitleBar.Apply(Handle);
        }

        private void LoadMonitorDetails()
        {
            if (_monitor == null)
            {
                _txtCaps.Text = L.T("dlg.debug.no_mon_detail");
                return;
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("Model: {0} | Desc: {1}", _monitor.ModelName, _monitor.Description));
            sb.AppendLine(string.Format("Resolution: {0}x{1} | DDC/CI: {2}", _monitor.Width, _monitor.Height, _monitor.DdcSupported ? "OK" : "Unavailable"));
            sb.AppendLine(string.Format("0x60 (Main Input): {0}", FormatRaw(_monitor.RawMainInput)));
            sb.AppendLine(string.Format("0xE9 (PBP/PIP):    {0}", FormatRaw(_monitor.RawPbpMode)));
            sb.AppendLine(string.Format("0xE8 (Sub Input):  {0}", FormatRaw(_monitor.RawSubInput)));
            sb.AppendLine(string.Format("0xE5 (Swap Video): {0}", FormatRaw(_monitor.RawE5)));
            sb.AppendLine(string.Format("0xE7 (Swap USB):   {0}", FormatRaw(_monitor.RawE7)));
            sb.AppendLine("--- Raw CAPS ---");
            sb.AppendLine(string.IsNullOrEmpty(_monitor.RawCapabilities) ? L.T("dlg.debug.raw_empty") : _monitor.RawCapabilities);
            _txtCaps.Text = sb.ToString();
        }

        private static string FormatRaw(uint? val)
        {
            if (!val.HasValue) return L.T("dlg.debug.raw_unavail");
            return string.Format("0x{0:X} (low byte 0x{1:X2})", val.Value, val.Value & 0xFF);
        }

        private void OnReadVcpClick(object sender, EventArgs e)
        {
            if (_monitor == null) return;
            byte code;
            if (!VcpDefinitions.TryParseByteHexOrDec(_txtVcpCode.Text, out code))
            {
                _lblVcpResult.ForeColor = Theme.AccentError;
                _lblVcpResult.Text = L.T("dlg.debug.bad_code");
                return;
            }
            uint cur, max;
            if (DdcController.GetRawVcp(_monitor, code, out cur, out max))
            {
                _lblVcpResult.ForeColor = Theme.AccentSuccess;
                _lblVcpResult.Text = L.F("dlg.debug.read_ok", code, cur, max);
            }
            else
            {
                _lblVcpResult.ForeColor = Theme.AccentError;
                _lblVcpResult.Text = L.F("dlg.debug.read_fail", code);
            }
        }

        private void OnWriteVcpClick(object sender, EventArgs e)
        {
            if (_monitor == null) return;
            byte code;
            uint val;
            if (!VcpDefinitions.TryParseByteHexOrDec(_txtVcpCode.Text, out code))
            {
                _lblVcpResult.ForeColor = Theme.AccentError;
                _lblVcpResult.Text = L.T("dlg.debug.bad_code");
                return;
            }
            if (!VcpDefinitions.TryParseUIntHexOrDec(_txtVcpVal.Text, out val))
            {
                _lblVcpResult.ForeColor = Theme.AccentError;
                _lblVcpResult.Text = L.T("dlg.debug.bad_val");
                return;
            }
            if (DdcController.SetRawVcp(_monitor, code, val))
            {
                _lblVcpResult.ForeColor = Theme.AccentSuccess;
                _lblVcpResult.Text = L.F("dlg.debug.write_ok", code, val);
            }
            else
            {
                _lblVcpResult.ForeColor = Theme.AccentError;
                _lblVcpResult.Text = L.F("dlg.debug.write_fail", code, val);
            }
        }

        private void OnSaveSwapClick(object sender, EventArgs e)
        {
            uint sv, su;
            if (!VcpDefinitions.TryParseUIntHexOrDec(_txtSwapVideoVal.Text, out sv) ||
                !VcpDefinitions.TryParseUIntHexOrDec(_txtSwapUsbVal.Text, out su))
            {
                MessageBox.Show(this, L.T("dlg.debug.swap_bad"), L.T("dlg.debug.swap_bad_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _config.SwapVideoValue = sv;
            _config.SwapUsbValue = su;
            ConfigManager.Save(_config);
            if (_onConfigSaved != null) _onConfigSaved();
            _lblVcpResult.ForeColor = Theme.AccentSuccess;
            _lblVcpResult.Text = L.F("dlg.debug.swap_saved", sv, su);
        }
    }
}
