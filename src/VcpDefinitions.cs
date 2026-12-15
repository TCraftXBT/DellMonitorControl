using System;
using System.Collections.Generic;
using System.Globalization;

namespace DellMonitorControl
{
    internal static class VcpDefinitions
    {
        public const byte VCP_BRIGHTNESS = 0x10;
        public const byte VCP_INPUT_SOURCE = 0x60;
        public const byte VCP_SWAP_VIDEO = 0xE5;
        public const byte VCP_SWAP_USB = 0xE7;
        public const byte VCP_SUB_INPUT = 0xE8;
        public const byte VCP_PBP_MODE = 0xE9;

        public const byte PBP_ACTION_PIP_SIZE = 0x01;
        public const byte PBP_ACTION_PIP_POSITION = 0x02;

        private static readonly Dictionary<byte, string> InputNames = new Dictionary<byte, string>
        {
            { 0x01, "VGA / Analog 1" },
            { 0x02, "VGA / Analog 2" },
            { 0x03, "DVI 1" },
            { 0x04, "DVI 2" },
            { 0x05, "Composite 1" },
            { 0x06, "Composite 2" },
            { 0x07, "S-Video 1" },
            { 0x08, "S-Video 2" },
            { 0x09, "Tuner 1" },
            { 0x0A, "Tuner 2" },
            { 0x0B, "Tuner 3" },
            { 0x0C, "Component 1" },
            { 0x0D, "Component 2" },
            { 0x0E, "Component 3" },
            { 0x0F, "DisplayPort 1" },
            { 0x10, "DisplayPort 2" },
            { 0x11, "HDMI 1" },
            { 0x12, "HDMI 2" },
            { 0x13, "HDMI 3" },
            { 0x14, "HDMI 4" },
            { 0x19, "Thunderbolt / USB-C 2" },
            { 0x1B, "USB-C" },
            { 0x1C, "USB-C 2" }
        };

        private static readonly Dictionary<string, byte> InputAliases = new Dictionary<string, byte>(StringComparer.OrdinalIgnoreCase)
        {
            { "vga", 0x01 },
            { "vga1", 0x01 },
            { "analog", 0x01 },
            { "analog1", 0x01 },
            { "vga2", 0x02 },
            { "dvi", 0x03 },
            { "dvi1", 0x03 },
            { "dvi2", 0x04 },
            { "dp", 0x0F },
            { "dp1", 0x0F },
            { "displayport", 0x0F },
            { "displayport1", 0x0F },
            { "dp2", 0x10 },
            { "displayport2", 0x10 },
            { "hdmi", 0x11 },
            { "hdmi1", 0x11 },
            { "hdmi2", 0x12 },
            { "hdmi3", 0x13 },
            { "hdmi4", 0x14 },
            { "tb", 0x19 },
            { "thunderbolt", 0x19 },
            { "usbc", 0x1B },
            { "usb-c", 0x1B },
            { "typec", 0x1B },
            { "type-c", 0x1B },
            { "usbc2", 0x1C }
        };

        private static readonly Dictionary<byte, string> PbpLayoutKeys = new Dictionary<byte, string>
        {
            { 0x00, "pbp.off" },
            { 0x21, "pbp.pip_small" },
            { 0x22, "pbp.pip_large" },
            { 0x23, "pbp.pbp_alt" },
            { 0x24, "pbp.pbp_50" },
            { 0x25, "pbp.pbp_lg_sm" },
            { 0x26, "pbp.pbp_sm_lg" },
            { 0x31, "pbp.pbp_3" },
            { 0x41, "pbp.pbp_4" }
        };

        private static readonly Dictionary<byte, string> PbpActionKeys = new Dictionary<byte, string>
        {
            { 0x01, "action.pip_size" },
            { 0x02, "action.pip_pos" }
        };

        private static readonly Dictionary<string, byte> PbpAliases = new Dictionary<string, byte>(StringComparer.OrdinalIgnoreCase)
        {
            { "off", 0x00 },
            { "single", 0x00 },
            { "none", 0x00 },
            { "pip-small", 0x21 },
            { "pip_small", 0x21 },
            { "pipsmall", 0x21 },
            { "pip-large", 0x22 },
            { "pip_large", 0x22 },
            { "piplarge", 0x22 },
            { "pip", 0x21 },
            { "pbp", 0x24 },
            { "pbp-split", 0x24 },
            { "pbp50", 0x24 },
            { "pbp-alt", 0x23 },
            { "pip-size", 0x01 },
            { "pip-pos", 0x02 }
        };

        public static string GetInputName(byte code)
        {
            string name;
            if (InputNames.TryGetValue(code, out name))
            {
                return name;
            }
            return L.F("vcp.input_fallback", code);
        }

        public static string GetInputDisplayWithHex(byte code)
        {
            return string.Format("{0} (0x{1:X2})", GetInputName(code), code);
        }

