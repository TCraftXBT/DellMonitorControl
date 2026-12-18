using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace DellMonitorControl
{
    internal static class Program
    {
        private const string SingleInstanceMutexName = "Local\\DellMonitorControl_SingleInstance_v1";
        private const string ShowExistingMessageName = "DellMonitorControl_ShowExistingWindow_v1";

        [STAThread]
        public static int Main(string[] args)
        {
            NativeMethods.EnableDpiAwareness();

            AppConfig config = ConfigManager.Load();
            string langOverride = ExtractLangArg(args);
            L.SetLanguage(!string.IsNullOrEmpty(langOverride) ? langOverride : config.Language);

            if (IsCliInvocation(args))
            {
                return RunCli(args, config);
            }

            bool startMinimized = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--minimized", StringComparison.OrdinalIgnoreCase))
                    {
                        startMinimized = true;
                    }
                }
            }

            uint showMsg = NativeMethods.RegisterWindowMessage(ShowExistingMessageName);
            bool createdNew;
            using (Mutex mutex = new Mutex(true, SingleInstanceMutexName, out createdNew))
            {
                if (!createdNew)
                {
                    if (showMsg != 0)
                    {
                        NativeMethods.PostMessage(new IntPtr(NativeMethods.HWND_BROADCAST), showMsg, IntPtr.Zero, IntPtr.Zero);
                    }
                    return 0;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm(startMinimized, showMsg, langOverride));
                return 0;
            }
        }

        private static string ExtractLangArg(string[] args)
        {
            if (args == null) return null;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], "--lang", StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }
            return null;
        }

        private static bool IsCliInvocation(string[] args)
        {
            if (args == null || args.Length == 0) return false;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (string.Equals(a, "--lang", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    i++;
                    continue;
                }
                return true;
            }
            return false;
        }

        private static void EnsureConsoleAttached()
        {
            try
            {
                if (!Console.IsOutputRedirected)
                {
                    NativeMethods.AttachConsole(NativeMethods.ATTACH_PARENT_PROCESS);
                }
            }
            catch
            {
            }
        }

        private static int RunCli(string[] args, AppConfig config)
        {
            EnsureConsoleAttached();

            bool showHelp = false;
            bool listOnly = false;
            bool outputsOnly = false;
            string disconnectArg = null;
            string reconnectArg = null;
            string monitorFilter = null;
            string inputArg = null;
            string pbpArg = null;
            string subArg = null;
            bool swapVideo = false;
            bool swapUsb = false;
            string presetName = null;
            string vcpCodeArg = null;
            string vcpValArg = null;

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (arg == "-h" || arg == "--help" || arg == "/?")
                {
                    showHelp = true;
                }
                else if (string.Equals(arg, "--list", StringComparison.OrdinalIgnoreCase))
                {
                    listOnly = true;
                }
                else if (string.Equals(arg, "--outputs", StringComparison.OrdinalIgnoreCase))
                {
                    outputsOnly = true;
                }
                else if (string.Equals(arg, "--disconnect", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    disconnectArg = args[++i];
                }
                else if (string.Equals(arg, "--reconnect", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    reconnectArg = args[++i];
                }
                else if (string.Equals(arg, "--lang", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    L.SetLanguage(args[++i]);
                }
                else if (string.Equals(arg, "--monitor", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    monitorFilter = args[++i];
                }
                else if (string.Equals(arg, "--input", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    inputArg = args[++i];
                }
                else if (string.Equals(arg, "--pbp", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    pbpArg = args[++i];
                }
                else if (string.Equals(arg, "--sub", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    subArg = args[++i];
                }
                else if (string.Equals(arg, "--swap-video", StringComparison.OrdinalIgnoreCase))
                {
                    swapVideo = true;
                }
                else if (string.Equals(arg, "--swap-usb", StringComparison.OrdinalIgnoreCase))
                {
                    swapUsb = true;
                }
                else if (string.Equals(arg, "--preset", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    presetName = args[++i];
                }
                else if (string.Equals(arg, "--vcp", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    vcpCodeArg = args[++i];
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                    {
                        vcpValArg = args[++i];
                    }
                }
                else
                {
                    Console.WriteLine(L.F("cli.unknown_arg", arg));
                    PrintHelp();
                    return 1;
                }
            }

            if (showHelp)
            {
                PrintHelp();
                return 0;
            }

            if (outputsOnly)
            {
                PrintDisplayOutputs(DisplayOutputController.ScanDisplayOutputs());
                return 0;
            }

            if (disconnectArg != null)
            {
                List<DisplayOutputInfo> outs = DisplayOutputController.ScanDisplayOutputs();
                DisplayOutputInfo matched = ResolveDisplayOutput(outs, disconnectArg);
                if (matched == null)
                {
                    Console.WriteLine(L.F("cli.output_not_found", disconnectArg));
                    return 1;
                }
                string err;
                bool ok = DisplayOutputController.Disconnect(matched, out err);
                Console.WriteLine(ok
                    ? string.Format("Disconnected: {0}", matched.DisplayLabel)
                    : string.Format("Disconnect failed ({0}): {1}", matched.DisplayLabel, err));
                return ok ? 0 : 1;
            }

            if (reconnectArg != null)
            {
                string err;
                if (string.Equals(reconnectArg, "all", StringComparison.OrdinalIgnoreCase))
                {
                    bool okAll = DisplayOutputController.ReconnectAll(out err);
                    Console.WriteLine(okAll ? "Reconnected all displays." : "Reconnect all failed: " + err);
                    return okAll ? 0 : 1;
                }
                List<DisplayOutputInfo> outs = DisplayOutputController.ScanDisplayOutputs();
                DisplayOutputInfo matched = ResolveDisplayOutput(outs, reconnectArg);
                if (matched == null)
                {
                    Console.WriteLine(L.F("cli.output_not_found", reconnectArg));
                    return 1;
                }
                bool ok = DisplayOutputController.Reconnect(matched, out err);
                Console.WriteLine(ok
                    ? string.Format("Reconnected: {0}", matched.DisplayLabel)
                    : string.Format("Reconnect failed ({0}): {1}", matched.DisplayLabel, err));
                return ok ? 0 : 1;
            }

            List<MonitorInfo> monitors = DdcController.ScanMonitors();
            if (listOnly)
            {
                PrintMonitors(monitors);
                PrintDisplayOutputs(DisplayOutputController.ScanDisplayOutputs());
                return 0;
            }

            if (!string.IsNullOrEmpty(presetName))
            {
                PresetItem foundPreset = null;
                for (int i = 0; i < config.Presets.Count; i++)
                {
                    if (string.Equals(config.Presets[i].Name, presetName, StringComparison.OrdinalIgnoreCase))
                    {
                        foundPreset = config.Presets[i];
                        break;
                    }
                }
                if (foundPreset == null)
                {
                    Console.WriteLine(L.F("cli.preset_not_found", presetName));
                    return 1;
                }
                MonitorInfo presetTarget = ResolveMonitor(monitors, !string.IsNullOrEmpty(monitorFilter) ? monitorFilter : foundPreset.MonitorModel, false);
                if (presetTarget == null)
                {
                    Console.WriteLine(L.T("cli.monitor_not_found"));
                    return 1;
                }
                bool presetOk = DdcController.ApplyPreset(presetTarget, foundPreset);
                Console.WriteLine(presetOk ? L.F("cli.preset_ok", foundPreset.Name) : L.T("cli.preset_fail"));
                return presetOk ? 0 : 1;
            }

            bool needPbpSupport = pbpArg != null || subArg != null || swapVideo || swapUsb;
            MonitorInfo target = ResolveMonitor(monitors, monitorFilter, needPbpSupport);
            if (target == null)
            {
                Console.WriteLine(L.T("cli.monitor_not_found"));
                return 1;
            }

            bool executedAny = false;
            bool allOk = true;

            if (vcpCodeArg != null)
            {
                executedAny = true;
                byte code;
                if (!VcpDefinitions.TryParseByteHexOrDec(vcpCodeArg, out code))
                {
                    Console.WriteLine(L.F("cli.bad_vcp_code", vcpCodeArg));
                    return 1;
                }
                if (vcpValArg != null)
                {
                    uint val;
                    if (!VcpDefinitions.TryParseUIntHexOrDec(vcpValArg, out val))
                    {
                        Console.WriteLine(L.F("cli.bad_vcp_val", vcpValArg));
                        return 1;
                    }
                    bool ok = DdcController.SetRawVcp(target, code, val);
                    Console.WriteLine(string.Format("[{0}] Set VCP 0x{1:X2} = 0x{2:X} -> {3}", target.ModelName, code, val, ok ? "OK" : "FAILED"));
                    allOk &= ok;
                }
                else
                {
                    uint cur, max;
                    bool ok = DdcController.GetRawVcp(target, code, out cur, out max);
                    Console.WriteLine(ok
                        ? string.Format("[{0}] Get VCP 0x{1:X2}: cur=0x{2:X} ({2}), max=0x{3:X} ({3})", target.ModelName, code, cur, max)
                        : string.Format("[{0}] Get VCP 0x{1:X2} -> FAILED", target.ModelName, code));
                    allOk &= ok;
                }
            }

            if (inputArg != null)
            {
                executedAny = true;
                byte code;
                if (!VcpDefinitions.TryParseInputCode(inputArg, out code))
                {
                    Console.WriteLine(L.F("cli.bad_input", inputArg));
                    return 1;
                }
                bool ok = DdcController.SetMainInput(target, code);
                Console.WriteLine(string.Format("[{0}] Main Input -> {1}: {2}", target.ModelName, VcpDefinitions.GetInputDisplayWithHex(code), ok ? "OK" : "FAILED"));
                allOk &= ok;
                Thread.Sleep(150);
            }

            if (pbpArg != null)
            {
                executedAny = true;
                byte mode;
                if (!VcpDefinitions.TryParsePbpCode(pbpArg, out mode))
                {
                    Console.WriteLine(L.F("cli.bad_pbp", pbpArg));
                    return 1;
                }
                bool ok = DdcController.SetPbpMode(target, mode);
                Console.WriteLine(string.Format("[{0}] PBP/PIP -> {1}: {2}", target.ModelName, VcpDefinitions.GetPbpDisplayWithHex(mode), ok ? "OK" : "FAILED"));
                allOk &= ok;
                Thread.Sleep(300);
            }

            if (subArg != null)
            {
                executedAny = true;
                byte code;
                if (!VcpDefinitions.TryParseInputCode(subArg, out code))
                {
                    Console.WriteLine(L.F("cli.bad_sub", subArg));
                    return 1;
                }
                bool ok = DdcController.SetSubInput(target, code);
                Console.WriteLine(string.Format("[{0}] Sub Input -> {1}: {2}", target.ModelName, VcpDefinitions.GetInputDisplayWithHex(code), ok ? "OK" : "FAILED"));
                allOk &= ok;
            }

            if (swapVideo)
            {
                executedAny = true;
                bool ok = DdcController.SwapVideo(target, config.SwapVideoValue);
                Console.WriteLine(string.Format("[{0}] Swap Video (0x{1:X4}): {2}", target.ModelName, config.SwapVideoValue, ok ? "OK" : "FAILED"));
                allOk &= ok;
            }

            if (swapUsb)
            {
                executedAny = true;
                bool ok = DdcController.SwapUsb(target, config.SwapUsbValue);
                Console.WriteLine(string.Format("[{0}] Swap USB KVM (0x{1:X4}): {2}", target.ModelName, config.SwapUsbValue, ok ? "OK" : "FAILED"));
                allOk &= ok;
            }

            if (!executedAny)
            {
                PrintHelp();
                return 1;
            }

            return allOk ? 0 : 1;
        }

        private static MonitorInfo ResolveMonitor(List<MonitorInfo> monitors, string filter, bool preferPbpCapable)
        {
            if (monitors == null || monitors.Count == 0) return null;

            if (!string.IsNullOrEmpty(filter))
            {
                int idx;
                if (int.TryParse(filter, out idx))
                {
                    for (int i = 0; i < monitors.Count; i++)
                    {
                        if (monitors[i].Index == idx) return monitors[i];
                    }
                }
                for (int i = 0; i < monitors.Count; i++)
                {
                    if (monitors[i].ModelName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        monitors[i].Description.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        monitors[i].DeviceName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return monitors[i];
                    }
                }
                return null;
            }

            if (preferPbpCapable)
            {
                for (int i = 0; i < monitors.Count; i++)
                {
                    if (monitors[i].SupportedPbpModes.Count > 0) return monitors[i];
                }
            }
            return monitors[0];
        }

        private static void PrintMonitors(List<MonitorInfo> monitors)
        {
            if (monitors.Count == 0)
            {
                Console.WriteLine(L.T("cli.no_monitors"));
                return;
            }

            for (int i = 0; i < monitors.Count; i++)
            {
                MonitorInfo m = monitors[i];
                Console.WriteLine(string.Format("[{0}] {1} | {2} | {3}x{4}{5}",
                    m.Index, m.ModelName, m.DeviceName, m.Width, m.Height, m.IsPrimary ? " (Primary)" : ""));
                Console.WriteLine(string.Format("    DDC/CI: {0}", m.DdcSupported ? "Supported" : "Unavailable"));

                List<string> inputs = new List<string>();
                for (int j = 0; j < m.SupportedInputs.Count; j++)
                {
                    inputs.Add(VcpDefinitions.GetInputDisplayWithHex(m.SupportedInputs[j]));
                }
                Console.WriteLine("    Supported Inputs (0x60): " + string.Join(", ", inputs.ToArray()));
                Console.WriteLine("    Current Main Input:      " + (m.CurrentMainInput.HasValue ? VcpDefinitions.GetInputDisplayWithHex(m.CurrentMainInput.Value) : "N/A"));

                if (m.SupportedPbpModes.Count > 0 || m.SupportsSubInput)
                {
                    List<string> pbps = new List<string>();
                    for (int j = 0; j < m.SupportedPbpModes.Count; j++)
                    {
                        pbps.Add(VcpDefinitions.GetPbpDisplayWithHex(m.SupportedPbpModes[j]));
                    }
                    Console.WriteLine("    Supported PBP/PIP (0xE9):" + (pbps.Count > 0 ? " " + string.Join(", ", pbps.ToArray()) : " None"));
                    Console.WriteLine("    Current PBP/PIP:         " + (m.CurrentPbpMode.HasValue ? VcpDefinitions.GetPbpDisplayWithHex(m.CurrentPbpMode.Value) : "N/A"));
                    Console.WriteLine("    Current Sub Input (0xE8):" + (m.CurrentSubInput.HasValue ? " " + VcpDefinitions.GetInputDisplayWithHex(m.CurrentSubInput.Value) : " N/A"));
                    Console.WriteLine(string.Format("    Extra Actions:           SwapVideo(0xE5)={0}, SwapUSB(0xE7)={1}, PipSize={2}, PipPos={3}",
                        m.SupportsSwapVideo, m.SupportsSwapUsb, m.SupportsPipSizeToggle, m.SupportsPipPositionCycle));
                }
                else
                {
                    Console.WriteLine("    PBP/PIP:                 Not supported");
                }
                Console.WriteLine();
            }
        }

        private static DisplayOutputInfo ResolveDisplayOutput(List<DisplayOutputInfo> outputs, string filter)
        {
            if (outputs == null || outputs.Count == 0 || string.IsNullOrEmpty(filter)) return null;
            int idx;
            if (int.TryParse(filter, out idx))
            {
                for (int i = 0; i < outputs.Count; i++)
                {
                    if (outputs[i].Index == idx) return outputs[i];
                }
            }
            for (int i = 0; i < outputs.Count; i++)
            {
                if (outputs[i].FriendlyName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    outputs[i].GdiDeviceName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    outputs[i].PortTypeName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return outputs[i];
                }
            }
            return null;
        }

        private static void PrintDisplayOutputs(List<DisplayOutputInfo> outputs)
        {
            Console.WriteLine("=== Windows Display Outputs ===");
            if (outputs == null || outputs.Count == 0)
            {
                Console.WriteLine("  (none)");
                return;
            }
            for (int i = 0; i < outputs.Count; i++)
            {
                DisplayOutputInfo o = outputs[i];
                Console.WriteLine(string.Format("  [{0}] {1} | Status={2}{3}",
                    o.Index,
                    o.DisplayLabel,
                    o.IsActive ? "Active" : "Disconnected",
                    string.IsNullOrEmpty(o.GdiDeviceName) ? string.Empty : " | " + o.GdiDeviceName));
            }
            Console.WriteLine();
        }

        private static void PrintHelp()
        {
            Console.WriteLine(L.T("cli.help_header"));
            Console.WriteLine();
            Console.WriteLine(L.T("cli.help_usage"));
            Console.WriteLine(L.T("cli.help_gui"));
            Console.WriteLine(L.T("cli.help_min"));
            Console.WriteLine(L.T("cli.help_list"));
            Console.WriteLine(L.T("cli.help_opts_line"));
            Console.WriteLine();
            Console.WriteLine(L.T("cli.help_opts"));
            Console.WriteLine(L.T("cli.help_mon"));
            Console.WriteLine(L.T("cli.help_input"));
            Console.WriteLine(L.T("cli.help_pbp"));
            Console.WriteLine(L.T("cli.help_sub"));
            Console.WriteLine(L.T("cli.help_swap_v"));
            Console.WriteLine(L.T("cli.help_swap_u"));
            Console.WriteLine(L.T("cli.help_preset"));
            Console.WriteLine(L.T("cli.help_vcp"));
            Console.WriteLine(L.T("cli.help_outputs"));
            Console.WriteLine(L.T("cli.help_disconnect"));
            Console.WriteLine(L.T("cli.help_reconnect"));
            Console.WriteLine(L.T("cli.help_lang"));
        }
    }
}
