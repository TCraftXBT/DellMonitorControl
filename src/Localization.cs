using System;
using System.Collections.Generic;
using System.Globalization;

namespace DellMonitorControl
{
    internal static class L
    {
        public const string LangAuto = "auto";
        public const string LangZhCN = "zh-CN";
        public const string LangZhTW = "zh-TW";
        public const string LangEn = "en";

        private static string _currentLang = LangZhCN;

        private static readonly Dictionary<string, string> ZhCN = new Dictionary<string, string>
        {
            { "app.title", "Dell 显示器控制中心" },
            { "header.monitor", "显示器" },
            { "header.refresh", "刷新" },
            { "header.debug", "高级 VCP" },
            { "footer.minimize_tray", "关闭时最小化到托盘" },
            { "footer.autostart", "开机自启动" },
            { "footer.lang", "语言:" },
            { "status.scanning", "正在扫描显示器..." },
            { "status.scanning_caps", "正在扫描显示器 DDC/CI 能力..." },
            { "status.refreshing", "正在刷新显示器状态..." },
            { "status.scan_failed", "扫描失败: {0}" },
            { "status.no_ddc_monitor", "未检测到支持 DDC/CI 的显示器。" },
            { "status.ready_count", "已就绪 · 检测到 {0} 台显示器" },
            { "status.autostart_failed", "更新开机自启失败。" },
            { "status.executing", "正在执行: {0} ..." },
            { "status.done", "已完成: {0}" },
            { "status.failed_ddc", "{0} 失败（请确认显示器已开启 DDC/CI）" },
            { "status.error", "{0} 出错: {1}" },
            { "status.preset_monitor_not_found", "未找到预设对应的显示器: {0}" },
            { "status.applying_preset", "正在应用预设: {0} ..." },
            { "status.applied_preset", "已应用预设: {0}" },
            { "status.preset_error", "应用预设出错: {0}" },
            { "status.preset_partial", "部分设置未能生效，请检查显示器连接与 DDC/CI。" },
            { "status.preset_saved", "已保存预设: {0}" },
            { "status.preset_updated", "已更新预设: {0}" },
            { "status.preset_deleted", "已删除预设: {0}" },
            { "status.hotkey_conflict", "部分热键已被其他程序占用: {0}" },

            { "card.main_input", "主画面输入源 (VCP 0x60)" },
            { "card.pbp", "PBP / PIP 分屏模式 (VCP 0xE9)" },
            { "card.sub_input", "副画面输入源 (VCP 0xE8)" },
            { "card.presets", "快捷场景与全局热键" },
            { "card.add_preset", "+ 保存当前为预设" },
            { "card.outputs", "本机显示输出信号 (Windows 断开 / 重连)" },
            { "output.reconnect_all", "全部重连" },
            { "output.active", "● 输出中" },
            { "output.disconnected", "○ 已断开" },
            { "output.btn_disconnect", "断开信号" },
            { "output.btn_reconnect", "重新连接" },
            { "output.empty", "未检测到本机显示输出。" },
            { "output.single_hint", "仅剩 1 路活动输出，无法断开" },
            { "output.err_last_active", "不能断开最后一个活动显示器，否则将导致无画面。" },
            { "output.err_not_found", "未找到对应的显示输出通道。" },
            { "output.act_disconnect", "断开显示输出 -> {0}" },
            { "output.act_reconnect", "重新连接显示输出 -> {0}" },
            { "output.act_reconnect_all", "重新连接全部显示输出" },
            { "tray.outputs", "本机显示输出 (断开 / 重连)" },
            { "tray.output_disconnect", "断开: {0}" },
            { "tray.output_reconnect", "重连: {0}" },
            { "cli.help_outputs", "  --outputs               列出本机所有 Windows 显示输出（含已断开）" },
            { "cli.help_disconnect", "  --disconnect <序号|名>  停止本机向指定显示器输出信号（如 P3421W）" },
            { "cli.help_reconnect", "  --reconnect <序号|名|all> 重新连接已断开的显示器（或 all 重连全部）" },
            { "cli.output_not_found", "未找到匹配的显示输出: {0}" },

            { "hint.no_monitor", "无显示器" },
            { "hint.current", "当前: {0}" },
            { "hint.current_single", "当前: {0} (单屏模式下未启用)" },
            { "hint.unread", "未读出当前值" },
            { "hint.ddc_no_resp", "DDC/CI 未响应" },
            { "hint.unsupported", "不支持" },
            { "hint.pbp_unsupported_msg", "当前显示器不支持 PBP / PIP 分屏控制（请在上方切换到支持的显示器，如 P3421W）。" },
            { "hint.presets_empty", "暂无快捷预设。点击右上角「+ 保存当前为预设」即可一键还原任意单屏 / PBP 组合并绑定热键。" },

            { "action.switch_main", "切换主输入 -> {0}" },
            { "action.switch_pbp", "切换模式 -> {0}" },
            { "action.switch_sub", "切换副输入 -> {0}" },
            { "action.swap_video", "交换主/副画面" },
            { "action.swap_usb", "切换 USB KVM" },
            { "action.pip_size", "切换 PIP 大小" },
            { "action.pip_pos", "切换 PIP 位置" },
            { "action.apply", "应用" },
            { "action.edit", "编辑" },
            { "action.delete_short", "删" },

            { "tray.main_input", "主画面输入 (0x60)" },
            { "tray.pbp_mode", "PBP / PIP 模式 (0xE9)" },
            { "tray.sub_input", "副画面输入 (0xE8)" },
            { "tray.preset_prefix", "预设: {0}" },
            { "tray.preset_hotkey", "预设: {0} ({1})" },
            { "tray.refresh", "刷新显示器" },
            { "tray.open", "打开主界面" },
            { "tray.exit", "退出" },

            { "monitor.primary_tag", " · 主屏" },
            { "vcp.input_fallback", "输入 0x{0:X2}" },
            { "vcp.mode_fallback", "模式 0x{0:X2}" },
            { "pbp.off", "关闭 (单屏)" },
            { "pbp.pip_small", "PIP 小窗口" },
            { "pbp.pip_large", "PIP 大窗口" },
            { "pbp.pbp_alt", "PBP 分屏 (Alt)" },
            { "pbp.pbp_50", "PBP 分屏 (50/50)" },
            { "pbp.pbp_lg_sm", "PBP 分屏 (大/小)" },
            { "pbp.pbp_sm_lg", "PBP 分屏 (小/大)" },
            { "pbp.pbp_3", "PBP 三分屏" },
            { "pbp.pbp_4", "PBP 四分屏" },

            { "preset.default_name", "场景 {0}" },
            { "preset.sum_main", "主:" },
            { "preset.sum_sub", "副:" },
            { "preset.sum_none", "未指定动作" },
            { "hotkey.none", "无" },

            { "dlg.preset.title_new", "新建快捷预设" },
            { "dlg.preset.title_edit", "编辑快捷预设" },
            { "dlg.preset.name", "预设名称" },
            { "dlg.preset.monitor", "目标显示器" },
            { "dlg.preset.main", "主画面输入" },
            { "dlg.preset.pbp", "PBP/PIP 模式" },
            { "dlg.preset.sub", "副画面输入" },
            { "dlg.preset.hotkey", "全局热键" },
            { "dlg.preset.hotkey_prompt", "点击此处后按快捷键..." },
            { "dlg.preset.clear", "清除" },
            { "dlg.preset.cancel", "取消" },
            { "dlg.preset.save", "保存" },
            { "dlg.preset.unchanged", "不修改" },
            { "dlg.preset.hk_need_mod", "请至少搭配一个修饰键（Ctrl、Alt 或 Shift）。" },
            { "dlg.preset.hk_title", "热键提示" },
            { "dlg.preset.need_name", "请输入预设名称。" },
            { "dlg.preset.need_action", "请至少选择一项要切换的参数（主输入源、PBP/PIP 或副输入源）。" },
            { "dlg.common.tip", "提示" },

            { "dlg.debug.title", "高级 VCP 诊断与自定义指令" },
            { "dlg.debug.current_mon", "当前显示器: {0} ({1})" },
            { "dlg.debug.no_mon", "未检测到显示器" },
            { "dlg.debug.caps_label", "DDC/CI Capabilities & 当前 VCP 状态:" },
            { "dlg.debug.no_mon_detail", "未检测到可用显示器。" },
            { "dlg.debug.raw_empty", "(空)" },
            { "dlg.debug.raw_unavail", "不支持 / 未读取" },
            { "dlg.debug.raw_title", "自定义 VCP 读写测试 (十六进制，例如 0x60 / 0x1B)" },
            { "dlg.debug.vcp_code", "VCP 码:" },
            { "dlg.debug.vcp_val", "值:" },
            { "dlg.debug.read", "读取" },
            { "dlg.debug.write", "发送写入" },
            { "dlg.debug.raw_warn", "提示：写入非法 VCP 可能导致显示器黑屏数秒，请谨慎操作。" },
            { "dlg.debug.swap_title", "Dell Swap 指令参数配置 (不同固件机型如不生效可在此微调)" },
            { "dlg.debug.swap_video", "交换视频 (0xE5):" },
            { "dlg.debug.swap_usb", "切换 USB (0xE7):" },
            { "dlg.debug.close", "关闭" },
            { "dlg.debug.bad_code", "VCP 码格式无效，请输入如 0x60。" },
            { "dlg.debug.bad_val", "值格式无效，请输入如 0x1B 或 0xF001。" },
            { "dlg.debug.read_ok", "读取 0x{0:X2} 成功: 当前=0x{1:X} ({1}), 最大=0x{2:X} ({2})" },
            { "dlg.debug.read_fail", "读取 0x{0:X2} 失败（可能显示器不支持该 VCP 码）。" },
            { "dlg.debug.write_ok", "写入 0x{0:X2} = 0x{1:X} 成功。" },
            { "dlg.debug.write_fail", "写入 0x{0:X2} = 0x{1:X} 失败。" },
            { "dlg.debug.swap_bad", "Swap 指令值格式无效，请输入十六进制值（例如 0xF001、0xFF00）。" },
            { "dlg.debug.swap_bad_title", "格式错误" },
            { "dlg.debug.swap_saved", "已保存 Swap 参数: 视频=0x{0:X4}, USB=0x{1:X4}" },

            { "cli.unknown_arg", "未知参数或缺少参数值: {0}" },
            { "cli.preset_not_found", "未找到预设: {0}" },
            { "cli.monitor_not_found", "未找到匹配的显示器。请使用 --list 查看可用显示器。" },
            { "cli.preset_ok", "已应用预设: {0}" },
            { "cli.preset_fail", "应用预设失败。" },
            { "cli.bad_vcp_code", "无效的 VCP 码: {0}" },
            { "cli.bad_vcp_val", "无效的 VCP 值: {0}" },
            { "cli.bad_input", "无法识别的输入源: {0}" },
            { "cli.bad_pbp", "无法识别的 PBP/PIP 模式: {0}" },
            { "cli.bad_sub", "无法识别的副输入源: {0}" },
            { "cli.no_monitors", "未检测到显示器。" },
            { "cli.help_header", "DellMonitorControl - Dell 显示器 DDC/CI 输入源 & PBP/PIP 控制工具" },
            { "cli.help_usage", "用法:" },
            { "cli.help_gui", "  DellMonitorControl.exe                     启动图形界面" },
            { "cli.help_min", "  DellMonitorControl.exe --minimized         启动并最小化到系统托盘" },
            { "cli.help_list", "  DellMonitorControl.exe --list              列出所有显示器及支持的输入源 / PBP 模式" },
            { "cli.help_opts_line", "  DellMonitorControl.exe [选项]" },
            { "cli.help_opts", "命令行控制选项:" },
            { "cli.help_mon", "  --monitor <序号|型号>   指定目标显示器（如 2 或 P3421W）" },
            { "cli.help_input", "  --input <名称|0x码>     设置主画面输入源 (usbc, dp1, dp2, hdmi1, hdmi2, vga, 0x1B)" },
            { "cli.help_pbp", "  --pbp <模式|0x码>       设置 PBP/PIP 模式 (off, pip-small, pip-large, pbp, pip-size, pip-pos, 0x24)" },
            { "cli.help_sub", "  --sub <名称|0x码>       设置副画面输入源 (同 --input)" },
            { "cli.help_swap_v", "  --swap-video            交换主/副画面输入源 (VCP 0xE5)" },
            { "cli.help_swap_u", "  --swap-usb              切换 USB KVM 上行接口 (VCP 0xE7)" },
            { "cli.help_preset", "  --preset <名称>         应用已保存的快捷预设" },
            { "cli.help_vcp", "  --vcp <码> [值]         读取或写入原始 VCP 码（十六进制）" },
            { "cli.help_lang", "  --lang <en|zh-CN|zh-TW> 指定界面或命令行输出语言" }
        };

