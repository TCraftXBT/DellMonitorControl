using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DellMonitorControl
{
    internal class HotkeyManager : IDisposable
    {
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;
        public const uint MOD_NOREPEAT = 0x4000;

        private readonly IntPtr _hwnd;
        private readonly Dictionary<int, PresetItem> _registered;
        private int _nextId;

        public HotkeyManager(IntPtr hwnd)
        {
            _hwnd = hwnd;
            _registered = new Dictionary<int, PresetItem>();
            _nextId = 1000;
        }

        public List<string> RegisterPresets(IEnumerable<PresetItem> presets)
        {
            UnregisterAll();
            List<string> failed = new List<string>();
            if (presets == null) return failed;

            foreach (PresetItem preset in presets)
            {
                if (preset == null || preset.HotkeyKey == 0) continue;

                int id = _nextId++;
                uint mods = preset.HotkeyModifiers | MOD_NOREPEAT;
                if (NativeMethods.RegisterHotKey(_hwnd, id, mods, preset.HotkeyKey))
                {
                    _registered[id] = preset;
                }
                else
                {
                    failed.Add(string.Format("{0} ({1})", preset.Name, FormatHotkey(preset.HotkeyModifiers, preset.HotkeyKey)));
                }
            }
            return failed;
        }

        public void UnregisterAll()
        {
            foreach (int id in _registered.Keys)
            {
                NativeMethods.UnregisterHotKey(_hwnd, id);
            }
            _registered.Clear();
        }

        public bool TryGetPreset(int hotkeyId, out PresetItem preset)
        {
            return _registered.TryGetValue(hotkeyId, out preset);
        }

        public static string FormatHotkey(uint modifiers, uint vk)
        {
            if (vk == 0) return L.T("hotkey.none");
            List<string> parts = new List<string>();
            if ((modifiers & MOD_CONTROL) != 0) parts.Add("Ctrl");
            if ((modifiers & MOD_ALT) != 0) parts.Add("Alt");
            if ((modifiers & MOD_SHIFT) != 0) parts.Add("Shift");
            if ((modifiers & MOD_WIN) != 0) parts.Add("Win");

            Keys key = (Keys)vk;
            string keyName = key.ToString();
            if (key >= Keys.D0 && key <= Keys.D9)
            {
                keyName = ((int)(key - Keys.D0)).ToString();
            }
            else if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
            {
                keyName = "Num" + ((int)(key - Keys.NumPad0)).ToString();
            }
            parts.Add(keyName);
            return string.Join(" + ", parts.ToArray());
        }

        public void Dispose()
        {
            UnregisterAll();
        }
    }
}
