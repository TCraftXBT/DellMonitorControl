using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DellMonitorControl
{
    internal class PresetDialog : Form
    {
        private class CodeChoice
        {
            public int Code;
            public string Label;

            public CodeChoice(int code, string label)
            {
                Code = code;
                Label = label;
            }

            public override string ToString()
            {
                return Label;
            }
        }

        private readonly List<MonitorInfo> _monitors;
        private TextBox _txtName;
        private ComboBox _cmbMonitor;
        private ComboBox _cmbMainInput;
        private ComboBox _cmbPbpMode;
        private ComboBox _cmbSubInput;
        private TextBox _txtHotkey;
        private uint _hotkeyMods;
        private uint _hotkeyVk;

        public PresetItem ResultPreset;

        public PresetDialog(List<MonitorInfo> monitors, PresetItem existing, MonitorInfo defaultMonitor)
        {
            _monitors = monitors ?? new List<MonitorInfo>();
            ResultPreset = existing != null ? existing.Clone() : new PresetItem();

            if (existing == null && defaultMonitor != null)
            {
                ResultPreset.MonitorModel = defaultMonitor.ModelName;
            }

            _hotkeyMods = ResultPreset.HotkeyModifiers;
            _hotkeyVk = ResultPreset.HotkeyKey;

            InitializeUi(existing != null);
            PopulateMonitors();
            LoadInitialValues();
        }

        private void InitializeUi(bool isEdit)
        {
            Text = isEdit ? L.T("dlg.preset.title_edit") : L.T("dlg.preset.title_new");
            Size = new Size(440, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.BgWindow;
            ForeColor = Theme.TextPrimary;
            Font = Theme.CreateFont(9.5f, FontStyle.Regular);

            int labelX = 24;
            int inputX = 142;
            int inputW = 262;
            int y = 24;
            int rowH = 44;

            AddLabel(L.T("dlg.preset.name"), labelX, y + 4);
            _txtName = CreateTextBox(inputX, y, inputW);
            Controls.Add(_txtName);
            y += rowH;

            AddLabel(L.T("dlg.preset.monitor"), labelX, y + 4);
            _cmbMonitor = CreateComboBox(inputX, y, inputW);
            _cmbMonitor.SelectedIndexChanged += delegate
            {
                PopulateVcpDropdowns(false);
            };
            Controls.Add(_cmbMonitor);
            y += rowH;

            AddLabel(L.T("dlg.preset.main"), labelX, y + 4);
            _cmbMainInput = CreateComboBox(inputX, y, inputW);
            Controls.Add(_cmbMainInput);
            y += rowH;

            AddLabel(L.T("dlg.preset.pbp"), labelX, y + 4);
            _cmbPbpMode = CreateComboBox(inputX, y, inputW);
            Controls.Add(_cmbPbpMode);
            y += rowH;

            AddLabel(L.T("dlg.preset.sub"), labelX, y + 4);
            _cmbSubInput = CreateComboBox(inputX, y, inputW);
            Controls.Add(_cmbSubInput);
            y += rowH;

            AddLabel(L.T("dlg.preset.hotkey"), labelX, y + 4);
            _txtHotkey = CreateTextBox(inputX, y, 184);
            _txtHotkey.ReadOnly = true;
            _txtHotkey.BackColor = Theme.BgInput;
            _txtHotkey.Cursor = Cursors.Hand;
            _txtHotkey.KeyDown += OnHotkeyKeyDown;
            Controls.Add(_txtHotkey);

            PillButton btnClearHk = new PillButton();
            btnClearHk.Text = L.T("dlg.preset.clear");
            btnClearHk.Location = new Point(inputX + 192, y - 1);
            btnClearHk.Size = new Size(70, 29);
            btnClearHk.Click += delegate
            {
                _hotkeyMods = 0;
                _hotkeyVk = 0;
                _txtHotkey.Text = L.T("dlg.preset.hotkey_prompt");
            };
            Controls.Add(btnClearHk);
            y += rowH + 14;

            PillButton btnCancel = new PillButton();
            btnCancel.Text = L.T("dlg.preset.cancel");
            btnCancel.Location = new Point(inputX + 76, y);
            btnCancel.Size = new Size(88, 34);
            btnCancel.Click += delegate
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            Controls.Add(btnCancel);

            PillButton btnSave = new PillButton();
            btnSave.Text = L.T("dlg.preset.save");
            btnSave.IsAccent = true;
            btnSave.Location = new Point(inputX + 174, y);
            btnSave.Size = new Size(88, 34);
            btnSave.Click += OnSaveClick;
            Controls.Add(btnSave);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DarkTitleBar.Apply(Handle);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(110, 22);
            lbl.ForeColor = Theme.TextSecondary;
            Controls.Add(lbl);
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            TextBox tb = new TextBox();
            tb.Location = new Point(x, y);
            tb.Width = width;
            tb.BackColor = Theme.BgInput;
            tb.ForeColor = Theme.TextPrimary;
            tb.BorderStyle = BorderStyle.FixedSingle;
            return tb;
        }

        private ComboBox CreateComboBox(int x, int y, int width)
        {
            ComboBox cmb = new ComboBox();
            cmb.Location = new Point(x, y);
            cmb.Width = width;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.BackColor = Theme.BgInput;
            cmb.ForeColor = Theme.TextPrimary;
            cmb.FlatStyle = FlatStyle.Flat;
            return cmb;
        }

        private void PopulateMonitors()
        {
            _cmbMonitor.Items.Clear();
            int selectedIdx = 0;
            for (int i = 0; i < _monitors.Count; i++)
            {
                _cmbMonitor.Items.Add(_monitors[i].ModelName);
                if (string.Equals(_monitors[i].ModelName, ResultPreset.MonitorModel, StringComparison.OrdinalIgnoreCase))
                {
                    selectedIdx = i;
                }
            }
            if (_cmbMonitor.Items.Count == 0 && !string.IsNullOrEmpty(ResultPreset.MonitorModel))
            {
                _cmbMonitor.Items.Add(ResultPreset.MonitorModel);
            }
            if (_cmbMonitor.Items.Count > 0)
            {
                _cmbMonitor.SelectedIndex = selectedIdx;
            }
        }

        private MonitorInfo GetSelectedMonitor()
        {
            string model = _cmbMonitor.SelectedItem != null ? _cmbMonitor.SelectedItem.ToString() : string.Empty;
            for (int i = 0; i < _monitors.Count; i++)
            {
                if (string.Equals(_monitors[i].ModelName, model, StringComparison.OrdinalIgnoreCase))
                {
                    return _monitors[i];
                }
            }
            return _monitors.Count > 0 ? _monitors[0] : null;
        }

        private void PopulateVcpDropdowns(bool preserveSelection)
        {
            int curMain = preserveSelection ? ResultPreset.MainInput : GetSelectedCode(_cmbMainInput);
            int curPbp = preserveSelection ? ResultPreset.PbpMode : GetSelectedCode(_cmbPbpMode);
            int curSub = preserveSelection ? ResultPreset.SubInput : GetSelectedCode(_cmbSubInput);

            MonitorInfo mon = GetSelectedMonitor();
            List<byte> inputs = (mon != null && mon.SupportedInputs.Count > 0)
                ? mon.SupportedInputs
                : new List<byte>(new byte[] { 0x1B, 0x0F, 0x10, 0x11, 0x12, 0x01 });

            _cmbMainInput.Items.Clear();
            _cmbMainInput.Items.Add(new CodeChoice(-1, L.T("dlg.preset.unchanged")));
            for (int i = 0; i < inputs.Count; i++)
            {
                byte code = inputs[i];
                _cmbMainInput.Items.Add(new CodeChoice(code, VcpDefinitions.GetInputDisplayWithHex(code)));
            }
            SelectCode(_cmbMainInput, curMain);

            _cmbPbpMode.Items.Clear();
            _cmbPbpMode.Items.Add(new CodeChoice(-1, L.T("dlg.preset.unchanged")));
            if (mon != null && mon.SupportedPbpModes.Count > 0)
            {
                for (int i = 0; i < mon.SupportedPbpModes.Count; i++)
                {
                    byte code = mon.SupportedPbpModes[i];
                    _cmbPbpMode.Items.Add(new CodeChoice(code, VcpDefinitions.GetPbpDisplayWithHex(code)));
                }
            }
            else
            {
                byte[] fallbackPbp = new byte[] { 0x00, 0x21, 0x22, 0x24 };
                for (int i = 0; i < fallbackPbp.Length; i++)
                {
                    _cmbPbpMode.Items.Add(new CodeChoice(fallbackPbp[i], VcpDefinitions.GetPbpDisplayWithHex(fallbackPbp[i])));
                }
            }
            SelectCode(_cmbPbpMode, curPbp);

            _cmbSubInput.Items.Clear();
            _cmbSubInput.Items.Add(new CodeChoice(-1, L.T("dlg.preset.unchanged")));
            for (int i = 0; i < inputs.Count; i++)
            {
                byte code = inputs[i];
                _cmbSubInput.Items.Add(new CodeChoice(code, VcpDefinitions.GetInputDisplayWithHex(code)));
            }
            SelectCode(_cmbSubInput, curSub);
        }

        private void LoadInitialValues()
        {
            _txtName.Text = ResultPreset.Name;
            PopulateVcpDropdowns(true);
            _txtHotkey.Text = _hotkeyVk != 0
                ? HotkeyManager.FormatHotkey(_hotkeyMods, _hotkeyVk)
                : L.T("dlg.preset.hotkey_prompt");
        }

        private static int GetSelectedCode(ComboBox cmb)
        {
            CodeChoice item = cmb.SelectedItem as CodeChoice;
            return item != null ? item.Code : -1;
        }

        private static void SelectCode(ComboBox cmb, int code)
        {
            for (int i = 0; i < cmb.Items.Count; i++)
            {
                CodeChoice item = cmb.Items[i] as CodeChoice;
                if (item != null && item.Code == code)
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
        }

        private void OnHotkeyKeyDown(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;

            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                _hotkeyMods = 0;
                _hotkeyVk = 0;
                _txtHotkey.Text = L.T("dlg.preset.hotkey_prompt");
                return;
            }

            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu ||
                e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
            {
                return;
            }

            uint mods = 0;
            if (e.Control) mods |= HotkeyManager.MOD_CONTROL;
            if (e.Alt) mods |= HotkeyManager.MOD_ALT;
            if (e.Shift) mods |= HotkeyManager.MOD_SHIFT;

            if (mods == 0)
            {
                MessageBox.Show(this, L.T("dlg.preset.hk_need_mod"), L.T("dlg.preset.hk_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _hotkeyMods = mods;
            _hotkeyVk = (uint)e.KeyCode;
            _txtHotkey.Text = HotkeyManager.FormatHotkey(_hotkeyMods, _hotkeyVk);
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            string name = _txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show(this, L.T("dlg.preset.need_name"), L.T("dlg.common.tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int mainCode = GetSelectedCode(_cmbMainInput);
            int pbpCode = GetSelectedCode(_cmbPbpMode);
            int subCode = GetSelectedCode(_cmbSubInput);

            if (mainCode < 0 && pbpCode < 0 && subCode < 0)
            {
                MessageBox.Show(this, L.T("dlg.preset.need_action"), L.T("dlg.common.tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultPreset.Name = name;
            ResultPreset.MonitorModel = _cmbMonitor.SelectedItem != null ? _cmbMonitor.SelectedItem.ToString() : string.Empty;
            ResultPreset.MainInput = mainCode;
            ResultPreset.PbpMode = pbpCode;
            ResultPreset.SubInput = subCode;
            ResultPreset.HotkeyModifiers = _hotkeyMods;
            ResultPreset.HotkeyKey = _hotkeyVk;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