        private static readonly Dictionary<string, string> ZhTW = new Dictionary<string, string>
        {
            { "app.title", "Dell 顯示器控制中心" },
            { "header.monitor", "顯示器" },
            { "header.refresh", "重新整理" },
            { "header.debug", "進階 VCP" },
            { "footer.minimize_tray", "關閉時最小化至系統匣" },
            { "footer.autostart", "開機自動啟動" },
            { "footer.lang", "語言:" },
            { "status.scanning", "正在掃描顯示器..." },
            { "status.scanning_caps", "正在掃描顯示器 DDC/CI 能力..." },
            { "status.refreshing", "正在重新整理顯示器狀態..." },
            { "status.scan_failed", "掃描失敗: {0}" },
            { "status.no_ddc_monitor", "未偵測到支援 DDC/CI 的顯示器。" },
            { "status.ready_count", "已就緒 · 偵測到 {0} 台顯示器" },
            { "status.autostart_failed", "更新開機自動啟動失敗。" },
            { "status.executing", "正在執行: {0} ..." },
            { "status.done", "已完成: {0}" },
            { "status.failed_ddc", "{0} 失敗（請確認顯示器已開啟 DDC/CI）" },
            { "status.error", "{0} 發生錯誤: {1}" },
            { "status.preset_monitor_not_found", "找不到預設對應的顯示器: {0}" },
            { "status.applying_preset", "正在套用預設: {0} ..." },
            { "status.applied_preset", "已套用預設: {0}" },
            { "status.preset_error", "套用預設發生錯誤: {0}" },
            { "status.preset_partial", "部分設定未能生效，請檢查顯示器連線與 DDC/CI。" },
            { "status.preset_saved", "已儲存預設: {0}" },
            { "status.preset_updated", "已更新預設: {0}" },
            { "status.preset_deleted", "已刪除預設: {0}" },
            { "status.hotkey_conflict", "部分快速鍵已被其他程式佔用: {0}" },

            { "card.main_input", "主畫面輸入源 (VCP 0x60)" },
            { "card.pbp", "PBP / PIP 分割模式 (VCP 0xE9)" },
            { "card.sub_input", "副畫面輸入源 (VCP 0xE8)" },
            { "card.presets", "快捷場景與全域快速鍵" },
            { "card.add_preset", "+ 儲存目前為預設" },
            { "card.outputs", "本機顯示輸出訊號 (Windows 斷開 / 重連)" },
            { "output.reconnect_all", "全部重連" },
            { "output.active", "● 輸出中" },
            { "output.disconnected", "○ 已斷開" },
            { "output.btn_disconnect", "斷開訊號" },
            { "output.btn_reconnect", "重新連線" },
            { "output.empty", "未偵測到本機顯示輸出。" },
            { "output.single_hint", "僅剩 1 路活動輸出，無法斷開" },
            { "output.err_last_active", "無法斷開最後一個活動顯示器，否則將導致無畫面。" },
            { "output.err_not_found", "找不到對應的顯示輸出通道。" },
            { "output.act_disconnect", "斷開顯示輸出 -> {0}" },
            { "output.act_reconnect", "重新連線顯示輸出 -> {0}" },
            { "output.act_reconnect_all", "重新連線全部顯示輸出" },
            { "tray.outputs", "本機顯示輸出 (斷開 / 重連)" },
            { "tray.output_disconnect", "斷開: {0}" },
            { "tray.output_reconnect", "重連: {0}" },
            { "cli.help_outputs", "  --outputs               列出本機所有 Windows 顯示輸出（含已斷開）" },
            { "cli.help_disconnect", "  --disconnect <序號|名>  停止本機向指定顯示器輸出訊號（如 P3421W）" },
            { "cli.help_reconnect", "  --reconnect <序號|名|all> 重新連線已斷開的顯示器（或 all 重連全部）" },
            { "cli.output_not_found", "找不到符合的顯示輸出: {0}" },

            { "hint.no_monitor", "無顯示器" },
            { "hint.current", "目前: {0}" },
            { "hint.current_single", "目前: {0} (單螢幕模式下未啟用)" },
            { "hint.unread", "未讀出目前值" },
            { "hint.ddc_no_resp", "DDC/CI 無回應" },
            { "hint.unsupported", "不支援" },
            { "hint.pbp_unsupported_msg", "目前顯示器不支援 PBP / PIP 分割控制（請於上方切換至支援的顯示器，如 P3421W）。" },
            { "hint.presets_empty", "尚無快捷預設。點擊右上角「+ 儲存目前為預設」即可一鍵還原任意單螢幕 / PBP 組合並綁定快速鍵。" },

            { "action.switch_main", "切換主輸入 -> {0}" },
            { "action.switch_pbp", "切換模式 -> {0}" },
            { "action.switch_sub", "切換副輸入 -> {0}" },
            { "action.swap_video", "交換主/副畫面" },
            { "action.swap_usb", "切換 USB KVM" },
            { "action.pip_size", "切換 PIP 大小" },
            { "action.pip_pos", "切換 PIP 位置" },
            { "action.apply", "套用" },
            { "action.edit", "編輯" },
            { "action.delete_short", "刪" },

            { "tray.main_input", "主畫面輸入 (0x60)" },
            { "tray.pbp_mode", "PBP / PIP 模式 (0xE9)" },
            { "tray.sub_input", "副畫面輸入 (0xE8)" },
            { "tray.preset_prefix", "預設: {0}" },
            { "tray.preset_hotkey", "預設: {0} ({1})" },
            { "tray.refresh", "重新整理顯示器" },
            { "tray.open", "開啟主介面" },
            { "tray.exit", "結束" },

            { "monitor.primary_tag", " · 主螢幕" },
            { "vcp.input_fallback", "輸入 0x{0:X2}" },
            { "vcp.mode_fallback", "模式 0x{0:X2}" },
            { "pbp.off", "關閉 (單螢幕)" },
            { "pbp.pip_small", "PIP 小視窗" },
            { "pbp.pip_large", "PIP 大視窗" },
            { "pbp.pbp_alt", "PBP 分割 (Alt)" },
            { "pbp.pbp_50", "PBP 分割 (50/50)" },
            { "pbp.pbp_lg_sm", "PBP 分割 (大/小)" },
            { "pbp.pbp_sm_lg", "PBP 分割 (小/大)" },
            { "pbp.pbp_3", "PBP 三分割" },
            { "pbp.pbp_4", "PBP 四分割" },

            { "preset.default_name", "場景 {0}" },
            { "preset.sum_main", "主:" },
            { "preset.sum_sub", "副:" },
            { "preset.sum_none", "未指定動作" },
            { "hotkey.none", "無" },

            { "dlg.preset.title_new", "新增快捷預設" },
            { "dlg.preset.title_edit", "編輯快捷預設" },
            { "dlg.preset.name", "預設名稱" },
            { "dlg.preset.monitor", "目標顯示器" },
            { "dlg.preset.main", "主畫面輸入" },
            { "dlg.preset.pbp", "PBP/PIP 模式" },
            { "dlg.preset.sub", "副畫面輸入" },
            { "dlg.preset.hotkey", "全域快速鍵" },
            { "dlg.preset.hotkey_prompt", "點擊此處後按下快速鍵..." },
            { "dlg.preset.clear", "清除" },
            { "dlg.preset.cancel", "取消" },
            { "dlg.preset.save", "儲存" },
            { "dlg.preset.unchanged", "不變更" },
            { "dlg.preset.hk_need_mod", "請至少搭配一個修飾鍵（Ctrl、Alt 或 Shift）。" },
            { "dlg.preset.hk_title", "快速鍵提示" },
            { "dlg.preset.need_name", "請輸入預設名稱。" },
            { "dlg.preset.need_action", "請至少選擇一項要切換的參數（主輸入源、PBP/PIP 或副輸入源）。" },
            { "dlg.common.tip", "提示" },

            { "dlg.debug.title", "進階 VCP 診斷與自訂指令" },
            { "dlg.debug.current_mon", "目前顯示器: {0} ({1})" },
            { "dlg.debug.no_mon", "未偵測到顯示器" },
            { "dlg.debug.caps_label", "DDC/CI Capabilities 與目前 VCP 狀態:" },
            { "dlg.debug.no_mon_detail", "未偵測到可用顯示器。" },
            { "dlg.debug.raw_empty", "(空)" },
            { "dlg.debug.raw_unavail", "不支援 / 未讀取" },
            { "dlg.debug.raw_title", "自訂 VCP 讀寫測試 (十六進位，例如 0x60 / 0x1B)" },
            { "dlg.debug.vcp_code", "VCP 碼:" },
            { "dlg.debug.vcp_val", "值:" },
            { "dlg.debug.read", "讀取" },
            { "dlg.debug.write", "送出寫入" },
            { "dlg.debug.raw_warn", "提示：寫入非法 VCP 可能導致顯示器黑屏數秒，請謹慎操作。" },
            { "dlg.debug.swap_title", "Dell Swap 指令參數設定 (不同韌體機型若未生效可在此微調)" },
            { "dlg.debug.swap_video", "交換視訊 (0xE5):" },
            { "dlg.debug.swap_usb", "切換 USB (0xE7):" },
            { "dlg.debug.close", "關閉" },
            { "dlg.debug.bad_code", "VCP 碼格式無效，請輸入如 0x60。" },
            { "dlg.debug.bad_val", "值格式無效，請輸入如 0x1B 或 0xF001。" },
            { "dlg.debug.read_ok", "讀取 0x{0:X2} 成功: 目前=0x{1:X} ({1}), 最大=0x{2:X} ({2})" },
            { "dlg.debug.read_fail", "讀取 0x{0:X2} 失敗（可能顯示器不支援該 VCP 碼）。" },
            { "dlg.debug.write_ok", "寫入 0x{0:X2} = 0x{1:X} 成功。" },
            { "dlg.debug.write_fail", "寫入 0x{0:X2} = 0x{1:X} 失敗。" },
            { "dlg.debug.swap_bad", "Swap 指令值格式無效，請輸入十六進位值（例如 0xF001、0xFF00）。" },
            { "dlg.debug.swap_bad_title", "格式錯誤" },
            { "dlg.debug.swap_saved", "已儲存 Swap 參數: 視訊=0x{0:X4}, USB=0x{1:X4}" },

            { "cli.unknown_arg", "未知參數或缺少參數值: {0}" },
            { "cli.preset_not_found", "找不到預設: {0}" },
            { "cli.monitor_not_found", "找不到符合的顯示器。請使用 --list 查看可用顯示器。" },
            { "cli.preset_ok", "已套用預設: {0}" },
            { "cli.preset_fail", "套用預設失敗。" },
            { "cli.bad_vcp_code", "無效的 VCP 碼: {0}" },
            { "cli.bad_vcp_val", "無效的 VCP 值: {0}" },
            { "cli.bad_input", "無法辨識的輸入源: {0}" },
            { "cli.bad_pbp", "無法辨識的 PBP/PIP 模式: {0}" },
            { "cli.bad_sub", "無法辨識的副輸入源: {0}" },
            { "cli.no_monitors", "未偵測到顯示器。" },
            { "cli.help_header", "DellMonitorControl - Dell 顯示器 DDC/CI 輸入源 & PBP/PIP 控制工具" },
            { "cli.help_usage", "用法:" },
            { "cli.help_gui", "  DellMonitorControl.exe                     啟動圖形介面" },
            { "cli.help_min", "  DellMonitorControl.exe --minimized         啟動並最小化至系統匣" },
            { "cli.help_list", "  DellMonitorControl.exe --list              列出所有顯示器及支援的輸入源 / PBP 模式" },
            { "cli.help_opts_line", "  DellMonitorControl.exe [選項]" },
            { "cli.help_opts", "命令列控制選項:" },
            { "cli.help_mon", "  --monitor <序號|型號>   指定目標顯示器（如 2 或 P3421W）" },
            { "cli.help_input", "  --input <名稱|0x碼>     設定主畫面輸入源 (usbc, dp1, dp2, hdmi1, hdmi2, vga, 0x1B)" },
            { "cli.help_pbp", "  --pbp <模式|0x碼>       設定 PBP/PIP 模式 (off, pip-small, pip-large, pbp, pip-size, pip-pos, 0x24)" },
            { "cli.help_sub", "  --sub <名稱|0x碼>       設定副畫面輸入源 (同 --input)" },
            { "cli.help_swap_v", "  --swap-video            交換主/副畫面輸入源 (VCP 0xE5)" },
            { "cli.help_swap_u", "  --swap-usb              切換 USB KVM 上行介面 (VCP 0xE7)" },
            { "cli.help_preset", "  --preset <名稱>         套用已儲存的快捷預設" },
            { "cli.help_vcp", "  --vcp <碼> [值]         讀取或寫入原始 VCP 碼（十六進位）" },
            { "cli.help_lang", "  --lang <en|zh-CN|zh-TW> 指定介面或命令列輸出語言" }
        };

