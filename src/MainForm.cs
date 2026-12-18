using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace DellMonitorControl
{
    internal class MainForm : Form
    {
        private class LangChoice
        {
            public string Code;
            public string Label;

            public LangChoice(string code, string label)
            {
                Code = code;
                Label = label;
            }

            public override string ToString()
            {
                return Label;
            }
        }

        private readonly bool _startMinimized;
        private readonly uint _showExistingMsg;
        private AppConfig _config;
        private List<MonitorInfo> _monitors;
        private List<DisplayOutputInfo> _displayOutputs;
        private int _selectedMonitorIndex;
        private bool _isBusy;
        private bool _allowRealExit;

        private HotkeyManager _hotkeyManager;
        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;
        private Icon _appIcon;
        private System.Windows.Forms.Timer _displayChangeTimer;

        // UI Controls
        private Label _lblHeaderMonitor;
        private ComboBox _cmbMonitor;
        private PillButton _btnRefresh;
        private PillButton _btnDebug;

        private Panel _scrollContainer;
        private FlowLayoutPanel _cardStack;

        private RoundedPanel _cardMainInput;
        private Label _lblMainTitle;
        private FlowLayoutPanel _flowMainInputs;
        private Label _lblMainHint;

        private RoundedPanel _cardPbp;
        private Label _lblPbpTitle;
        private FlowLayoutPanel _flowPbpModes;
        private FlowLayoutPanel _flowPbpActions;
        private Label _lblPbpHint;

        private RoundedPanel _cardSubInput;
        private Label _lblSubTitle;
        private FlowLayoutPanel _flowSubInputs;
        private Label _lblSubHint;

        private RoundedPanel _cardOutputs;
        private Label _lblOutputsTitle;
        private PillButton _btnReconnectAll;
        private Panel _outputListPanel;

        private RoundedPanel _cardPresets;
        private Label _lblPresetsTitle;
        private PillButton _btnAddPreset;
        private Panel _presetListPanel;

        private CheckBox _chkMinimizeToTray;
        private CheckBox _chkAutoStart;
        private Label _lblLang;
        private ComboBox _cmbLang;
        private Label _lblStatus;

        public MainForm(bool startMinimized, uint showExistingMsg, string langOverride)
        {
            _startMinimized = startMinimized;
            _showExistingMsg = showExistingMsg;
            _monitors = new List<MonitorInfo>();
            _displayOutputs = new List<DisplayOutputInfo>();
            _config = ConfigManager.Load();

            if (!string.IsNullOrWhiteSpace(langOverride))
            {
                L.SetLanguage(langOverride);
            }
            else
            {
                L.SetLanguage(_config.Language);
            }

            InitializeUi();
            InitializeTray();
            InitializeDisplayTimer();
            ApplyLocalization();
        }

        private void InitializeUi()
        {
            Text = L.T("app.title");
            Size = new Size(600, 770);
            MinimumSize = new Size(540, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.BgWindow;
            ForeColor = Theme.TextPrimary;
            Font = Theme.CreateFont(9.2f, FontStyle.Regular);

            _appIcon = IconGenerator.CreateMonitorIcon();
            Icon = _appIcon;

            // Header bar
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 64;
            header.Padding = new Padding(16, 12, 16, 8);
            header.BackColor = Theme.BgWindow;
            Controls.Add(header);

            _lblHeaderMonitor = new Label();
            _lblHeaderMonitor.Text = L.T("header.monitor");
            _lblHeaderMonitor.Font = Theme.CreateFont(10.5f, FontStyle.Bold);
            _lblHeaderMonitor.ForeColor = Theme.TextPrimary;
            _lblHeaderMonitor.Location = new Point(16, 20);
            _lblHeaderMonitor.Size = new Size(66, 24);
            header.Controls.Add(_lblHeaderMonitor);

            _cmbMonitor = new ComboBox();
            _cmbMonitor.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMonitor.FlatStyle = FlatStyle.Flat;
            _cmbMonitor.BackColor = Theme.BgCard;
            _cmbMonitor.ForeColor = Theme.TextPrimary;
            _cmbMonitor.Font = Theme.CreateFont(9.5f, FontStyle.Regular);
            _cmbMonitor.Location = new Point(84, 17);
            _cmbMonitor.Size = new Size(300, 28);
            _cmbMonitor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _cmbMonitor.SelectedIndexChanged += OnMonitorSelectionChanged;
            header.Controls.Add(_cmbMonitor);

            _btnRefresh = new PillButton();
            _btnRefresh.Text = L.T("header.refresh");
            _btnRefresh.Size = new Size(76, 32);
            _btnRefresh.Location = new Point(394, 15);
            _btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnRefresh.Click += delegate { RefreshMonitorsAsync(true); };
            header.Controls.Add(_btnRefresh);

            _btnDebug = new PillButton();
            _btnDebug.Text = L.T("header.debug");
            _btnDebug.Size = new Size(92, 32);
            _btnDebug.Location = new Point(478, 15);
            _btnDebug.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnDebug.Click += OnOpenDebugClick;
            header.Controls.Add(_btnDebug);

            // Footer bar
            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = 64;
            footer.BackColor = Color.FromArgb(18, 20, 25);
            footer.Padding = new Padding(16, 6, 16, 6);
            Controls.Add(footer);

            _chkMinimizeToTray = new CheckBox();
            _chkMinimizeToTray.Text = L.T("footer.minimize_tray");
            _chkMinimizeToTray.Checked = _config.MinimizeToTray;
            _chkMinimizeToTray.ForeColor = Theme.TextSecondary;
            _chkMinimizeToTray.AutoSize = true;
            _chkMinimizeToTray.Location = new Point(16, 10);
            _chkMinimizeToTray.CheckedChanged += delegate
            {
                _config.MinimizeToTray = _chkMinimizeToTray.Checked;
                ConfigManager.Save(_config);
            };
            footer.Controls.Add(_chkMinimizeToTray);

            _chkAutoStart = new CheckBox();
            _chkAutoStart.Text = L.T("footer.autostart");
            _chkAutoStart.Checked = ConfigManager.GetAutoStart();
            _chkAutoStart.ForeColor = Theme.TextSecondary;
            _chkAutoStart.AutoSize = true;
            _chkAutoStart.Location = new Point(210, 10);
            _chkAutoStart.CheckedChanged += delegate
            {
                if (!ConfigManager.SetAutoStart(_chkAutoStart.Checked))
                {
                    SetStatus(L.T("status.autostart_failed"), true);
                }
            };
            footer.Controls.Add(_chkAutoStart);

            _lblLang = new Label();
            _lblLang.Text = L.T("footer.lang");
            _lblLang.ForeColor = Theme.TextSecondary;
            _lblLang.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
            _lblLang.TextAlign = ContentAlignment.MiddleRight;
            _lblLang.Location = new Point(406, 9);
            _lblLang.Size = new Size(56, 22);
            _lblLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            footer.Controls.Add(_lblLang);

            _cmbLang = new ComboBox();
            _cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbLang.FlatStyle = FlatStyle.Flat;
            _cmbLang.BackColor = Theme.BgCard;
            _cmbLang.ForeColor = Theme.TextPrimary;
            _cmbLang.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
            _cmbLang.Location = new Point(466, 7);
            _cmbLang.Size = new Size(104, 24);
            _cmbLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _cmbLang.Items.Add(new LangChoice(L.LangZhCN, "简体中文"));
            _cmbLang.Items.Add(new LangChoice(L.LangZhTW, "繁體中文"));
            _cmbLang.Items.Add(new LangChoice(L.LangEn, "English"));
            SelectCurrentLanguageInCombo();
            _cmbLang.SelectedIndexChanged += OnLanguageChanged;
            footer.Controls.Add(_cmbLang);

            _lblStatus = new Label();
            _lblStatus.Text = L.T("status.scanning");
            _lblStatus.ForeColor = Theme.TextSecondary;
            _lblStatus.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
            _lblStatus.Location = new Point(16, 37);
            _lblStatus.Size = new Size(554, 20);
            _lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            footer.Controls.Add(_lblStatus);

            // Scrollable card body
            _scrollContainer = new Panel();
            _scrollContainer.Dock = DockStyle.Fill;
            _scrollContainer.AutoScroll = true;
            _scrollContainer.BackColor = Theme.BgWindow;
            _scrollContainer.Padding = new Padding(16, 2, 16, 12);
            Controls.Add(_scrollContainer);
            _scrollContainer.BringToFront();

            _cardStack = new FlowLayoutPanel();
            _cardStack.FlowDirection = FlowDirection.TopDown;
            _cardStack.WrapContents = false;
            _cardStack.AutoSize = true;
            _cardStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _cardStack.BackColor = Theme.BgWindow;
            _cardStack.Location = new Point(16, 2);
            _scrollContainer.Controls.Add(_cardStack);

            _scrollContainer.Resize += delegate { ResizeCards(); };

            BuildMainInputCard();
            BuildPbpCard();
            BuildSubInputCard();
            BuildDisplayOutputsCard();
            BuildPresetsCard();
        }

        private void SelectCurrentLanguageInCombo()
        {
            string cur = L.CurrentLanguage;
            for (int i = 0; i < _cmbLang.Items.Count; i++)
            {
                LangChoice choice = _cmbLang.Items[i] as LangChoice;
                if (choice != null && string.Equals(choice.Code, cur, StringComparison.OrdinalIgnoreCase))
                {
                    _cmbLang.SelectedIndex = i;
                    return;
                }
            }
            if (_cmbLang.Items.Count > 0) _cmbLang.SelectedIndex = 0;
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            LangChoice choice = _cmbLang.SelectedItem as LangChoice;
            if (choice == null) return;
            if (string.Equals(choice.Code, L.CurrentLanguage, StringComparison.OrdinalIgnoreCase)) return;

            L.SetLanguage(choice.Code);
            _config.Language = choice.Code;
            ConfigManager.Save(_config);
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            Text = L.T("app.title");
            _lblHeaderMonitor.Text = L.T("header.monitor");
            _btnRefresh.Text = L.T("header.refresh");
            _btnDebug.Text = L.T("header.debug");

            _lblMainTitle.Text = L.T("card.main_input");
            _lblPbpTitle.Text = L.T("card.pbp");
            _lblSubTitle.Text = L.T("card.sub_input");
            _lblOutputsTitle.Text = L.T("card.outputs");
            _btnReconnectAll.Text = L.T("output.reconnect_all");
            _lblPresetsTitle.Text = L.T("card.presets");
            _btnAddPreset.Text = L.T("card.add_preset");

            _chkMinimizeToTray.Text = L.T("footer.minimize_tray");
            _chkAutoStart.Text = L.T("footer.autostart");
            _chkAutoStart.Location = new Point(_chkMinimizeToTray.Right + 14, 10);
            _lblLang.Text = L.T("footer.lang");

            if (_trayIcon != null)
            {
                _trayIcon.Text = L.T("app.title");
            }

            if (_monitors.Count > 0)
            {
                MonitorInfo cur = GetCurrentMonitor();
                PopulateMonitorCombo(cur != null ? cur.DeviceName : string.Empty, cur != null ? cur.ModelName : string.Empty);
                RenderSelectedMonitor();
                RenderDisplayOutputs();
                RenderPresets();
                RebuildTrayMenu();
                if (!_isBusy)
                {
                    SetStatus(L.F("status.ready_count", _monitors.Count), false);
                }
            }
            else
            {
                RenderDisplayOutputs();
                RenderPresets();
                RebuildTrayMenu();
            }
        }

        private void BuildMainInputCard()
        {
            _cardMainInput = CreateCard(L.T("card.main_input"), out _lblMainTitle, out _lblMainHint);
            _flowMainInputs = new FlowLayoutPanel();
            _flowMainInputs.Location = new Point(14, 42);
            _flowMainInputs.Size = new Size(510, 48);
            _flowMainInputs.AutoSize = true;
            _flowMainInputs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _flowMainInputs.BackColor = Theme.BgCard;
            _cardMainInput.Controls.Add(_flowMainInputs);
            _cardStack.Controls.Add(_cardMainInput);
        }

        private void BuildPbpCard()
        {
            _cardPbp = CreateCard(L.T("card.pbp"), out _lblPbpTitle, out _lblPbpHint);
            _flowPbpModes = new FlowLayoutPanel();
            _flowPbpModes.Location = new Point(14, 42);
            _flowPbpModes.Size = new Size(510, 48);
            _flowPbpModes.AutoSize = true;
            _flowPbpModes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _flowPbpModes.BackColor = Theme.BgCard;
            _cardPbp.Controls.Add(_flowPbpModes);

            _flowPbpActions = new FlowLayoutPanel();
            _flowPbpActions.Location = new Point(14, 96);
            _flowPbpActions.Size = new Size(510, 44);
            _flowPbpActions.AutoSize = true;
            _flowPbpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _flowPbpActions.BackColor = Theme.BgCard;
            _cardPbp.Controls.Add(_flowPbpActions);

            _cardStack.Controls.Add(_cardPbp);
        }

        private void BuildSubInputCard()
        {
            _cardSubInput = CreateCard(L.T("card.sub_input"), out _lblSubTitle, out _lblSubHint);
            _flowSubInputs = new FlowLayoutPanel();
            _flowSubInputs.Location = new Point(14, 42);
            _flowSubInputs.Size = new Size(510, 48);
            _flowSubInputs.AutoSize = true;
            _flowSubInputs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _flowSubInputs.BackColor = Theme.BgCard;
            _cardSubInput.Controls.Add(_flowSubInputs);
            _cardStack.Controls.Add(_cardSubInput);
        }

        private void BuildDisplayOutputsCard()
        {
            Label dummy;
            _cardOutputs = CreateCard(L.T("card.outputs"), out _lblOutputsTitle, out dummy);
            _lblOutputsTitle.Width = 370;
            dummy.Visible = false;

            _btnReconnectAll = new PillButton();
            _btnReconnectAll.Text = L.T("output.reconnect_all");
            _btnReconnectAll.IsAccent = true;
            _btnReconnectAll.Size = new Size(108, 28);
            _btnReconnectAll.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
            _btnReconnectAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnReconnectAll.Location = new Point(_cardOutputs.Width - 122, 10);
            _btnReconnectAll.Visible = false;
            _btnReconnectAll.Click += delegate { RunDisplayOutputCommand(L.T("output.act_reconnect_all"), delegate(out string err) { return DisplayOutputController.ReconnectAll(out err); }); };
            _cardOutputs.Controls.Add(_btnReconnectAll);

            _outputListPanel = new Panel();
            _outputListPanel.Location = new Point(14, 44);
            _outputListPanel.Size = new Size(510, 44);
            _outputListPanel.BackColor = Theme.BgCard;
            _cardOutputs.Controls.Add(_outputListPanel);

            _cardStack.Controls.Add(_cardOutputs);
        }

        private void BuildPresetsCard()
        {
            Label dummy;
            _cardPresets = CreateCard(L.T("card.presets"), out _lblPresetsTitle, out dummy);
            dummy.Visible = false;

            _btnAddPreset = new PillButton();
            _btnAddPreset.Text = L.T("card.add_preset");
            _btnAddPreset.Size = new Size(140, 28);
            _btnAddPreset.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
            _btnAddPreset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnAddPreset.Location = new Point(_cardPresets.Width - 154, 10);
            _btnAddPreset.Click += OnAddCurrentPresetClick;
            _cardPresets.Controls.Add(_btnAddPreset);

            _presetListPanel = new Panel();
            _presetListPanel.Location = new Point(14, 44);
            _presetListPanel.Size = new Size(510, 60);
            _presetListPanel.BackColor = Theme.BgCard;
            _cardPresets.Controls.Add(_presetListPanel);

            _cardStack.Controls.Add(_cardPresets);
        }

        private RoundedPanel CreateCard(string title, out Label titleLabel, out Label rightHint)
        {
            RoundedPanel card = new RoundedPanel();
            card.Size = new Size(540, 120);
            card.Margin = new Padding(0, 0, 0, 12);

            titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = Theme.CreateFont(9.5f, FontStyle.Bold);
            titleLabel.ForeColor = Theme.TextPrimary;
            titleLabel.Location = new Point(14, 13);
            titleLabel.Size = new Size(270, 22);
            card.Controls.Add(titleLabel);

            rightHint = new Label();
            rightHint.Text = string.Empty;
            rightHint.Font = Theme.CreateFont(8.3f, FontStyle.Regular);
            rightHint.ForeColor = Theme.TextSecondary;
            rightHint.TextAlign = ContentAlignment.MiddleRight;
            rightHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rightHint.Location = new Point(288, 13);
            rightHint.Size = new Size(238, 22);
            card.Controls.Add(rightHint);

            return card;
        }

        private void InitializeTray()
        {
            _trayMenu = new ContextMenuStrip();
            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _appIcon;
            _trayIcon.Text = L.T("app.title");
            _trayIcon.Visible = true;
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.DoubleClick += delegate { RestoreFromTray(); };
        }

        private void InitializeDisplayTimer()
        {
            _displayChangeTimer = new System.Windows.Forms.Timer();
            _displayChangeTimer.Interval = 1200;
            _displayChangeTimer.Tick += delegate
            {
                _displayChangeTimer.Stop();
                if (!_isBusy)
                {
                    RefreshMonitorsAsync(false);
                }
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DarkTitleBar.Apply(Handle);
            _hotkeyManager = new HotkeyManager(Handle);
            RegisterConfiguredHotkeys();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ResizeCards();
            RefreshMonitorsAsync(true);
            if (_startMinimized)
            {
                BeginInvoke(new Action(delegate
                {
                    Hide();
                    ShowInTaskbar = false;
                }));
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_allowRealExit && e.CloseReason == CloseReason.UserClosing && _config.MinimizeToTray)
            {
                e.Cancel = true;
                Hide();
                ShowInTaskbar = false;
                return;
            }
            if (_hotkeyManager != null)
            {
                _hotkeyManager.Dispose();
                _hotkeyManager = null;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            base.OnFormClosing(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY && _hotkeyManager != null)
            {
                int id = m.WParam.ToInt32();
                PresetItem preset;
                if (_hotkeyManager.TryGetPreset(id, out preset))
                {
                    ApplyPresetAsync(preset);
                }
            }
            else if (m.Msg == NativeMethods.WM_DISPLAYCHANGE && _displayChangeTimer != null)
            {
                _displayChangeTimer.Stop();
                _displayChangeTimer.Start();
            }
            else if (_showExistingMsg != 0 && m.Msg == (int)_showExistingMsg)
            {
                RestoreFromTray();
            }
            base.WndProc(ref m);
        }

        private void RestoreFromTray()
        {
            ShowInTaskbar = true;
            if (!Visible) Show();
            if (WindowState == FormWindowState.Minimized)
            {
                NativeMethods.ShowWindow(Handle, NativeMethods.SW_RESTORE);
            }
            else
            {
                NativeMethods.ShowWindow(Handle, NativeMethods.SW_SHOW);
            }
            Activate();
            NativeMethods.SetForegroundWindow(Handle);
        }

        private MonitorInfo GetCurrentMonitor()
        {
            if (_monitors == null || _monitors.Count == 0) return null;
            if (_selectedMonitorIndex < 0 || _selectedMonitorIndex >= _monitors.Count)
            {
                _selectedMonitorIndex = 0;
            }
            return _monitors[_selectedMonitorIndex];
        }

        private void OnMonitorSelectionChanged(object sender, EventArgs e)
        {
            if (_cmbMonitor.SelectedIndex >= 0 && _cmbMonitor.SelectedIndex < _monitors.Count)
            {
                _selectedMonitorIndex = _cmbMonitor.SelectedIndex;
                RenderSelectedMonitor();
            }
        }

        private void RefreshMonitorsAsync(bool fullRescan)
        {
            if (_isBusy) return;
            SetBusy(true, fullRescan ? L.T("status.scanning_caps") : L.T("status.refreshing"));

            string prevModel = GetCurrentMonitor() != null ? GetCurrentMonitor().ModelName : string.Empty;
            string prevDevice = GetCurrentMonitor() != null ? GetCurrentMonitor().DeviceName : string.Empty;

            ThreadPool.QueueUserWorkItem(delegate
            {
                List<MonitorInfo> scanned = null;
                List<DisplayOutputInfo> outputs = null;
                string err = null;
                try
                {
                    if (fullRescan || _monitors.Count == 0)
                    {
                        scanned = DdcController.ScanMonitors();
                    }
                    else
                    {
                        for (int i = 0; i < _monitors.Count; i++)
                        {
                            DdcController.RefreshMonitorState(_monitors[i]);
                        }
                        scanned = _monitors;
                    }
                    outputs = DisplayOutputController.ScanDisplayOutputs();
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                SafeInvoke(delegate
                {
                    SetBusy(false, null);
                    if (err != null)
                    {
                        SetStatus(L.F("status.scan_failed", err), true);
                        return;
                    }

                    _monitors = scanned ?? new List<MonitorInfo>();
                    _displayOutputs = outputs ?? new List<DisplayOutputInfo>();
                    PopulateMonitorCombo(prevDevice, prevModel);
                    RenderSelectedMonitor();
                    RenderDisplayOutputs();
                    RenderPresets();
                    RebuildTrayMenu();

                    if (_monitors.Count == 0)
                    {
                        SetStatus(L.T("status.no_ddc_monitor"), true);
                    }
                    else
                    {
                        SetStatus(L.F("status.ready_count", _monitors.Count), false);
                    }
                });
            });
        }

        private void PopulateMonitorCombo(string prevDevice, string prevModel)
        {
            _cmbMonitor.SelectedIndexChanged -= OnMonitorSelectionChanged;
            _cmbMonitor.Items.Clear();

            int bestIdx = -1;
            int pbpIdx = -1;
            for (int i = 0; i < _monitors.Count; i++)
            {
                MonitorInfo m = _monitors[i];
                _cmbMonitor.Items.Add(m.DisplayName);
                if (!string.IsNullOrEmpty(prevDevice) && string.Equals(m.DeviceName, prevDevice, StringComparison.OrdinalIgnoreCase))
                {
                    bestIdx = i;
                }
                else if (bestIdx < 0 && !string.IsNullOrEmpty(prevModel) && string.Equals(m.ModelName, prevModel, StringComparison.OrdinalIgnoreCase))
                {
                    bestIdx = i;
                }
                if (pbpIdx < 0 && m.SupportedPbpModes.Count > 0)
                {
                    pbpIdx = i;
                }
            }

            if (bestIdx < 0)
            {
                bestIdx = pbpIdx >= 0 ? pbpIdx : 0;
            }
            if (_cmbMonitor.Items.Count > 0)
            {
                _selectedMonitorIndex = bestIdx;
                _cmbMonitor.SelectedIndex = bestIdx;
            }
            _cmbMonitor.SelectedIndexChanged += OnMonitorSelectionChanged;
        }

        private void RenderSelectedMonitor()
        {
            MonitorInfo mon = GetCurrentMonitor();

            _flowMainInputs.Controls.Clear();
            _flowPbpModes.Controls.Clear();
            _flowPbpActions.Controls.Clear();
            _flowSubInputs.Controls.Clear();

            if (mon == null)
            {
                _lblMainHint.Text = L.T("hint.no_monitor");
                _lblPbpHint.Text = string.Empty;
                _lblSubHint.Text = string.Empty;
                ResizeCards();
                return;
            }

            // Card 1: Main input
            _lblMainHint.Text = mon.CurrentMainInput.HasValue
                ? L.F("hint.current", VcpDefinitions.GetInputName(mon.CurrentMainInput.Value))
                : (mon.DdcSupported ? L.T("hint.unread") : L.T("hint.ddc_no_resp"));

            for (int i = 0; i < mon.SupportedInputs.Count; i++)
            {
                byte code = mon.SupportedInputs[i];
                PillButton btn = new PillButton();
                btn.Text = VcpDefinitions.GetInputName(code);
                btn.SubText = string.Format("0x{0:X2}", code);
                btn.Size = new Size(122, 44);
                btn.IsSelected = mon.CurrentMainInput.HasValue && mon.CurrentMainInput.Value == code;
                byte captured = code;
                btn.Click += delegate { RunMonitorCommand(mon, L.F("action.switch_main", VcpDefinitions.GetInputName(captured)), delegate { return DdcController.SetMainInput(mon, captured); }); };
                _flowMainInputs.Controls.Add(btn);
            }

            // Card 2: PBP / PIP
            if (mon.SupportedPbpModes.Count == 0 && !mon.SupportsSwapVideo && !mon.SupportsSwapUsb)
            {
                _lblPbpHint.Text = L.T("hint.unsupported");
                Label emptyLbl = new Label();
                emptyLbl.Text = L.T("hint.pbp_unsupported_msg");
                emptyLbl.ForeColor = Theme.TextMuted;
                emptyLbl.Size = new Size(490, 32);
                _flowPbpModes.Controls.Add(emptyLbl);
                _flowPbpActions.Visible = false;
            }
            else
            {
                _lblPbpHint.Text = mon.CurrentPbpMode.HasValue
                    ? L.F("hint.current", VcpDefinitions.GetPbpModeName(mon.CurrentPbpMode.Value))
                    : string.Empty;

                for (int i = 0; i < mon.SupportedPbpModes.Count; i++)
                {
                    byte mode = mon.SupportedPbpModes[i];
                    PillButton btn = new PillButton();
                    btn.Text = VcpDefinitions.GetPbpModeName(mode);
                    btn.SubText = string.Format("0x{0:X2}", mode);
                    btn.Size = new Size(138, 44);
                    btn.IsSelected = mon.CurrentPbpMode.HasValue && mon.CurrentPbpMode.Value == mode;
                    byte captured = mode;
                    btn.Click += delegate { RunMonitorCommand(mon, L.F("action.switch_pbp", VcpDefinitions.GetPbpModeName(captured)), delegate { return DdcController.SetPbpMode(mon, captured); }); };
                    _flowPbpModes.Controls.Add(btn);
                }

                _flowPbpActions.Visible = true;
                if (mon.SupportsSwapVideo)
                {
                    PillButton btnSwapVid = new PillButton();
                    btnSwapVid.Text = L.T("action.swap_video");
                    btnSwapVid.Size = new Size(134, 34);
                    btnSwapVid.Click += delegate { RunMonitorCommand(mon, L.T("action.swap_video"), delegate { return DdcController.SwapVideo(mon, _config.SwapVideoValue); }); };
                    _flowPbpActions.Controls.Add(btnSwapVid);
                }
                if (mon.SupportsSwapUsb)
                {
                    PillButton btnSwapUsb = new PillButton();
                    btnSwapUsb.Text = L.T("action.swap_usb");
                    btnSwapUsb.Size = new Size(134, 34);
                    btnSwapUsb.Click += delegate { RunMonitorCommand(mon, L.T("action.swap_usb"), delegate { return DdcController.SwapUsb(mon, _config.SwapUsbValue); }); };
                    _flowPbpActions.Controls.Add(btnSwapUsb);
                }
                if (mon.SupportsPipSizeToggle)
                {
                    PillButton btnPipSize = new PillButton();
                    btnPipSize.Text = L.T("action.pip_size");
                    btnPipSize.Size = new Size(124, 34);
                    btnPipSize.Click += delegate { RunMonitorCommand(mon, L.T("action.pip_size"), delegate { return DdcController.SetPbpMode(mon, VcpDefinitions.PBP_ACTION_PIP_SIZE); }); };
                    _flowPbpActions.Controls.Add(btnPipSize);
                }
                if (mon.SupportsPipPositionCycle)
                {
                    PillButton btnPipPos = new PillButton();
                    btnPipPos.Text = L.T("action.pip_pos");
                    btnPipPos.Size = new Size(130, 34);
                    btnPipPos.Click += delegate { RunMonitorCommand(mon, L.T("action.pip_pos"), delegate { return DdcController.SetPbpMode(mon, VcpDefinitions.PBP_ACTION_PIP_POSITION); }); };
                    _flowPbpActions.Controls.Add(btnPipPos);
                }
            }

            // Card 3: Sub Input
            if (!mon.SupportsSubInput)
            {
                _cardSubInput.Visible = false;
            }
            else
            {
                _cardSubInput.Visible = true;
                bool pbpActive = !mon.CurrentPbpMode.HasValue || mon.CurrentPbpMode.Value != 0x00;
                if (mon.CurrentSubInput.HasValue)
                {
                    _lblSubHint.Text = pbpActive
                        ? L.F("hint.current", VcpDefinitions.GetInputName(mon.CurrentSubInput.Value))
                        : L.F("hint.current_single", VcpDefinitions.GetInputName(mon.CurrentSubInput.Value));
                }
                else
                {
                    _lblSubHint.Text = string.Empty;
                }

                for (int i = 0; i < mon.SupportedInputs.Count; i++)
                {
                    byte code = mon.SupportedInputs[i];
                    PillButton btn = new PillButton();
                    btn.Text = VcpDefinitions.GetInputName(code);
                    btn.SubText = string.Format("0x{0:X2}", code);
                    btn.Size = new Size(122, 44);
                    btn.IsSelected = mon.CurrentSubInput.HasValue && mon.CurrentSubInput.Value == code;
                    byte captured = code;
                    btn.Click += delegate { RunMonitorCommand(mon, L.F("action.switch_sub", VcpDefinitions.GetInputName(captured)), delegate { return DdcController.SetSubInput(mon, captured); }); };
                    _flowSubInputs.Controls.Add(btn);
                }
            }

            ResizeCards();
        }

        private delegate bool DisplayOutputAction(out string errorMsg);

        private void RunDisplayOutputCommand(string actionDesc, DisplayOutputAction action)
        {
            if (_isBusy) return;
            SetBusy(true, L.F("status.executing", actionDesc));

            ThreadPool.QueueUserWorkItem(delegate
            {
                bool ok = false;
                string errMsg = null;
                try
                {
                    ok = action(out errMsg);
                    Thread.Sleep(600);
                }
                catch (Exception ex)
                {
                    errMsg = ex.Message;
                }

                List<MonitorInfo> newMonitors = null;
                List<DisplayOutputInfo> newOutputs = null;
                try
                {
                    newMonitors = DdcController.ScanMonitors();
                    newOutputs = DisplayOutputController.ScanDisplayOutputs();
                }
                catch
                {
                }

                SafeInvoke(delegate
                {
                    SetBusy(false, null);
                    if (newMonitors != null)
                    {
                        MonitorInfo cur = GetCurrentMonitor();
                        string pd = cur != null ? cur.DeviceName : string.Empty;
                        string pm = cur != null ? cur.ModelName : string.Empty;
                        _monitors = newMonitors;
                        PopulateMonitorCombo(pd, pm);
                        RenderSelectedMonitor();
                    }
                    if (newOutputs != null)
                    {
                        _displayOutputs = newOutputs;
                        RenderDisplayOutputs();
                    }
                    RebuildTrayMenu();

                    if (ok)
                    {
                        SetStatus(L.F("status.done", actionDesc), false);
                    }
                    else
                    {
                        SetStatus(L.F("status.error", actionDesc, string.IsNullOrEmpty(errMsg) ? "Failed" : errMsg), true);
                    }
                });
            });
        }

        private void RenderDisplayOutputs()
        {
            if (_outputListPanel == null) return;
            _outputListPanel.Controls.Clear();
            int w = _outputListPanel.Width;

            if (_displayOutputs == null || _displayOutputs.Count == 0)
            {
                _btnReconnectAll.Visible = false;
                Label empty = new Label();
                empty.Text = L.T("output.empty");
                empty.ForeColor = Theme.TextMuted;
                empty.Location = new Point(0, 6);
                empty.Size = new Size(w, 26);
                _outputListPanel.Controls.Add(empty);
                _outputListPanel.Height = 36;
                ResizeCards();
                return;
            }

            int activeCount = 0;
            bool hasDisconnected = false;
            for (int i = 0; i < _displayOutputs.Count; i++)
            {
                if (_displayOutputs[i].IsActive) activeCount++;
                else hasDisconnected = true;
            }
            _btnReconnectAll.Visible = hasDisconnected;

            int y = 0;
            for (int i = 0; i < _displayOutputs.Count; i++)
            {
                DisplayOutputInfo output = _displayOutputs[i];
                Panel row = new Panel();
                row.Location = new Point(0, y);
                row.Size = new Size(w, 44);
                row.BackColor = Color.FromArgb(26, 29, 36);
                row.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                Label lblState = new Label();
                lblState.Text = output.IsActive ? L.T("output.active") : L.T("output.disconnected");
                lblState.Font = Theme.CreateFont(8.2f, FontStyle.Bold);
                lblState.ForeColor = output.IsActive ? Theme.AccentSuccess : Theme.AccentWarning;
                lblState.Location = new Point(10, 12);
                lblState.Size = new Size(92, 20);
                row.Controls.Add(lblState);

                string sub = string.IsNullOrEmpty(output.GdiDeviceName)
                    ? output.PortTypeName
                    : string.Format("{0} · {1}", output.PortTypeName, output.GdiDeviceName);

                Label lblName = new Label();
                lblName.Text = !string.IsNullOrEmpty(output.FriendlyName) ? output.FriendlyName : output.DisplayLabel;
                lblName.Font = Theme.CreateFont(9.2f, FontStyle.Bold);
                lblName.ForeColor = output.IsActive ? Theme.TextPrimary : Theme.TextSecondary;
                lblName.Location = new Point(106, 4);
                lblName.Size = new Size(Math.Max(140, w - 220), 20);
                lblName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                row.Controls.Add(lblName);

                Label lblMeta = new Label();
                lblMeta.Text = (output.IsActive && activeCount <= 1) ? string.Format("{0} · {1}", sub, L.T("output.single_hint")) : sub;
                lblMeta.Font = Theme.CreateFont(8f, FontStyle.Regular);
                lblMeta.ForeColor = Theme.TextSecondary;
                lblMeta.Location = new Point(106, 23);
                lblMeta.Size = new Size(Math.Max(140, w - 220), 18);
                lblMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                row.Controls.Add(lblMeta);

                PillButton btnToggle = new PillButton();
                btnToggle.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
                btnToggle.Size = new Size(96, 29);
                btnToggle.Location = new Point(w - 104, 7);
                btnToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                DisplayOutputInfo captured = output;

                if (output.IsActive)
                {
                    btnToggle.Text = L.T("output.btn_disconnect");
                    btnToggle.IsDanger = true;
                    btnToggle.Enabled = activeCount > 1;
                    btnToggle.Click += delegate
                    {
                        RunDisplayOutputCommand(L.F("output.act_disconnect", captured.DisplayLabel), delegate(out string err)
                        {
                            return DisplayOutputController.Disconnect(captured, out err);
                        });
                    };
                }
                else
                {
                    btnToggle.Text = L.T("output.btn_reconnect");
                    btnToggle.IsAccent = true;
                    btnToggle.Click += delegate
                    {
                        RunDisplayOutputCommand(L.F("output.act_reconnect", captured.DisplayLabel), delegate(out string err)
                        {
                            return DisplayOutputController.Reconnect(captured, out err);
                        });
                    };
                }

                row.Controls.Add(btnToggle);
                _outputListPanel.Controls.Add(row);
                y += 50;
            }

            _outputListPanel.Height = y;
            ResizeCards();
        }

        private void RenderPresets()
        {
            _presetListPanel.Controls.Clear();
            int w = _presetListPanel.Width;

            if (_config.Presets.Count == 0)
            {
                Label empty = new Label();
                empty.Text = L.T("hint.presets_empty");
                empty.ForeColor = Theme.TextMuted;
                empty.Location = new Point(0, 4);
                empty.Size = new Size(w, 38);
                _presetListPanel.Controls.Add(empty);
                _presetListPanel.Height = 44;
                ResizeCards();
                return;
            }

            int y = 0;
            for (int i = 0; i < _config.Presets.Count; i++)
            {
                PresetItem preset = _config.Presets[i];
                Panel row = new Panel();
                row.Location = new Point(0, y);
                row.Size = new Size(w, 46);
                row.BackColor = Color.FromArgb(26, 29, 36);
                row.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                Label lblName = new Label();
                lblName.Text = preset.Name;
                lblName.Font = Theme.CreateFont(9.2f, FontStyle.Bold);
                lblName.ForeColor = Theme.TextPrimary;
                lblName.Location = new Point(10, 4);
                lblName.Size = new Size(Math.Max(140, w - 270), 20);
                lblName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                row.Controls.Add(lblName);

                Label lblSum = new Label();
                lblSum.Text = preset.BuildSummary();
                lblSum.Font = Theme.CreateFont(8f, FontStyle.Regular);
                lblSum.ForeColor = Theme.TextSecondary;
                lblSum.Location = new Point(10, 24);
                lblSum.Size = new Size(Math.Max(140, w - 270), 18);
                lblSum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                row.Controls.Add(lblSum);

                if (preset.HotkeyKey != 0)
                {
                    Label lblHk = new Label();
                    lblHk.Text = HotkeyManager.FormatHotkey(preset.HotkeyModifiers, preset.HotkeyKey);
                    lblHk.Font = Theme.CreateFont(7.8f, FontStyle.Regular);
                    lblHk.ForeColor = Theme.AccentCyan;
                    lblHk.BackColor = Theme.BgBadge;
                    lblHk.TextAlign = ContentAlignment.MiddleCenter;
                    lblHk.Location = new Point(w - 258, 12);
                    lblHk.Size = new Size(88, 22);
                    lblHk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    row.Controls.Add(lblHk);
                }

                PillButton btnApply = new PillButton();
                btnApply.Text = L.T("action.apply");
                btnApply.IsAccent = true;
                btnApply.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
                btnApply.Location = new Point(w - 162, 8);
                btnApply.Size = new Size(56, 29);
                btnApply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                PresetItem capturedApply = preset;
                btnApply.Click += delegate { ApplyPresetAsync(capturedApply); };
                row.Controls.Add(btnApply);

                PillButton btnEdit = new PillButton();
                btnEdit.Text = L.T("action.edit");
                btnEdit.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
                btnEdit.Location = new Point(w - 100, 8);
                btnEdit.Size = new Size(46, 29);
                btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                PresetItem capturedEdit = preset;
                btnEdit.Click += delegate { EditPreset(capturedEdit); };
                row.Controls.Add(btnEdit);

                PillButton btnDel = new PillButton();
                btnDel.Text = L.T("action.delete_short");
                btnDel.IsDanger = true;
                btnDel.Font = Theme.CreateFont(8.5f, FontStyle.Regular);
                btnDel.Location = new Point(w - 48, 8);
                btnDel.Size = new Size(40, 29);
                btnDel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                PresetItem capturedDel = preset;
                btnDel.Click += delegate { DeletePreset(capturedDel); };
                row.Controls.Add(btnDel);

                _presetListPanel.Controls.Add(row);
                y += 52;
            }

            _presetListPanel.Height = y;
            ResizeCards();
        }

        private void ResizeCards()
        {
            if (_scrollContainer == null || _cardStack == null) return;
            int scrollbarPad = _scrollContainer.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            int cardWidth = Math.Max(440, _scrollContainer.ClientSize.Width - 34 - scrollbarPad);

            _cardStack.SuspendLayout();

            _cardMainInput.Width = cardWidth;
            _flowMainInputs.MaximumSize = new Size(cardWidth - 28, 0);
            _flowMainInputs.Width = cardWidth - 28;
            _cardMainInput.Height = 42 + Math.Max(46, _flowMainInputs.PreferredSize.Height) + 12;

            _cardPbp.Width = cardWidth;
            _flowPbpModes.MaximumSize = new Size(cardWidth - 28, 0);
            _flowPbpModes.Width = cardWidth - 28;
            int pbpModesH = Math.Max(32, _flowPbpModes.PreferredSize.Height);
            if (_flowPbpActions.Visible && _flowPbpActions.Controls.Count > 0)
            {
                _flowPbpActions.Location = new Point(14, 42 + pbpModesH + 6);
                _flowPbpActions.MaximumSize = new Size(cardWidth - 28, 0);
                _flowPbpActions.Width = cardWidth - 28;
                _cardPbp.Height = _flowPbpActions.Top + Math.Max(36, _flowPbpActions.PreferredSize.Height) + 12;
            }
            else
            {
                _cardPbp.Height = 42 + pbpModesH + 14;
            }

            if (_cardSubInput.Visible)
            {
                _cardSubInput.Width = cardWidth;
                _flowSubInputs.MaximumSize = new Size(cardWidth - 28, 0);
                _flowSubInputs.Width = cardWidth - 28;
                _cardSubInput.Height = 42 + Math.Max(46, _flowSubInputs.PreferredSize.Height) + 12;
            }

            if (_cardOutputs != null)
            {
                _cardOutputs.Width = cardWidth;
                _outputListPanel.Width = cardWidth - 28;
                _cardOutputs.Height = 44 + Math.Max(36, _outputListPanel.Height) + 12;
            }

            _cardPresets.Width = cardWidth;
            _presetListPanel.Width = cardWidth - 28;
            _cardPresets.Height = 44 + Math.Max(44, _presetListPanel.Height) + 12;

            _cardStack.ResumeLayout(true);
        }

        private void RunMonitorCommand(MonitorInfo mon, string actionDesc, Func<bool> command)
        {
            if (mon == null || _isBusy) return;
            SetBusy(true, L.F("status.executing", actionDesc));

            ThreadPool.QueueUserWorkItem(delegate
            {
                bool ok = false;
                string err = null;
                try
                {
                    ok = command();
                    Thread.Sleep(350);
                    DdcController.RefreshMonitorState(mon);
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                SafeInvoke(delegate
                {
                    SetBusy(false, null);
                    RenderSelectedMonitor();
                    RebuildTrayMenu();
                    if (err != null)
                    {
                        SetStatus(L.F("status.error", actionDesc, err), true);
                    }
                    else if (ok)
                    {
                        SetStatus(L.F("status.done", actionDesc), false);
                    }
                    else
                    {
                        SetStatus(L.F("status.failed_ddc", actionDesc), true);
                    }
                });
            });
        }

        private void ApplyPresetAsync(PresetItem preset)
        {
            if (preset == null || _isBusy) return;
            MonitorInfo target = FindMonitorForPreset(preset);
            if (target == null)
            {
                SetStatus(L.F("status.preset_monitor_not_found", preset.MonitorModel), true);
                return;
            }

            SetBusy(true, L.F("status.applying_preset", preset.Name));
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool ok = false;
                string err = null;
                try
                {
                    ok = DdcController.ApplyPreset(target, preset);
                    Thread.Sleep(300);
                    DdcController.RefreshMonitorState(target);
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                SafeInvoke(delegate
                {
                    SetBusy(false, null);
                    RenderSelectedMonitor();
                    RebuildTrayMenu();
                    if (err != null)
                    {
                        SetStatus(L.F("status.preset_error", err), true);
                    }
                    else if (ok)
                    {
                        SetStatus(L.F("status.applied_preset", preset.Name), false);
                    }
                    else
                    {
                        SetStatus(L.T("status.preset_partial"), true);
                    }
                });
            });
        }

        private MonitorInfo FindMonitorForPreset(PresetItem preset)
        {
            if (!string.IsNullOrEmpty(preset.MonitorModel))
            {
                for (int i = 0; i < _monitors.Count; i++)
                {
                    if (string.Equals(_monitors[i].ModelName, preset.MonitorModel, StringComparison.OrdinalIgnoreCase))
                    {
                        return _monitors[i];
                    }
                }
            }
            return GetCurrentMonitor();
        }

        private void OnAddCurrentPresetClick(object sender, EventArgs e)
        {
            MonitorInfo mon = GetCurrentMonitor();
            PresetItem draft = new PresetItem();
            if (mon != null)
            {
                draft.MonitorModel = mon.ModelName;
                draft.MainInput = mon.CurrentMainInput.HasValue ? (int)mon.CurrentMainInput.Value : -1;
                draft.PbpMode = mon.CurrentPbpMode.HasValue ? (int)mon.CurrentPbpMode.Value : -1;
                draft.SubInput = mon.CurrentSubInput.HasValue ? (int)mon.CurrentSubInput.Value : -1;
                draft.Name = L.F("preset.default_name", _config.Presets.Count + 1);
            }

            using (PresetDialog dlg = new PresetDialog(_monitors, draft, mon))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _config.Presets.Add(dlg.ResultPreset);
                    ConfigManager.Save(_config);
                    RegisterConfiguredHotkeys();
                    RenderPresets();
                    RebuildTrayMenu();
                    SetStatus(L.F("status.preset_saved", dlg.ResultPreset.Name), false);
                }
            }
        }

        private void EditPreset(PresetItem preset)
        {
            MonitorInfo mon = FindMonitorForPreset(preset);
            using (PresetDialog dlg = new PresetDialog(_monitors, preset, mon))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    int idx = _config.Presets.IndexOf(preset);
                    if (idx >= 0)
                    {
                        _config.Presets[idx] = dlg.ResultPreset;
                    }
                    ConfigManager.Save(_config);
                    RegisterConfiguredHotkeys();
                    RenderPresets();
                    RebuildTrayMenu();
                    SetStatus(L.F("status.preset_updated", dlg.ResultPreset.Name), false);
                }
            }
        }

        private void DeletePreset(PresetItem preset)
        {
            _config.Presets.Remove(preset);
            ConfigManager.Save(_config);
            RegisterConfiguredHotkeys();
            RenderPresets();
            RebuildTrayMenu();
            SetStatus(L.F("status.preset_deleted", preset.Name), false);
        }

        private void RegisterConfiguredHotkeys()
        {
            if (_hotkeyManager == null) return;
            List<string> failed = _hotkeyManager.RegisterPresets(_config.Presets);
            if (failed.Count > 0)
            {
                SetStatus(L.F("status.hotkey_conflict", string.Join(", ", failed.ToArray())), true);
            }
        }

        private void OnOpenDebugClick(object sender, EventArgs e)
        {
            using (VcpDebugDialog dlg = new VcpDebugDialog(GetCurrentMonitor(), _config, delegate { RebuildTrayMenu(); }))
            {
                dlg.ShowDialog(this);
            }
        }

        private void RebuildTrayMenu()
        {
            if (_trayMenu == null) return;
            _trayMenu.Items.Clear();

            for (int i = 0; i < _monitors.Count; i++)
            {
                MonitorInfo mon = _monitors[i];
                ToolStripMenuItem monMenu = new ToolStripMenuItem(mon.DisplayName);

                ToolStripMenuItem mainMenu = new ToolStripMenuItem(L.T("tray.main_input"));
                for (int j = 0; j < mon.SupportedInputs.Count; j++)
                {
                    byte code = mon.SupportedInputs[j];
                    ToolStripMenuItem item = new ToolStripMenuItem(VcpDefinitions.GetInputName(code));
                    item.Checked = mon.CurrentMainInput.HasValue && mon.CurrentMainInput.Value == code;
                    MonitorInfo capMon = mon;
                    byte capCode = code;
                    item.Click += delegate { RunMonitorCommand(capMon, L.F("action.switch_main", VcpDefinitions.GetInputName(capCode)), delegate { return DdcController.SetMainInput(capMon, capCode); }); };
                    mainMenu.DropDownItems.Add(item);
                }
                monMenu.DropDownItems.Add(mainMenu);

                if (mon.SupportedPbpModes.Count > 0)
                {
                    ToolStripMenuItem pbpMenu = new ToolStripMenuItem(L.T("tray.pbp_mode"));
                    for (int j = 0; j < mon.SupportedPbpModes.Count; j++)
                    {
                        byte mode = mon.SupportedPbpModes[j];
                        ToolStripMenuItem item = new ToolStripMenuItem(VcpDefinitions.GetPbpModeName(mode));
                        item.Checked = mon.CurrentPbpMode.HasValue && mon.CurrentPbpMode.Value == mode;
                        MonitorInfo capMon = mon;
                        byte capMode = mode;
                        item.Click += delegate { RunMonitorCommand(capMon, L.F("action.switch_pbp", VcpDefinitions.GetPbpModeName(capMode)), delegate { return DdcController.SetPbpMode(capMon, capMode); }); };
                        pbpMenu.DropDownItems.Add(item);
                    }
                    monMenu.DropDownItems.Add(pbpMenu);
                }

                if (mon.SupportsSubInput)
                {
                    ToolStripMenuItem subMenu = new ToolStripMenuItem(L.T("tray.sub_input"));
                    for (int j = 0; j < mon.SupportedInputs.Count; j++)
                    {
                        byte code = mon.SupportedInputs[j];
                        ToolStripMenuItem item = new ToolStripMenuItem(VcpDefinitions.GetInputName(code));
                        item.Checked = mon.CurrentSubInput.HasValue && mon.CurrentSubInput.Value == code;
                        MonitorInfo capMon = mon;
                        byte capCode = code;
                        item.Click += delegate { RunMonitorCommand(capMon, L.F("action.switch_sub", VcpDefinitions.GetInputName(capCode)), delegate { return DdcController.SetSubInput(capMon, capCode); }); };
                        subMenu.DropDownItems.Add(item);
                    }
                    monMenu.DropDownItems.Add(subMenu);
                }

                if (mon.SupportsSwapVideo)
                {
                    MonitorInfo capMon = mon;
                    ToolStripMenuItem swapVid = new ToolStripMenuItem(L.T("action.swap_video"));
                    swapVid.Click += delegate { RunMonitorCommand(capMon, L.T("action.swap_video"), delegate { return DdcController.SwapVideo(capMon, _config.SwapVideoValue); }); };
                    monMenu.DropDownItems.Add(swapVid);
                }
                if (mon.SupportsSwapUsb)
                {
                    MonitorInfo capMon = mon;
                    ToolStripMenuItem swapUsb = new ToolStripMenuItem(L.T("action.swap_usb"));
                    swapUsb.Click += delegate { RunMonitorCommand(capMon, L.T("action.swap_usb"), delegate { return DdcController.SwapUsb(capMon, _config.SwapUsbValue); }); };
                    monMenu.DropDownItems.Add(swapUsb);
                }

                _trayMenu.Items.Add(monMenu);
            }

            if (_displayOutputs != null && _displayOutputs.Count > 0)
            {
                _trayMenu.Items.Add(new ToolStripSeparator());
                ToolStripMenuItem outputsMenu = new ToolStripMenuItem(L.T("tray.outputs"));
                int activeCount = 0;
                bool hasDisconnected = false;
                for (int i = 0; i < _displayOutputs.Count; i++)
                {
                    if (_displayOutputs[i].IsActive) activeCount++;
                    else hasDisconnected = true;
                }

                for (int i = 0; i < _displayOutputs.Count; i++)
                {
                    DisplayOutputInfo output = _displayOutputs[i];
                    DisplayOutputInfo capOut = output;
                    if (output.IsActive)
                    {
                        ToolStripMenuItem item = new ToolStripMenuItem(L.F("tray.output_disconnect", output.DisplayLabel));
                        item.Enabled = activeCount > 1;
                        item.Click += delegate
                        {
                            RunDisplayOutputCommand(L.F("output.act_disconnect", capOut.DisplayLabel), delegate(out string err)
                            {
                                return DisplayOutputController.Disconnect(capOut, out err);
                            });
                        };
                        outputsMenu.DropDownItems.Add(item);
                    }
                    else
                    {
                        ToolStripMenuItem item = new ToolStripMenuItem(L.F("tray.output_reconnect", output.DisplayLabel));
                        item.Click += delegate
                        {
                            RunDisplayOutputCommand(L.F("output.act_reconnect", capOut.DisplayLabel), delegate(out string err)
                            {
                                return DisplayOutputController.Reconnect(capOut, out err);
                            });
                        };
                        outputsMenu.DropDownItems.Add(item);
                    }
                }

                if (hasDisconnected)
                {
                    outputsMenu.DropDownItems.Add(new ToolStripSeparator());
                    outputsMenu.DropDownItems.Add(L.T("output.reconnect_all"), null, delegate
                    {
                        RunDisplayOutputCommand(L.T("output.act_reconnect_all"), delegate(out string err)
                        {
                            return DisplayOutputController.ReconnectAll(out err);
                        });
                    });
                }
                _trayMenu.Items.Add(outputsMenu);
            }

            if (_config.Presets.Count > 0)
            {
                _trayMenu.Items.Add(new ToolStripSeparator());
                for (int i = 0; i < _config.Presets.Count; i++)
                {
                    PresetItem preset = _config.Presets[i];
                    string text = preset.HotkeyKey != 0
                        ? L.F("tray.preset_hotkey", preset.Name, HotkeyManager.FormatHotkey(preset.HotkeyModifiers, preset.HotkeyKey))
                        : L.F("tray.preset_prefix", preset.Name);
                    ToolStripMenuItem pItem = new ToolStripMenuItem(text);
                    PresetItem capPreset = preset;
                    pItem.Click += delegate { ApplyPresetAsync(capPreset); };
                    _trayMenu.Items.Add(pItem);
                }
            }

            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(L.T("tray.refresh"), null, delegate { RefreshMonitorsAsync(true); });
            _trayMenu.Items.Add(L.T("tray.open"), null, delegate { RestoreFromTray(); });
            _trayMenu.Items.Add(L.T("tray.exit"), null, delegate
            {
                _allowRealExit = true;
                Close();
            });
        }

        private void SetBusy(bool busy, string message)
        {
            _isBusy = busy;
            _btnRefresh.Enabled = !busy;
            _cmbMonitor.Enabled = !busy;
            _cardStack.Enabled = !busy;
            if (!string.IsNullOrEmpty(message))
            {
                SetStatus(message, false);
            }
        }

        private void SetStatus(string text, bool isError)
        {
            _lblStatus.Text = text;
            _lblStatus.ForeColor = isError ? Theme.AccentError : Theme.AccentSuccess;
        }

        private void SafeInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(action);
            }
            catch
            {
            }
        }
    }
}