        public static string GetPbpModeName(byte code)
        {
            string key;
            if (PbpLayoutKeys.TryGetValue(code, out key))
            {
                return L.T(key);
            }
            if (PbpActionKeys.TryGetValue(code, out key))
            {
                return L.T(key);
            }
            return L.F("vcp.mode_fallback", code);
        }

        public static string GetPbpDisplayWithHex(byte code)
        {
            return string.Format("{0} (0x{1:X2})", GetPbpModeName(code), code);
        }

        public static bool IsMomentaryPbpAction(byte code)
        {
            return code == PBP_ACTION_PIP_SIZE || code == PBP_ACTION_PIP_POSITION;
        }

        public static bool TryParseInputCode(string text, out byte code)
        {
            code = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            string trimmed = text.Trim();
            if (InputAliases.TryGetValue(trimmed, out code))
            {
                return true;
            }
            return TryParseByteHexOrDec(trimmed, out code);
        }

        public static bool TryParsePbpCode(string text, out byte code)
        {
            code = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            string trimmed = text.Trim();
            if (PbpAliases.TryGetValue(trimmed, out code))
            {
                return true;
            }
            return TryParseByteHexOrDec(trimmed, out code);
        }

        public static bool TryParseByteHexOrDec(string text, out byte value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            string s = text.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                return byte.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            }
            // If it contains hex letters A-F, parse as hex
            bool hasHexLetter = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if ((c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))
                {
                    hasHexLetter = true;
                    break;
                }
            }
            if (hasHexLetter)
            {
                return byte.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            }
            return byte.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        public static bool TryParseUIntHexOrDec(string text, out uint value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            string s = text.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                return uint.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            }
            bool hasHexLetter = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if ((c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))
                {
                    hasHexLetter = true;
                    break;
                }
            }
            if (hasHexLetter)
            {
                return uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            }
            return uint.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }

    internal class ParsedCapabilities
    {
        public string Model;
        public Dictionary<byte, List<byte>> VcpFeatures;

        public ParsedCapabilities()
        {
            Model = string.Empty;
            VcpFeatures = new Dictionary<byte, List<byte>>();
        }
    }

    internal static class CapabilitiesParser
    {
        public static ParsedCapabilities Parse(string caps)
        {
            ParsedCapabilities result = new ParsedCapabilities();
            if (string.IsNullOrWhiteSpace(caps))
            {
                return result;
            }

            result.Model = ExtractBalancedTag(caps, "model(");
            string vcpBody = ExtractBalancedTag(caps, "vcp(");
            if (!string.IsNullOrEmpty(vcpBody))
            {
                ParseVcpList(vcpBody, result.VcpFeatures);
            }
            return result;
        }

        private static string ExtractBalancedTag(string source, string tagWithParen)
        {
            int idx = source.IndexOf(tagWithParen, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
            {
                return string.Empty;
            }
            int start = idx + tagWithParen.Length;
            int depth = 1;
            int pos = start;
            while (pos < source.Length && depth > 0)
            {
                char c = source[pos];
                if (c == '(')
                {
                    depth++;
                }
                else if (c == ')')
                {
                    depth--;
                    if (depth == 0)
                    {
                        break;
                    }
                }
                pos++;
            }
            if (pos > start)
            {
                return source.Substring(start, pos - start).Trim();
            }
            return string.Empty;
        }

        private static void ParseVcpList(string vcpBody, Dictionary<byte, List<byte>> target)
        {
            int i = 0;
            int len = vcpBody.Length;
            byte? lastCode = null;

            while (i < len)
            {
                char c = vcpBody[i];
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                if (c == '(')
                {
                    i++;
                    int depth = 1;
                    int valStart = i;
                    while (i < len && depth > 0)
                    {
                        if (vcpBody[i] == '(') depth++;
                        else if (vcpBody[i] == ')') depth--;
                        if (depth > 0) i++;
                    }
                    string inner = vcpBody.Substring(valStart, i - valStart);
                    if (i < len && vcpBody[i] == ')')
                    {
                        i++;
                    }
                    if (lastCode.HasValue)
                    {
                        List<byte> vals = target[lastCode.Value];
                        string[] parts = inner.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int p = 0; p < parts.Length; p++)
                        {
                            byte val;
                            if (byte.TryParse(parts[p], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out val))
                            {
                                if (!vals.Contains(val))
                                {
                                    vals.Add(val);
                                }
                            }
                        }
                    }
                }
                else
                {
                    int tokStart = i;
                    while (i < len && !char.IsWhiteSpace(vcpBody[i]) && vcpBody[i] != '(' && vcpBody[i] != ')')
                    {
                        i++;
                    }
                    string token = vcpBody.Substring(tokStart, i - tokStart);
                    byte code;
                    if (byte.TryParse(token, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                    {
                        if (!target.ContainsKey(code))
                        {
                            target[code] = new List<byte>();
                        }
                        lastCode = code;
                    }
                    else
                    {
                        lastCode = null;
                    }
                }
            }
        }
    }
}