        private static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "app.title", "Dell Monitor Control" },
            { "header.monitor", "Display" },
            { "header.refresh", "Refresh" },
            { "header.debug", "VCP Tools" },
            { "footer.minimize_tray", "Minimize to tray on close" },
            { "footer.autostart", "Start with Windows" },
            { "footer.lang", "Lang:" },
            { "status.scanning", "Scanning monitors..." },
            { "status.scanning_caps", "Scanning monitor DDC/CI capabilities..." },
            { "status.refreshing", "Refreshing monitor state..." },
            { "status.scan_failed", "Scan failed: {0}" },
            { "status.no_ddc_monitor", "No DDC/CI-capable monitors detected." },
            { "status.ready_count", "Ready · {0} monitor(s) detected" },
            { "status.autostart_failed", "Failed to update Windows startup entry." },
            { "status.executing", "Running: {0} ..." },
            { "status.done", "Done: {0}" },
            { "status.failed_ddc", "{0} failed (ensure DDC/CI is enabled in monitor OSD)" },
            { "status.error", "{0} error: {1}" },
            { "status.preset_monitor_not_found", "Target monitor not found for preset: {0}" },
            { "status.applying_preset", "Applying preset: {0} ..." },
            { "status.applied_preset", "Applied preset: {0}" },
            { "status.preset_error", "Preset error: {0}" },
            { "status.preset_partial", "Some settings did not apply. Check connection and DDC/CI." },
            { "status.preset_saved", "Saved preset: {0}" },
            { "status.preset_updated", "Updated preset: {0}" },
            { "status.preset_deleted", "Deleted preset: {0}" },
            { "status.hotkey_conflict", "Hotkey already in use by another app: {0}" },

