using FanucWinFormDemo;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private FanucHttpClient? fanuc;
        private System.Windows.Forms.Timer refreshTimer;

        public Form1()
        {
            InitializeComponent();
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 1000; // 1s
            refreshTimer.Tick += async (s, e) => await RefreshRobotStatus();
        }

        private async Task RefreshRobotStatus()
        {
            if (fanuc == null) return;
            try
            {
                var pos = await fanuc.GetCurrentPositionAsync();
                var di = await fanuc.GetDIAsync();
                var doo = await fanuc.GetDOAsync();
                var regs = await fanuc.ReadRegistersBulkAsync(1, 10);

                txtRealtimePos.Text = pos;
                txtRealtimeIO.Text = "DI:\r\n" + di + "\r\nDO:\r\n" + doo;
                txtRealtimeRegs.Text = regs;
            }
            catch (Exception ex)
            {
                txtRealtimePos.AppendText($"自动刷新失败: {ex.Message}\r\n");
            }
        }

        private void btnConnect_Click_Click(object sender, EventArgs e)
        {
            fanuc = new FanucHttpClient(txtIp.Text.Trim());
            txtRealtimePos.AppendText($"[{DateTime.Now}] 设置机器人 IP: {txtIp.Text}\r\n");
        }

        private async void btnReadAlarms_Click(object sender, EventArgs e)
        {
            if (fanuc == null) { MessageBox.Show("请先连接"); return; }
            var s = await fanuc.GetAlarmsAsync();
            txtLog.AppendText(s + "\r\n");
        }

        private async void btnReadPos_ClickAsync(object sender, EventArgs e)
        {
            if (fanuc == null) { MessageBox.Show("请先连接"); return; }
            var s = await fanuc.GetAlarmsAsync();
            txtLog.AppendText(s + "\r\n");
        }

        private async void btnWritePos_Click(object sender, EventArgs e)
        {
            if (fanuc == null) { MessageBox.Show("请先连接"); return; }
            var input = txtPosWrite.Text.Trim();
            var res = await fanuc.WritePositionAsync(input);
            txtLog.AppendText(res + "\r\n");
        }
    }
}
