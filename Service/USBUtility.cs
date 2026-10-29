using Device_Config_Tool.Models;
using Newtonsoft.Json;
using System.IO.Ports;
using System.Management;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using System.Text;

namespace Device_Config_Tool.Service
{
    public static class USBUtility
    {       
        public static bool SendCommand(SerialPort serialPort, string command)
        {
            try
            {
                if (!serialPort.IsOpen)
                {
                    serialPort.Open();
                }
                serialPort.Write(command);
                //Thread.Sleep(100);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //public static string ReadResponse(SerialPort serialPort, int timeout = 0)
        //{
        //    try
        //    {
        //        Thread.Sleep(timeout);
        //        return serialPort.ReadExisting();
        //    }
        //    catch
        //    {
        //        return null;
        //    }
        //}


        public static string ReadResponse(SerialPort serialPort, int timeout = 3000)
        {
            StringBuilder buffer = new StringBuilder();
            DateTime start = DateTime.Now;

            while ((DateTime.Now - start).TotalMilliseconds < timeout)
            {
                try
                {
                    string data = serialPort.ReadExisting();
                    if (!string.IsNullOrEmpty(data))
                    {
                        buffer.Append(data);

                        if (buffer.ToString().Contains("$"))
                        {
                            return buffer.ToString();
                        }
                    }
                }
                catch
                {
                    // The port closed or faulted under us - usually the LED poll and a save
                    // meeting on the same port. Reporting it here would mean a dialog every 50 ms
                    // from whatever thread happened to be reading, so the caller is left to judge
                    // an empty reply: it knows what it asked for and how long it waited.
                    break;
                }

                Thread.Sleep(50); // small polling delay
            }

            return buffer.ToString(); // return whatever received
        }


        public static void CloseSerialPort(SerialPort serialPort)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

        /// <summary>
        /// The window a dialog should be centred on. Win32 centres a message box over its owner;
        /// an ownerless one is placed wherever the desktop decides, which is why dialogs were
        /// turning up in a corner instead of over the application.
        /// </summary>
        private static IWin32Window? DialogOwner
        {
            get
            {
                Form? active = Form.ActiveForm;
                if (active != null && active.Visible && !active.IsDisposed)
                {
                    return active;
                }

                // During startup the login form has just been disposed and the main window is not
                // active yet, so fall back to whatever is actually on screen.
                return Application.OpenForms
                    .OfType<Form>()
                    .LastOrDefault(form => form.Visible && !form.IsDisposed);
            }
        }

        /// <summary>
        /// Shows a message box centred on the application window. Every dialog in the tool goes
        /// through here so they all appear in the same place.
        /// </summary>
        public static DialogResult Show(string message, string caption,
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None)
        {
            IWin32Window? owner = DialogOwner;

            // WMI and serial callbacks arrive on background threads; a dialog created on one of
            // those belongs to that thread and cannot be centred on the window, so hop across.
            // Re-resolving DialogOwner inside the lambda could pick a different (or dead) window,
            // and Invoke itself throws if the owner is torn down between the check and the call.
            if (owner is Control control && !control.IsDisposed && control.IsHandleCreated
                && control.InvokeRequired)
            {
                try
                {
                    return (DialogResult)control.Invoke(new Func<DialogResult>(
                        () => CenteredDialog.Show(owner, message, caption, buttons, icon)));
                }
                catch (ObjectDisposedException)
                {
                    owner = null;   // the window went away mid-call; fall through to an ownerless box
                }
                catch (InvalidOperationException)
                {
                    owner = null;
                }
            }

            return CenteredDialog.Show(owner, message, caption, buttons, icon);
        }

        public static void ShowError(string message)
        {
            Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowMessage(string message)
        {
            Show(message, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult Confirm(string message, string caption)
        {
            return Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        }
    }
}