            { "card.main_input", "Main Input Source (VCP 0x60)" },
            { "card.pbp", "PBP / PIP Layout Mode (VCP 0xE9)" },
            { "card.sub_input", "Sub Input Source (VCP 0xE8)" },
            { "card.presets", "Presets & Global Hotkeys" },
            { "card.add_preset", "+ Save Current" },
            { "card.outputs", "Windows Display Outputs (Disconnect / Reconnect)" },
            { "output.reconnect_all", "Reconnect All" },
            { "output.active", "● Active" },
            { "output.disconnected", "○ Disconnected" },
            { "output.btn_disconnect", "Disconnect" },
            { "output.btn_reconnect", "Reconnect" },
            { "output.empty", "No Windows display outputs detected." },
            { "output.single_hint", "Last active display cannot be disconnected" },
            { "output.err_last_active", "Cannot disconnect the last active display." },
            { "output.err_not_found", "Matching display output target not found." },
            { "output.act_disconnect", "Disconnect display -> {0}" },
            { "output.act_reconnect", "Reconnect display -> {0}" },
            { "output.act_reconnect_all", "Reconnect all displays" },
            { "tray.outputs", "Windows Display Outputs" },
            { "tray.output_disconnect", "Disconnect: {0}" },
            { "tray.output_reconnect", "Reconnect: {0}" },
            { "cli.help_outputs", "  --outputs               List all Windows display outputs (including disconnected)" },
            { "cli.help_disconnect", "  --disconnect <idx|name> Disconnect Windows video output to a monitor (e.g. P3421W)" },
            { "cli.help_reconnect", "  --reconnect <idx|name|all> Reconnect a disconnected monitor (or 'all')" },
            { "cli.output_not_found", "Matching display output not found: {0}" },

