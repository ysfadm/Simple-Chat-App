namespace Simple_Chat_App.Forms
{
    public partial class EditMessageDialog : Form
    {
        public string NewContent { get; private set; } = string.Empty;

        public EditMessageDialog(string currentContent)
        {
            InitializeComponent();
            txtMessage.Text = currentContent;
            txtMessage.SelectAll();
            txtMessage.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Message cannot be empty!", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NewContent = txtMessage.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && e.Control)
            {
                e.Handled = true;
                btnSave_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                btnCancel_Click(sender, e);
            }
        }
    }
}
