using Device_Config_Tool.Service;
using Device_Config_Tool.Models;

namespace Device_Config_Tool.Login
{
    public partial class login : UserControl
    {
        public static String? Username;
        public String? password;
        //USB_communication usb;
        ConfigTab? config;
        public login()
        {
            InitializeComponent();
            // Set to no text.
            edit_Password.Text = "";
            // The password character is an asterisk.
            edit_Password.PasswordChar = '*';
            // The control will allow no more than 14 characters.
            edit_Password.MaxLength = 14;

        }
        private void btn_Signin_Click(object sender, EventArgs e)
        {
            this.Update();

            // Get username and password from input fields
            Username = edit_Username.Text;
            password = edit_Password.Text;

            // Validate credentials
            if (Username == "Admin" && password == "123@")
            {
                // Admin login
                CurrentUser.Username = Username;
                CurrentUser.Role = "Admin";

                config = new ConfigTab();
                config.Show();
            }
            else if (Username == "User" && password == "1234@")
            {
                // User login
                CurrentUser.Username = Username;
                CurrentUser.Role = "User";

                config = new ConfigTab();
                config.Show();
            }
            else
            {
                // Invalid credentials
                USBUtility.Show("Invalid username or password. Please try again.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