            { "hint.no_monitor", "No display" },
            { "hint.current", "Active: {0}" },
            { "hint.current_single", "Active: {0} (inactive in single mode)" },
            { "hint.unread", "Current value unavailable" },
            { "hint.ddc_no_resp", "DDC/CI unresponsive" },
            { "hint.unsupported", "Unsupported" },
            { "hint.pbp_unsupported_msg", "This monitor does not support PBP / PIP control (switch to a supported display above, e.g. P3421W)." },
            { "hint.presets_empty", "No presets yet. Click \"+ Save Current\" to save any Single / PBP combo and bind a global hotkey." },

            { "action.switch_main", "Main Input -> {0}" },
            { "action.switch_pbp", "Mode -> {0}" },
            { "action.switch_sub", "Sub Input -> {0}" },
            { "action.swap_video", "Swap Video" },
            { "action.swap_usb", "Swap USB KVM" },
            { "action.pip_size", "Toggle PIP Size" },
            { "action.pip_pos", "Cycle PIP Position" },
            { "action.apply", "Apply" },
            { "action.edit", "Edit" },
            { "action.delete_short", "Del" },

            { "tray.main_input", "Main Input (0x60)" },
            { "tray.pbp_mode", "PBP / PIP Mode (0xE9)" },
            { "tray.sub_input", "Sub Input (0xE8)" },
            { "tray.preset_prefix", "Preset: {0}" },
            { "tray.preset_hotkey", "Preset: {0} ({1})" },
            { "tray.refresh", "Refresh Monitors" },
            { "tray.open", "Open Window" },
            { "tray.exit", "Exit" },

