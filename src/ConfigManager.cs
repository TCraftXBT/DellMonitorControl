using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace DellMonitorControl
{
    public class PresetItem
    {
        public string Id;
        public string Name;
        public string MonitorModel;
        public int MainInput;
        public int PbpMode;
        public int SubInput;
        public uint HotkeyModifiers;
        public uint HotkeyKey;

        public PresetItem()
        {
            Id = Guid.NewGuid().ToString("N");
            Name = string.Empty;
            MonitorModel = string.Empty;
            MainInput = -1;
            PbpMode = -1;
            SubInput = -1;
            HotkeyModifiers = 0;
            HotkeyKey = 0;
        }

        public PresetItem Clone()
        {
            PresetItem copy = new PresetItem();
            copy.Id = Id;
            copy.Name = Name;
            copy.MonitorModel = MonitorModel;
            copy.MainInput = MainInput;
            copy.PbpMode = PbpMode;
            copy.SubInput = SubInput;
            copy.HotkeyModifiers = HotkeyModifiers;
            copy.HotkeyKey = HotkeyKey;
            return copy;
        }

        public string BuildSummary()
        {
            List<string> parts = new List<string>();
            if (MainInput >= 0 && MainInput <= 255)
            {
                parts.Add(L.T("preset.sum_main") + VcpDefinitions.GetInputName((byte)MainInput));
            }
            if (PbpMode >= 0 && PbpMode <= 255)
            {
                parts.Add(VcpDefinitions.GetPbpModeName((byte)PbpMode));
            }
            if (SubInput >= 0 && SubInput <= 255)
            {
                parts.Add(L.T("preset.sum_sub") + VcpDefinitions.GetInputName((byte)SubInput));
            }
            string detail = parts.Count > 0 ? string.Join(" · ", parts.ToArray()) : L.T("preset.sum_none");
            if (!string.IsNullOrEmpty(MonitorModel))
            {
                return string.Format("{0} | {1}", MonitorModel, detail);
            }
            return detail;
        }
    }

    public class AppConfig
    {
        public bool MinimizeToTray;
        public bool StartMinimized;
        public string Language;
        public uint SwapVideoValue;
        public uint SwapUsbValue;
        public List<PresetItem> Presets;

        public AppConfig()
        {
            MinimizeToTray = true;
            StartMinimized = false;
            Language = L.LangAuto;
            SwapVideoValue = 0xF001;
            SwapUsbValue = 0xFF00;
            Presets = new List<PresetItem>();
        }
    }

    internal static class ConfigManager
    {
        private const string AutoStartRegPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AutoStartValueName = "DellMonitorControl";

        public static string ConfigFilePath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "DellMonitorControl");
                return Path.Combine(dir, "config.json");
            }
        }

        public static AppConfig Load()
        {
            try
            {
                string path = ConfigFilePath;
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path, Encoding.UTF8);
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    AppConfig cfg = serializer.Deserialize<AppConfig>(json);
                    if (cfg != null)
                    {
                        if (cfg.Presets == null) cfg.Presets = new List<PresetItem>();
                        if (string.IsNullOrWhiteSpace(cfg.Language)) cfg.Language = L.LangAuto;
                        if (cfg.SwapVideoValue == 0) cfg.SwapVideoValue = 0xF001;
                        if (cfg.SwapUsbValue == 0) cfg.SwapUsbValue = 0xFF00;
                        return cfg;
                    }
                }
            }
            catch
            {
            }
            return new AppConfig();
        }

        public static void Save(AppConfig config)
        {
            if (config == null) return;
            try
            {
                string path = ConfigFilePath;
                string dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(config);
                File.WriteAllText(path, json, Encoding.UTF8);
            }
            catch
            {
            }
        }

        public static bool GetAutoStart()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AutoStartRegPath, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(AutoStartValueName);
                    return val != null && !string.IsNullOrEmpty(val.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool SetAutoStart(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AutoStartRegPath, true))
                {
                    if (key == null) return false;
                    if (enable)
                    {
                        string exePath = System.Windows.Forms.Application.ExecutablePath;
                        key.SetValue(AutoStartValueName, string.Format("\"{0}\" --minimized", exePath));
                    }
                    else
                    {
                        if (key.GetValue(AutoStartValueName) != null)
                        {
                            key.DeleteValue(AutoStartValueName, false);
                        }
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
