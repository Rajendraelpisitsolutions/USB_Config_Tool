using Device_Config_Tool.Login;
using Device_Config_Tool.Models;
using Device_Config_Tool.Service;

namespace Device_Config_Tool.Config
{
    public partial class Userlogs : Form
    {
        config_Tool_Login? Config_;
        public string UserRole { get; set; } = "User"; 

        public Userlogs()
        {
            InitializeComponent();
        }
        private void Userlogs_Load(object sender, EventArgs e)
        {
            ShowSignedInUser();
        }

        /// <summary>
        /// Renders who is signed in. A part that is missing is left out rather than printed as
        /// empty brackets — the caption used to read "()" whenever the session had not been set.
        /// </summary>
        internal void ShowSignedInUser()
        {
            string user = CurrentUser.Username?.Trim() ?? string.Empty;
            string role = CurrentUser.Role?.Trim() ?? string.Empty;

            Lbl_UserLog.Text =
                user.Length == 0 && role.Length == 0 ? "Not signed in"
                : role.Length == 0 ? user
                : user.Length == 0 ? role
                : $"{user} ({role})";
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            // Load runs only the first time the flyout appears, so without this the caption would
            // still name the previous operator after a logout and a fresh sign-in.
            if (Visible)
            {
                ShowSignedInUser();
            }
        }

        private void link_UserLog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Reset the role on logout
            UserRole = "User";

            // The main window owns the device plumbing that has to be torn down before the login
            // screen comes back, so hand the whole sign-out to it. Deferred, because closing that
            // window disposes this flyout and we are currently inside one of its events.
            ConfigTab? main = Application.OpenForms.OfType<ConfigTab>().FirstOrDefault();
            if (main != null && !main.IsDisposed && main.IsHandleCreated)
            {
                Visible = false;
                main.BeginInvoke(new Action(main.SignOut));
                return;
            }

            USBUtility.CloseSerialPort(USB_communication.serialPort);
            Config_ = new config_Tool_Login();
            Config_.Show();
        }

        // Method to set the user role dynamically
        public void SetUserRole(string role)
        {
            if (role == "Admin" || role == "User")
            {
                UserRole = role;
            }
            else
            {
                throw new ArgumentException("Invalid role. Only 'Admin' and 'User' are allowed.");
            }
        }
    }
}