            { "monitor.primary_tag", " · Primary" },
            { "vcp.input_fallback", "Input 0x{0:X2}" },
            { "vcp.mode_fallback", "Mode 0x{0:X2}" },
            { "pbp.off", "Off (Single)" },
            { "pbp.pip_small", "PIP Small" },
            { "pbp.pip_large", "PIP Large" },
            { "pbp.pbp_alt", "PBP Split (Alt)" },
            { "pbp.pbp_50", "PBP Split (50/50)" },
            { "pbp.pbp_lg_sm", "PBP Split (Lg/Sm)" },
            { "pbp.pbp_sm_lg", "PBP Split (Sm/Lg)" },
            { "pbp.pbp_3", "PBP 3-Way" },
            { "pbp.pbp_4", "PBP 4-Way" },

            { "preset.default_name", "Preset {0}" },
            { "preset.sum_main", "Main:" },
            { "preset.sum_sub", "Sub:" },
            { "preset.sum_none", "No actions" },
            { "hotkey.none", "None" },

            { "dlg.preset.title_new", "New Preset" },
            { "dlg.preset.title_edit", "Edit Preset" },
            { "dlg.preset.name", "Preset Name" },
            { "dlg.preset.monitor", "Target Display" },
            { "dlg.preset.main", "Main Input" },
            { "dlg.preset.pbp", "PBP/PIP Mode" },
            { "dlg.preset.sub", "Sub Input" },
            { "dlg.preset.hotkey", "Global Hotkey" },
            { "dlg.preset.hotkey_prompt", "Click here and press shortcut..." },
            { "dlg.preset.clear", "Clear" },
            { "dlg.preset.cancel", "Cancel" },
            { "dlg.preset.save", "Save" },
            { "dlg.preset.unchanged", "Unchanged" },
            { "dlg.preset.hk_need_mod", "Please include at least one modifier key (Ctrl, Alt, or Shift)." },
            { "dlg.preset.hk_title", "Hotkey" },
            { "dlg.preset.need_name", "Please enter a preset name." },
            { "dlg.preset.need_action", "Please select at least one setting (Main Input, PBP/PIP, or Sub Input)." },
            { "dlg.common.tip", "Notice" },

