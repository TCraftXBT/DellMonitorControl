using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace DellMonitorControl
{
    internal class MonitorInfo
    {
        public int Index;
        public string DeviceName;
        public string Description;
        public string ModelName;
        public int Width;
        public int Height;
        public bool IsPrimary;
        public string RawCapabilities;
        public bool DdcSupported;

        public List<byte> SupportedInputs;
        public List<byte> SupportedPbpModes;
        public bool SupportsPipSizeToggle;
        public bool SupportsPipPositionCycle;
        public bool SupportsSubInput;
        public bool SupportsSwapVideo;
        public bool SupportsSwapUsb;

        public byte? CurrentMainInput;
        public byte? CurrentSubInput;
        public byte? CurrentPbpMode;

        public uint? RawMainInput;
        public uint? RawSubInput;
        public uint? RawPbpMode;
        public uint? RawE5;
        public uint? RawE7;

        public MonitorInfo()
        {
            DeviceName = string.Empty;
            Description = string.Empty;
            ModelName = string.Empty;
            RawCapabilities = string.Empty;
            SupportedInputs = new List<byte>();
            SupportedPbpModes = new List<byte>();
        }

        public string DisplayName
        {
            get
            {
                string primaryTag = IsPrimary ? L.T("monitor.primary_tag") : string.Empty;
                return string.Format("{0} ({1}x{2}{3})", ModelName, Width, Height, primaryTag);
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    internal static class DdcController
    {
        private static readonly object _ddcLock = new object();

        public static List<MonitorInfo> ScanMonitors()
        {
            lock (_ddcLock)
            {
                List<MonitorInfo> list = new List<MonitorInfo>();
                int indexCounter = 0;

                NativeMethods.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr hMonitor, IntPtr hdcMonitor, ref NativeMethods.RECT lprcMonitor, IntPtr dwData)
                {
                    NativeMethods.MONITORINFOEX mi = new NativeMethods.MONITORINFOEX();
                    mi.cbSize = Marshal.SizeOf(typeof(NativeMethods.MONITORINFOEX));
                    string deviceName = string.Empty;
                    bool isPrimary = false;
                    int width = lprcMonitor.right - lprcMonitor.left;
                    int height = lprcMonitor.bottom - lprcMonitor.top;

                    if (NativeMethods.GetMonitorInfo(hMonitor, ref mi))
                    {
                        deviceName = mi.szDevice ?? string.Empty;
                        isPrimary = (mi.dwFlags & NativeMethods.MONITORINFOF_PRIMARY) != 0;
                        width = mi.rcMonitor.right - mi.rcMonitor.left;
                        height = mi.rcMonitor.bottom - mi.rcMonitor.top;
                    }

                    uint count = 0;
                    if (NativeMethods.GetNumberOfPhysicalMonitorsFromHMONITOR(hMonitor, ref count) && count > 0)
                    {
                        NativeMethods.PHYSICAL_MONITOR[] arr = new NativeMethods.PHYSICAL_MONITOR[count];
                        if (NativeMethods.GetPhysicalMonitorsFromHMONITOR(hMonitor, count, arr))
                        {
                            try
                            {
                                for (int i = 0; i < arr.Length; i++)
                                {
                                    indexCounter++;
                                    MonitorInfo info = BuildMonitorInfo(indexCounter, deviceName, width, height, isPrimary, arr[i]);
                                    list.Add(info);
                                }
                            }
                            finally
                            {
                                NativeMethods.DestroyPhysicalMonitors(count, arr);
                            }
                        }
                    }
                    return true;
                }, IntPtr.Zero);

                return list;
            }
        }

        private static MonitorInfo BuildMonitorInfo(int index, string deviceName, int width, int height, bool isPrimary, NativeMethods.PHYSICAL_MONITOR pm)
        {
            MonitorInfo info = new MonitorInfo();
            info.Index = index;
            info.DeviceName = deviceName;
            info.Description = pm.szPhysicalMonitorDescription != null ? pm.szPhysicalMonitorDescription.Trim() : string.Empty;
            info.ModelName = string.IsNullOrEmpty(info.Description) ? string.Format("Monitor {0}", index) : info.Description;
            info.Width = width;
            info.Height = height;
            info.IsPrimary = isPrimary;

            string caps = ReadCapabilitiesWithRetry(pm.hPhysicalMonitor);
            info.RawCapabilities = caps;

            ParsedCapabilities parsed = CapabilitiesParser.Parse(caps);
            if (!string.IsNullOrEmpty(parsed.Model))
            {
                info.ModelName = parsed.Model;
            }

            List<byte> inputVals;
            if (parsed.VcpFeatures.TryGetValue(VcpDefinitions.VCP_INPUT_SOURCE, out inputVals) && inputVals.Count > 0)
            {
                info.SupportedInputs.AddRange(inputVals);
            }
            else
            {
                // Fallback common inputs if capabilities string is missing
                info.SupportedInputs.AddRange(new byte[] { 0x1B, 0x0F, 0x10, 0x11, 0x12 });
            }

            List<byte> pbpVals;
            if (parsed.VcpFeatures.TryGetValue(VcpDefinitions.VCP_PBP_MODE, out pbpVals))
            {
                for (int i = 0; i < pbpVals.Count; i++)
                {
                    byte v = pbpVals[i];
                    if (v == VcpDefinitions.PBP_ACTION_PIP_SIZE)
                    {
                        info.SupportsPipSizeToggle = true;
                    }
                    else if (v == VcpDefinitions.PBP_ACTION_PIP_POSITION)
                    {
                        info.SupportsPipPositionCycle = true;
                    }
                    else
                    {
                        info.SupportedPbpModes.Add(v);
                    }
                }
            }

            info.SupportsSubInput = parsed.VcpFeatures.ContainsKey(VcpDefinitions.VCP_SUB_INPUT);
            info.SupportsSwapVideo = parsed.VcpFeatures.ContainsKey(VcpDefinitions.VCP_SWAP_VIDEO);
            info.SupportsSwapUsb = parsed.VcpFeatures.ContainsKey(VcpDefinitions.VCP_SWAP_USB);

            ReadDynamicVcpValues(pm.hPhysicalMonitor, info);
            return info;
        }

        private static void ReadDynamicVcpValues(IntPtr handle, MonitorInfo info)
        {
            uint cur, max;
            if (TryGetVcp(handle, VcpDefinitions.VCP_INPUT_SOURCE, out cur, out max))
            {
                info.DdcSupported = true;
                info.RawMainInput = cur;
                info.CurrentMainInput = (byte)(cur & 0xFF);
            }
            else
            {
                info.RawMainInput = null;
                info.CurrentMainInput = null;
            }

            if (info.SupportsSubInput || info.SupportedPbpModes.Count > 0)
            {
                if (TryGetVcp(handle, VcpDefinitions.VCP_SUB_INPUT, out cur, out max))
                {
                    info.SupportsSubInput = true;
                    info.RawSubInput = cur;
                    info.CurrentSubInput = (byte)(cur & 0xFF);
                }
                else
                {
                    info.RawSubInput = null;
                    info.CurrentSubInput = null;
                }

                if (TryGetVcp(handle, VcpDefinitions.VCP_PBP_MODE, out cur, out max))
                {
                    info.RawPbpMode = cur;
                    info.CurrentPbpMode = (byte)(cur & 0xFF);
                }
                else
                {
                    info.RawPbpMode = null;
                    info.CurrentPbpMode = null;
                }
            }

            if (info.SupportsSwapVideo)
            {
                if (TryGetVcp(handle, VcpDefinitions.VCP_SWAP_VIDEO, out cur, out max))
                {
                    info.RawE5 = cur;
                }
            }

            if (info.SupportsSwapUsb)
            {
                if (TryGetVcp(handle, VcpDefinitions.VCP_SWAP_USB, out cur, out max))
                {
                    info.RawE7 = cur;
                }
            }
        }

        public static void RefreshMonitorState(MonitorInfo info)
        {
            if (info == null) return;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ReadDynamicVcpValues(handle, info);
            });
        }

        public static bool SetMainInput(MonitorInfo info, byte inputCode)
        {
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TrySetVcp(handle, VcpDefinitions.VCP_INPUT_SOURCE, inputCode);
            });
            return ok;
        }

        public static bool SetPbpMode(MonitorInfo info, byte modeCode)
        {
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TrySetVcp(handle, VcpDefinitions.VCP_PBP_MODE, modeCode);
            });
            return ok;
        }

        public static bool SetSubInput(MonitorInfo info, byte inputCode)
        {
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TrySetVcp(handle, VcpDefinitions.VCP_SUB_INPUT, inputCode);
            });
            return ok;
        }

        public static bool SwapVideo(MonitorInfo info, uint swapValue)
        {
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TrySetVcp(handle, VcpDefinitions.VCP_SWAP_VIDEO, swapValue);
            });
            return ok;
        }

        public static bool SwapUsb(MonitorInfo info, uint swapValue)
        {
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TrySetVcp(handle, VcpDefinitions.VCP_SWAP_USB, swapValue);
            });
            return ok;
        }

        public static bool GetRawVcp(MonitorInfo info, byte code, out uint currentValue, out uint maxValue)
        {
            uint c = 0;
            uint m = 0;
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TryGetVcp(handle, code, out c, out m);
            });
            currentValue = c;
            maxValue = m;
            return ok;
        }

        public static bool SetRawVcp(MonitorInfo info, byte code, uint value)
        {
            bool ok = false;
            ExecuteWithMonitorHandle(info, delegate(IntPtr handle)
            {
                ok = TrySetVcp(handle, code, value);
            });
            return ok;
        }

        public static bool ApplyPreset(MonitorInfo info, PresetItem preset)
        {
            if (info == null || preset == null) return false;
            bool overallSuccess = true;

            if (preset.MainInput >= 0 && preset.MainInput <= 255)
            {
                if (!SetMainInput(info, (byte)preset.MainInput))
                {
                    overallSuccess = false;
                }
                Thread.Sleep(150);
            }

            if (preset.PbpMode >= 0 && preset.PbpMode <= 255)
            {
                if (!SetPbpMode(info, (byte)preset.PbpMode))
                {
                    overallSuccess = false;
                }
                Thread.Sleep(300);
            }

            bool turningOff = preset.PbpMode == 0x00;
            if (!turningOff && preset.SubInput >= 0 && preset.SubInput <= 255)
            {
                if (!SetSubInput(info, (byte)preset.SubInput))
                {
                    overallSuccess = false;
                }
                Thread.Sleep(100);
            }

            return overallSuccess;
        }

        private static bool ExecuteWithMonitorHandle(MonitorInfo target, Action<IntPtr> action)
        {
            if (target == null) return false;

            lock (_ddcLock)
            {
                bool executed = false;

                // Pass 1: match by exact DeviceName (e.g. \\.\DISPLAY1)
                EnumerateAndRun(delegate(string deviceName, NativeMethods.PHYSICAL_MONITOR pm)
                {
                    if (!executed && !string.IsNullOrEmpty(target.DeviceName) &&
                        string.Equals(deviceName, target.DeviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        action(pm.hPhysicalMonitor);
                        executed = true;
                        return false;
                    }
                    return true;
                });

                if (executed) return true;

                // Pass 2: fallback match by ModelName from CAPS (handles Windows display topology shifts after PBP)
                EnumerateAndRun(delegate(string deviceName, NativeMethods.PHYSICAL_MONITOR pm)
                {
                    if (!executed)
                    {
                        string caps = ReadCapabilitiesWithRetry(pm.hPhysicalMonitor);
                        ParsedCapabilities parsed = CapabilitiesParser.Parse(caps);
                        string candidateModel = !string.IsNullOrEmpty(parsed.Model)
                            ? parsed.Model
                            : (pm.szPhysicalMonitorDescription != null ? pm.szPhysicalMonitorDescription.Trim() : string.Empty);
                        if (string.Equals(candidateModel, target.ModelName, StringComparison.OrdinalIgnoreCase))
                        {
                            target.DeviceName = deviceName;
                            action(pm.hPhysicalMonitor);
                            executed = true;
                            return false;
                        }
                    }
                    return true;
                });

                return executed;
            }
        }

        private static void EnumerateAndRun(Func<string, NativeMethods.PHYSICAL_MONITOR, bool> visitor)
        {
            bool keepGoing = true;
            NativeMethods.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr hMonitor, IntPtr hdcMonitor, ref NativeMethods.RECT lprcMonitor, IntPtr dwData)
            {
                if (!keepGoing) return false;

                NativeMethods.MONITORINFOEX mi = new NativeMethods.MONITORINFOEX();
                mi.cbSize = Marshal.SizeOf(typeof(NativeMethods.MONITORINFOEX));
                string deviceName = string.Empty;
                if (NativeMethods.GetMonitorInfo(hMonitor, ref mi))
                {
                    deviceName = mi.szDevice ?? string.Empty;
                }

                uint count = 0;
                if (NativeMethods.GetNumberOfPhysicalMonitorsFromHMONITOR(hMonitor, ref count) && count > 0)
                {
                    NativeMethods.PHYSICAL_MONITOR[] arr = new NativeMethods.PHYSICAL_MONITOR[count];
                    if (NativeMethods.GetPhysicalMonitorsFromHMONITOR(hMonitor, count, arr))
                    {
                        try
                        {
                            for (int i = 0; i < arr.Length; i++)
                            {
                                if (!visitor(deviceName, arr[i]))
                                {
                                    keepGoing = false;
                                    break;
                                }
                            }
                        }
                        finally
                        {
                            NativeMethods.DestroyPhysicalMonitors(count, arr);
                        }
                    }
                }
                return keepGoing;
            }, IntPtr.Zero);
        }

        private static string ReadCapabilitiesWithRetry(IntPtr handle)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                uint len = 0;
                if (NativeMethods.GetCapabilitiesStringLength(handle, out len) && len > 0)
                {
                    StringBuilder sb = new StringBuilder((int)len);
                    if (NativeMethods.CapabilitiesRequestAndCapabilitiesReply(handle, sb, len))
                    {
                        return sb.ToString();
                    }
                }
                if (attempt == 0) Thread.Sleep(50);
            }
            return string.Empty;
        }

        private static bool TryGetVcp(IntPtr handle, byte code, out uint cur, out uint max)
        {
            cur = 0;
            max = 0;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                uint vct;
                if (NativeMethods.GetVCPFeatureAndVCPFeatureReply(handle, code, out vct, out cur, out max))
                {
                    return true;
                }
                if (attempt < 2) Thread.Sleep(60);
            }
            return false;
        }

        private static bool TrySetVcp(IntPtr handle, byte code, uint value)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                if (NativeMethods.SetVCPFeature(handle, code, value))
                {
                    return true;
                }
                if (attempt < 2) Thread.Sleep(60);
            }
            return false;
        }
    }
}
