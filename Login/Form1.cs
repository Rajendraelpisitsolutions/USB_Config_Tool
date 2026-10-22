using Device_Config_Tool.Login;
using Device_Config_Tool.Service;
using System.Windows.Forms;

namespace Device_Config_Tool
{
    public partial class config_Tool_Login : Form
    {
        login login = new login();
        public config_Tool_Login()
        {
            InitializeComponent();
            UiScaler.Apply(this, login);
        }
        private void config_Tool_Login_Load(object sender, EventArgs e)
        {
            splitContainer1.Panel2.Controls.Add(login);
            login.Dock = DockStyle.Fill;
        }
        private void config_Tool_Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}