            { "dlg.debug.title", "Advanced VCP Diagnostics & Custom Commands" },
            { "dlg.debug.current_mon", "Current Display: {0} ({1})" },
            { "dlg.debug.no_mon", "No display detected" },
            { "dlg.debug.caps_label", "DDC/CI Capabilities & Current VCP State:" },
            { "dlg.debug.no_mon_detail", "No available monitor detected." },
            { "dlg.debug.raw_empty", "(empty)" },
            { "dlg.debug.raw_unavail", "Unsupported / Unread" },
            { "dlg.debug.raw_title", "Raw VCP Read / Write Test (Hex, e.g. 0x60 / 0x1B)" },
            { "dlg.debug.vcp_code", "VCP:" },
            { "dlg.debug.vcp_val", "Value:" },
            { "dlg.debug.read", "Read" },
            { "dlg.debug.write", "Write" },
            { "dlg.debug.raw_warn", "Note: Writing invalid VCP values may briefly blank the monitor. Use with care." },
            { "dlg.debug.swap_title", "Dell Swap Payload Config (adjust if your firmware uses different codes)" },
            { "dlg.debug.swap_video", "Swap Video (0xE5):" },
            { "dlg.debug.swap_usb", "Swap USB (0xE7):" },
            { "dlg.debug.close", "Close" },
            { "dlg.debug.bad_code", "Invalid VCP code format. Example: 0x60." },
            { "dlg.debug.bad_val", "Invalid value format. Example: 0x1B or 0xF001." },
            { "dlg.debug.read_ok", "Read 0x{0:X2} OK: cur=0x{1:X} ({1}), max=0x{2:X} ({2})" },
            { "dlg.debug.read_fail", "Read 0x{0:X2} failed (may not be supported by this monitor)." },
            { "dlg.debug.write_ok", "Write 0x{0:X2} = 0x{1:X} succeeded." },
            { "dlg.debug.write_fail", "Write 0x{0:X2} = 0x{1:X} failed." },
            { "dlg.debug.swap_bad", "Invalid Swap payload format. Please enter hex values (e.g. 0xF001, 0xFF00)." },
            { "dlg.debug.swap_bad_title", "Invalid Format" },
            { "dlg.debug.swap_saved", "Saved Swap payloads: Video=0x{0:X4}, USB=0x{1:X4}" },

