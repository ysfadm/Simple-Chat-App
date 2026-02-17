using System.Diagnostics;

namespace Simple_Chat_App.Forms
{
    public partial class LauncherForm : Form
    {
        private bool _shouldOpenChat = false;

        public LauncherForm()
        {
            InitializeComponent();
        }

        public bool ShouldOpenChat => _shouldOpenChat;

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            UpdateStatus("Testing server connection...", Color.Orange);
            
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c TestServerConnection.bat",
                    UseShellExecute = true,
                    CreateNoWindow = false
                };
                Process.Start(psi);
                
                UpdateStatus("Connection test started!", Color.Green);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start connection test:\n{ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Test failed to start", Color.Red);
            }
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            UpdateStatus("Starting server in new window...", Color.Blue);
            
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/k \"color 0B && RunServer.bat\"",
                    UseShellExecute = true,
                    CreateNoWindow = false
                };
                Process.Start(psi);
                
                UpdateStatus("Server window opened! Wait 5 seconds before starting client.", Color.Green);
                MessageBox.Show("Server window opened!\n\nWait about 5 seconds for the server to start,\nthen click 'Start Chat Client'.", 
                    "Server Started", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server:\n{ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Server failed to start", Color.Red);
            }
        }

        private void btnStartClient_Click(object sender, EventArgs e)
        {
            UpdateStatus("Starting chat client...", Color.Green);
            
            try
            {
                _shouldOpenChat = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start client:\n{ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Client failed to start", Color.Red);
                _shouldOpenChat = false;
            }
        }

        private async void btnStartBoth_Click(object sender, EventArgs e)
        {
            UpdateStatus("Starting server...", Color.Blue);
            
            try
            {
                // Disable all buttons during startup
                DisableButtons();
                
                // Start server in new window
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/k \"color 0B && RunServer.bat\"",
                    UseShellExecute = true,
                    CreateNoWindow = false
                };
                Process.Start(psi);
                
                UpdateStatus("Waiting for server to start (5 seconds)...", Color.Orange);
                
                // Wait for server to start with countdown
                for (int i = 5; i > 0; i--)
                {
                    UpdateStatus($"Waiting for server to start ({i} seconds)...", Color.Orange);
                    await Task.Delay(1000);
                }
                
                UpdateStatus("Starting chat client...", Color.Green);
                await Task.Delay(500);
                
                _shouldOpenChat = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start:\n{ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Failed to start", Color.Red);
                EnableButtons();
                _shouldOpenChat = false;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", 
                "Confirm Exit", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
                
            if (result == DialogResult.Yes)
            {
                _shouldOpenChat = false;
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void UpdateStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }

        private void DisableButtons()
        {
            btnTestConnection.Enabled = false;
            btnStartServer.Enabled = false;
            btnStartClient.Enabled = false;
            btnStartBoth.Enabled = false;
            btnExit.Enabled = false;
        }

        private void EnableButtons()
        {
            btnTestConnection.Enabled = true;
            btnStartServer.Enabled = true;
            btnStartClient.Enabled = true;
            btnStartBoth.Enabled = true;
            btnExit.Enabled = true;
        }
    }
}
