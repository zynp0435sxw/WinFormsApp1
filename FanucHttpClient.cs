using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace FanucWinFormDemo
{
    public class FanucHttpClient
    {
        private readonly string baseUrl;
        private readonly HttpClient http;

        public FanucHttpClient(string ip)
        {
            baseUrl = $"http://{ip}".TrimEnd('/');
            http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(5);
        }

        public async Task<string> GetAlarmsAsync()
        {
            string[] candidates = new[] { "/MD/alarm.ls", "/alarm.ls", "/AlarmList", "/alarm.txt" };
            foreach (var c in candidates)
            {
                try
                {
                    var s = await http.GetStringAsync(baseUrl + c);
                    if (!string.IsNullOrWhiteSpace(s)) return s;
                }
                catch { }
            }

            try
            {
                var main = await http.GetStringAsync(baseUrl + "/");
                var doc = new HtmlAgilityPack.HtmlDocument(); doc.LoadHtml(main);
                var pre = doc.DocumentNode.SelectSingleNode("//pre") ?? doc.DocumentNode.SelectSingleNode("//div[contains(@id,'alarm')]");
                return pre != null ? pre.InnerText.Trim() : "未找到报警信息";
            }
            catch (Exception ex)
            {
                return "读取报警失败: " + ex.Message;
            }
        }

        public async Task<string> GetCurrentPositionAsync()
        {
            try
            {
                var html = await http.GetStringAsync(baseUrl + "/posreg.htm");
                var doc = new HtmlAgilityPack.HtmlDocument(); doc.LoadHtml(html);
                var nodes = doc.DocumentNode.SelectNodes("//font|//td");
                if (nodes == null) return "无法解析坐标页面";
                var sb = new System.Text.StringBuilder();
                foreach (var n in nodes)
                {
                    var t = n.InnerText.Trim();
                    if (string.IsNullOrEmpty(t)) continue;
                    if (Regex.IsMatch(t, "[XYZWPR]\\s*=|PR|POS|^[-+]?\\d+\\.?\\d*")) sb.AppendLine(t);
                }
                return sb.Length > 0 ? sb.ToString() : "无法从 posreg.htm 提取坐标";
            }
            catch (Exception ex) { return "坐标读取失败: " + ex.Message; }
        }

        public async Task<string> WritePositionAsync(string posText)
        {
            // Real implementation requires a robot-side Karel server or custom endpoint.
            await Task.Delay(10);
            return "写坐标: 需要机器人端 Karel 支持 (模拟成功)：" + posText;
        }

        public async Task<string> ReadRegisterAsync(int index)
        {
            try
            {
                var html = await http.GetStringAsync(baseUrl + "/regs.htm");
                var doc = new HtmlAgilityPack.HtmlDocument(); doc.LoadHtml(html);

                // try several patterns
                var patterns = new[]
                {
                    $"//tr[td[1][contains(text(),'R[{index}]')]]/td[2]",
                    $"//td[contains(text(),'R[{index}]')]/following-sibling::td[1]"
                };
                foreach (var xp in patterns)
                {
                    try
                    {
                        var node = doc.DocumentNode.SelectSingleNode(xp);
                        if (node != null) return $"R[{index}] = {node.InnerText.Trim()}";
                    }
                    catch { }
                }

                var all = doc.DocumentNode.InnerText;
                var m = Regex.Match(all, $"R\\[{index}\\][^0-9-]*([\\-0-9]+)");
                if (m.Success) return $"R[{index}] = {m.Groups[1].Value}";
                return $"未找到 R[{index}]";
            }
            catch (Exception ex) { return "寄存器读取失败: " + ex.Message; }
        }

        public async Task<string> ReadRegistersBulkAsync(int start, int count)
        {
            var list = new List<string>();
            for (int i = start; i < start + count; i++)
            {
                list.Add(await ReadRegisterAsync(i));
            }
            return string.Join("\r\n", list);
        }

        public async Task<string> WriteRegisterAsync(int index, int value)
        {
            // Requires robot-side Karel to accept a write request. Here we simulate.
            await Task.Delay(10);
            return $"写寄存器(模拟成功): R[{index}] = {value}";
        }

        public async Task<string> ReadDigitalIOAsync()
        {
            try
            {
                var html = await http.GetStringAsync(baseUrl + "/io.htm");
                var doc = new HtmlAgilityPack.HtmlDocument(); doc.LoadHtml(html);
                return doc.DocumentNode.InnerText;
            }
            catch (Exception ex) { return "读取 DI/DO 失败: " + ex.Message; }
        }

        // convenience DI/DO getters (some robots expose separate pages)
        public async Task<string> GetDIAsync() => await ReadDigitalIOAsync();
        public async Task<string> GetDOAsync() => await ReadDigitalIOAsync();
    }
}