            { "cli.unknown_arg", "Unknown argument or missing value: {0}" },
            { "cli.preset_not_found", "Preset not found: {0}" },
            { "cli.monitor_not_found", "Matching monitor not found. Run --list to see connected displays." },
            { "cli.preset_ok", "Applied preset: {0}" },
            { "cli.preset_fail", "Failed to apply preset." },
            { "cli.bad_vcp_code", "Invalid VCP code: {0}" },
            { "cli.bad_vcp_val", "Invalid VCP value: {0}" },
            { "cli.bad_input", "Unrecognized input source: {0}" },
            { "cli.bad_pbp", "Unrecognized PBP/PIP mode: {0}" },
            { "cli.bad_sub", "Unrecognized sub input source: {0}" },
            { "cli.no_monitors", "No monitors detected." },
            { "cli.help_header", "DellMonitorControl - Dell Monitor DDC/CI Input Source & PBP/PIP Utility" },
            { "cli.help_usage", "Usage:" },
            { "cli.help_gui", "  DellMonitorControl.exe                     Launch GUI" },
            { "cli.help_min", "  DellMonitorControl.exe --minimized         Launch minimized to system tray" },
            { "cli.help_list", "  DellMonitorControl.exe --list              List monitors, inputs, and PBP/PIP modes" },
            { "cli.help_opts_line", "  DellMonitorControl.exe [options]" },
            { "cli.help_opts", "CLI Options:" },
            { "cli.help_mon", "  --monitor <index|model> Target display (e.g. 2 or P3421W)" },
            { "cli.help_input", "  --input <name|0xCode>   Set main input (usbc, dp1, dp2, hdmi1, hdmi2, vga, 0x1B)" },
            { "cli.help_pbp", "  --pbp <mode|0xCode>     Set PBP/PIP mode (off, pip-small, pip-large, pbp, pip-size, pip-pos, 0x24)" },
            { "cli.help_sub", "  --sub <name|0xCode>     Set sub input source (same as --input)" },
            { "cli.help_swap_v", "  --swap-video            Swap main/sub video inputs (VCP 0xE5)" },
            { "cli.help_swap_u", "  --swap-usb              Switch USB KVM upstream (VCP 0xE7)" },
            { "cli.help_preset", "  --preset <name>         Apply a saved preset" },
            { "cli.help_vcp", "  --vcp <code> [value]    Read or write raw VCP code (hex)" },
            { "cli.help_lang", "  --lang <en|zh-CN|zh-TW> Set UI / CLI language" }
        };

        public static string CurrentLanguage
        {
            get { return _currentLang; }
        }

        public static string NormalizeLanguage(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang) || string.Equals(lang, LangAuto, StringComparison.OrdinalIgnoreCase))
            {
                return DetectSystemLanguage();
            }
            string s = lang.Trim();
            if (s.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            {
                return LangEn;
            }
            if (s.IndexOf("TW", StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.IndexOf("HK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.IndexOf("MO", StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.IndexOf("Hant", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return LangZhTW;
            }
            if (s.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            {
                return LangZhCN;
            }
            return LangEn;
        }

        public static string DetectSystemLanguage()
        {
            try
            {
                string name = CultureInfo.CurrentUICulture.Name;
                if (string.IsNullOrEmpty(name)) return LangEn;
                if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
                {
                    if (name.IndexOf("TW", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("HK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("MO", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("Hant", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return LangZhTW;
                    }
                    return LangZhCN;
                }
                return LangEn;
            }
            catch
            {
                return LangEn;
            }
        }

        public static void SetLanguage(string lang)
        {
            _currentLang = NormalizeLanguage(lang);
        }

        public static string T(string key)
        {
            Dictionary<string, string> dict = GetCurrentDict();
            string val;
            if (dict.TryGetValue(key, out val))
            {
                return val;
            }
            if (En.TryGetValue(key, out val))
            {
                return val;
            }
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        private static Dictionary<string, string> GetCurrentDict()
        {
            if (_currentLang == LangEn) return En;
            if (_currentLang == LangZhTW) return ZhTW;
            return ZhCN;
        }
    }
}
