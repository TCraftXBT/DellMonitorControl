using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace DellMonitorControl
{
    internal class DisplayOutputInfo
    {
        public int Index;
        public NativeMethods.LUID AdapterId;
        public uint TargetId;
        public uint OutputTechnology;
        public string FriendlyName;
        public string GdiDeviceName;
        public bool IsActive;

        public DisplayOutputInfo()
        {
            FriendlyName = string.Empty;
            GdiDeviceName = string.Empty;
        }

        public string Key
        {
            get
            {
                return DisplayOutputController.MakeTargetKey(AdapterId, TargetId);
            }
        }

        public string PortTypeName
        {
            get
            {
                return DisplayOutputController.GetTechnologyName(OutputTechnology);
            }
        }

        public string DisplayLabel
        {
            get
            {
                string name = !string.IsNullOrEmpty(FriendlyName) ? FriendlyName : string.Format("Display #{0}", Index);
                return string.Format("{0} ({1})", name, PortTypeName);
            }
        }
    }

    internal static class DisplayOutputController
    {
        private const int ERROR_SUCCESS = 0;

        public static string MakeTargetKey(NativeMethods.LUID adapterId, uint targetId)
        {
            return string.Format("{0}:{1}:{2}", adapterId.HighPart, adapterId.LowPart, targetId);
        }

        public static string MakeSourceKey(NativeMethods.LUID adapterId, uint sourceId)
        {
            return string.Format("{0}:{1}:{2}", adapterId.HighPart, adapterId.LowPart, sourceId);
        }

        public static string GetTechnologyName(uint tech)
        {
            switch (tech)
            {
                case 0: return "VGA";
                case 1: return "S-Video";
                case 2: return "Composite";
                case 3: return "Component";
                case 4: return "DVI";
                case 5: return "HDMI";
                case 6: return "LVDS";
                case 8: return "D-JPN";
                case 9: return "SDI";
                case 10: return "DisplayPort";
                case 11: return "DisplayPort (Embedded)";
                case 12: return "UDI";
                case 13: return "UDI (Embedded)";
                case 14: return "SDTV";
                case 15: return "Miracast";
                case 16: return "Indirect / Virtual";
                case 0x80000000: return "Internal";
                default: return string.Format("Port {0}", tech);
            }
        }

        public static List<DisplayOutputInfo> ScanDisplayOutputs()
        {
            List<DisplayOutputInfo> result = new List<DisplayOutputInfo>();
            NativeMethods.DISPLAYCONFIG_PATH_INFO[] paths;
            NativeMethods.DISPLAYCONFIG_MODE_INFO[] modes;
            if (!QueryPaths(NativeMethods.QDC_ALL_PATHS, out paths, out modes))
            {
                return result;
            }

            Dictionary<string, DisplayOutputInfo> map = new Dictionary<string, DisplayOutputInfo>();
            List<string> order = new List<string>();

            for (int i = 0; i < paths.Length; i++)
            {
                NativeMethods.DISPLAYCONFIG_PATH_INFO p = paths[i];
                if (!p.targetInfo.targetAvailable)
                {
                    continue;
                }

                string key = MakeTargetKey(p.targetInfo.adapterId, p.targetInfo.id);
                bool active = (p.flags & NativeMethods.DISPLAYCONFIG_PATH_ACTIVE) != 0;

                DisplayOutputInfo info;
                if (!map.TryGetValue(key, out info))
                {
                    info = new DisplayOutputInfo();
                    info.AdapterId = p.targetInfo.adapterId;
                    info.TargetId = p.targetInfo.id;
                    info.OutputTechnology = p.targetInfo.outputTechnology;
                    info.FriendlyName = QueryTargetFriendlyName(p.targetInfo.adapterId, p.targetInfo.id);
                    info.IsActive = active;
                    if (active)
                    {
                        info.GdiDeviceName = QuerySourceGdiName(p.sourceInfo.adapterId, p.sourceInfo.id);
                    }
                    map[key] = info;
                    order.Add(key);
                }
                else if (active && !info.IsActive)
                {
                    info.IsActive = true;
                    info.GdiDeviceName = QuerySourceGdiName(p.sourceInfo.adapterId, p.sourceInfo.id);
                }
            }

            for (int i = 0; i < order.Count; i++)
            {
                DisplayOutputInfo info = map[order[i]];
                info.Index = i + 1;
                result.Add(info);
            }

            return result;
        }

        public static bool Disconnect(DisplayOutputInfo target, out string errorMsg)
        {
            errorMsg = string.Empty;
            if (target == null)
            {
                errorMsg = "Invalid display target.";
                return false;
            }

            NativeMethods.DISPLAYCONFIG_PATH_INFO[] activePaths;
            NativeMethods.DISPLAYCONFIG_MODE_INFO[] activeModes;
            if (!QueryPaths(NativeMethods.QDC_ONLY_ACTIVE_PATHS, out activePaths, out activeModes))
            {
                errorMsg = "QueryDisplayConfig failed.";
                return false;
            }

            // Count distinct active targets for safety
            HashSet<string> activeTargets = new HashSet<string>();
            for (int i = 0; i < activePaths.Length; i++)
            {
                activeTargets.Add(MakeTargetKey(activePaths[i].targetInfo.adapterId, activePaths[i].targetInfo.id));
            }

            string targetKey = target.Key;
            if (!activeTargets.Contains(targetKey))
            {
                return true; // Already disconnected
            }

            if (activeTargets.Count <= 1)
            {
                errorMsg = L.T("output.err_last_active");
                return false;
            }

            List<NativeMethods.DISPLAYCONFIG_PATH_INFO> remaining = new List<NativeMethods.DISPLAYCONFIG_PATH_INFO>();
            for (int i = 0; i < activePaths.Length; i++)
            {
                NativeMethods.DISPLAYCONFIG_PATH_INFO p = activePaths[i];
                string k = MakeTargetKey(p.targetInfo.adapterId, p.targetInfo.id);
                if (k == targetKey)
                {
                    continue;
                }
                p.sourceInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                p.targetInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                remaining.Add(p);
            }

            return ApplyTopologyOrFallback(remaining.ToArray(), out errorMsg);
        }

        public static bool Reconnect(DisplayOutputInfo target, out string errorMsg)
        {
            errorMsg = string.Empty;
            if (target == null)
            {
                errorMsg = "Invalid display target.";
                return false;
            }

            NativeMethods.DISPLAYCONFIG_PATH_INFO[] allPaths;
            NativeMethods.DISPLAYCONFIG_MODE_INFO[] allModes;
            if (!QueryPaths(NativeMethods.QDC_ALL_PATHS, out allPaths, out allModes))
            {
                errorMsg = "QueryDisplayConfig failed.";
                return false;
            }

            List<NativeMethods.DISPLAYCONFIG_PATH_INFO> desired = new List<NativeMethods.DISPLAYCONFIG_PATH_INFO>();
            HashSet<string> usedSources = new HashSet<string>();
            HashSet<string> activeTargets = new HashSet<string>();

            for (int i = 0; i < allPaths.Length; i++)
            {
                NativeMethods.DISPLAYCONFIG_PATH_INFO p = allPaths[i];
                if ((p.flags & NativeMethods.DISPLAYCONFIG_PATH_ACTIVE) != 0)
                {
                    p.sourceInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                    p.targetInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                    desired.Add(p);
                    usedSources.Add(MakeSourceKey(p.sourceInfo.adapterId, p.sourceInfo.id));
                    activeTargets.Add(MakeTargetKey(p.targetInfo.adapterId, p.targetInfo.id));
                }
            }

            string targetKey = target.Key;
            if (activeTargets.Contains(targetKey))
            {
                return true; // Already active
            }

            // Pick a candidate path for target whose sourceId is unused on its adapter (extend desktop cleanly)
            int candidateIdx = -1;
            int fallbackIdx = -1;
            for (int i = 0; i < allPaths.Length; i++)
            {
                NativeMethods.DISPLAYCONFIG_PATH_INFO p = allPaths[i];
                if (!p.targetInfo.targetAvailable) continue;
                if (MakeTargetKey(p.targetInfo.adapterId, p.targetInfo.id) != targetKey) continue;

                if (fallbackIdx < 0) fallbackIdx = i;
                string srcKey = MakeSourceKey(p.sourceInfo.adapterId, p.sourceInfo.id);
                if (!usedSources.Contains(srcKey))
                {
                    candidateIdx = i;
                    break;
                }
            }

            int chosenIdx = candidateIdx >= 0 ? candidateIdx : fallbackIdx;
            if (chosenIdx < 0)
            {
                errorMsg = L.T("output.err_not_found");
                return false;
            }

            NativeMethods.DISPLAYCONFIG_PATH_INFO chosen = allPaths[chosenIdx];
            chosen.flags |= NativeMethods.DISPLAYCONFIG_PATH_ACTIVE;
            chosen.sourceInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
            chosen.targetInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
            desired.Add(chosen);

            return ApplyTopologyOrFallback(desired.ToArray(), out errorMsg);
        }

        public static bool ReconnectAll(out string errorMsg)
        {
            errorMsg = string.Empty;
            NativeMethods.DISPLAYCONFIG_PATH_INFO[] allPaths;
            NativeMethods.DISPLAYCONFIG_MODE_INFO[] allModes;
            if (!QueryPaths(NativeMethods.QDC_ALL_PATHS, out allPaths, out allModes))
            {
                errorMsg = "QueryDisplayConfig failed.";
                return false;
            }

            List<NativeMethods.DISPLAYCONFIG_PATH_INFO> desired = new List<NativeMethods.DISPLAYCONFIG_PATH_INFO>();
            HashSet<string> usedSources = new HashSet<string>();
            HashSet<string> includedTargets = new HashSet<string>();

            // Keep existing active paths first
            for (int i = 0; i < allPaths.Length; i++)
            {
                NativeMethods.DISPLAYCONFIG_PATH_INFO p = allPaths[i];
                if ((p.flags & NativeMethods.DISPLAYCONFIG_PATH_ACTIVE) != 0)
                {
                    p.sourceInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                    p.targetInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                    desired.Add(p);
                    usedSources.Add(MakeSourceKey(p.sourceInfo.adapterId, p.sourceInfo.id));
                    includedTargets.Add(MakeTargetKey(p.targetInfo.adapterId, p.targetInfo.id));
                }
            }

            // Activate every remaining available target using an unused sourceId
            for (int i = 0; i < allPaths.Length; i++)
            {
                NativeMethods.DISPLAYCONFIG_PATH_INFO p = allPaths[i];
                if (!p.targetInfo.targetAvailable) continue;

                string tKey = MakeTargetKey(p.targetInfo.adapterId, p.targetInfo.id);
                if (includedTargets.Contains(tKey)) continue;

                string sKey = MakeSourceKey(p.sourceInfo.adapterId, p.sourceInfo.id);
                if (usedSources.Contains(sKey)) continue;

                p.flags |= NativeMethods.DISPLAYCONFIG_PATH_ACTIVE;
                p.sourceInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                p.targetInfo.modeInfoIdx = NativeMethods.DISPLAYCONFIG_PATH_MODE_IDX_INVALID;
                desired.Add(p);
                usedSources.Add(sKey);
                includedTargets.Add(tKey);
            }

            if (desired.Count == 0)
            {
                errorMsg = L.T("output.err_not_found");
                return false;
            }

            return ApplyTopologyOrFallback(desired.ToArray(), out errorMsg);
        }

        private static bool ApplyTopologyOrFallback(NativeMethods.DISPLAYCONFIG_PATH_INFO[] paths, out string errorMsg)
        {
            errorMsg = string.Empty;

            // Attempt 1: Restore exact saved layout/positions from Windows display database (Windows 11 24H2 safe)
            uint flagsTopo = NativeMethods.SDC_APPLY | NativeMethods.SDC_TOPOLOGY_SUPPLIED | NativeMethods.SDC_ALLOW_PATH_ORDER_CHANGES;
            int rc = NativeMethods.SetDisplayConfig((uint)paths.Length, paths, 0, null, flagsTopo);
            if (rc == ERROR_SUCCESS)
            {
                return true;
            }

            // Attempt 2: Let Windows best-mode solver compute resolution/position and save to database
            uint flagsBest = NativeMethods.SDC_APPLY | NativeMethods.SDC_USE_SUPPLIED_DISPLAY_CONFIG | NativeMethods.SDC_ALLOW_CHANGES | NativeMethods.SDC_SAVE_TO_DATABASE;
            int rc2 = NativeMethods.SetDisplayConfig((uint)paths.Length, paths, 0, null, flagsBest);
            if (rc2 == ERROR_SUCCESS)
            {
                return true;
            }

            errorMsg = string.Format("SetDisplayConfig error ({0} / {1})", rc, rc2);
            return false;
        }

        private static bool QueryPaths(uint flags, out NativeMethods.DISPLAYCONFIG_PATH_INFO[] paths, out NativeMethods.DISPLAYCONFIG_MODE_INFO[] modes)
        {
            paths = new NativeMethods.DISPLAYCONFIG_PATH_INFO[0];
            modes = new NativeMethods.DISPLAYCONFIG_MODE_INFO[0];

            for (int attempt = 0; attempt < 3; attempt++)
            {
                uint pathCount;
                uint modeCount;
                int rc = NativeMethods.GetDisplayConfigBufferSizes(flags, out pathCount, out modeCount);
                if (rc != ERROR_SUCCESS) return false;
                if (pathCount == 0) return true;

                NativeMethods.DISPLAYCONFIG_PATH_INFO[] pArr = new NativeMethods.DISPLAYCONFIG_PATH_INFO[pathCount];
                NativeMethods.DISPLAYCONFIG_MODE_INFO[] mArr = new NativeMethods.DISPLAYCONFIG_MODE_INFO[modeCount];
                rc = NativeMethods.QueryDisplayConfig(flags, ref pathCount, pArr, ref modeCount, mArr, IntPtr.Zero);
                if (rc == ERROR_SUCCESS)
                {
                    if (pathCount < pArr.Length)
                    {
                        Array.Resize(ref pArr, (int)pathCount);
                    }
                    if (modeCount < mArr.Length)
                    {
                        Array.Resize(ref mArr, (int)modeCount);
                    }
                    paths = pArr;
                    modes = mArr;
                    return true;
                }
            }
            return false;
        }

        private static string QueryTargetFriendlyName(NativeMethods.LUID adapterId, uint targetId)
        {
            NativeMethods.DISPLAYCONFIG_TARGET_DEVICE_NAME tn = new NativeMethods.DISPLAYCONFIG_TARGET_DEVICE_NAME();
            tn.header.type = NativeMethods.DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME;
            tn.header.size = (uint)Marshal.SizeOf(typeof(NativeMethods.DISPLAYCONFIG_TARGET_DEVICE_NAME));
            tn.header.adapterId = adapterId;
            tn.header.id = targetId;

            if (NativeMethods.DisplayConfigGetDeviceInfo(ref tn) == ERROR_SUCCESS && !string.IsNullOrWhiteSpace(tn.monitorFriendlyDeviceName))
            {
                return tn.monitorFriendlyDeviceName.Trim();
            }
            return string.Empty;
        }

        private static string QuerySourceGdiName(NativeMethods.LUID adapterId, uint sourceId)
        {
            NativeMethods.DISPLAYCONFIG_SOURCE_DEVICE_NAME sn = new NativeMethods.DISPLAYCONFIG_SOURCE_DEVICE_NAME();
            sn.header.type = NativeMethods.DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME;
            sn.header.size = (uint)Marshal.SizeOf(typeof(NativeMethods.DISPLAYCONFIG_SOURCE_DEVICE_NAME));
            sn.header.adapterId = adapterId;
            sn.header.id = sourceId;

            if (NativeMethods.DisplayConfigGetDeviceInfo(ref sn) == ERROR_SUCCESS && !string.IsNullOrWhiteSpace(sn.viewGdiDeviceName))
            {
                return sn.viewGdiDeviceName.Trim();
            }
            return string.Empty;
        }
    }
}
