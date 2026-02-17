using Simple_Chat_App.Forms;

namespace Simple_Chat_App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var launcher = new LauncherForm())
            {
                var result = launcher.ShowDialog();

                if (result == DialogResult.OK && launcher.ShouldOpenChat)
                {
                    using (var mainForm = new Form1())
                    {
                        Application.Run(mainForm);
                    }
                }
            }
        }
    }
}
