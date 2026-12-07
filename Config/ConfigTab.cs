using System.Configuration;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.IO.Ports;
using System.Management;
using System.Net.Mail;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Device_Config_Tool.Config;
using Device_Config_Tool.Login;
using Device_Config_Tool.Models;
using Device_Config_Tool.Service;
using LibUsbDotNet.Info;
using Newtonsoft.Json;

namespace Device_Config_Tool
{
    public partial class ConfigTab : Form
    {
        private readonly DeviceConfigControl deviceConfig;
        private readonly DeviceInfocontrol deviceInfo;
        private readonly NetworkConfigControl networkConfig;
        private readonly ModbusConfig modbusConfig;
        private readonly ElapsedTime elapsedTime;
        private readonly ApplicationConfig appConfig;
        private readonly VasConfig vasConfig;
        private readonly ADC adcTest;
        private readonly ModConfig modConfig;
        private readonly SignalControl signalControl;
        private readonly LoggingConsole loggingConsole;
        private readonly Userlogs getUserlogs;
        private readonly USB_communication usb;

        private readonly logo logo;

        public static string? ProductId { get; private set; }

        public ConfigTab()
        {
            InitializeComponent();
            deviceConfig = new DeviceConfigControl();
            deviceInfo = new DeviceInfocontrol();
            networkConfig = new NetworkConfigControl();
            elapsedTime = new ElapsedTime();
            modbusConfig = new ModbusConfig();
            appConfig = new ApplicationConfig();
            vasConfig = new VasConfig();
            adcTest = new ADC();
            modConfig = new ModConfig();
            signalControl = new SignalControl();
            loggingConsole = new LoggingConsole();


            getUserlogs = new Userlogs();
            usb = new USB_communication();
            logo = new logo();
            usb.TextChanged += OnTextChanged;

            ScaleForCurrentScreen();

            // Registered after the scaler so this owns the link's position: the scaler also
            // repositions edge-anchored controls on resize, and the later handler wins.
            splitContainer3.Panel1.SizeChanged += (_, _) => PositionAboutMoreLink();
            Link_AboutMore.SizeChanged += (_, _) => PositionAboutMoreLink();
            PositionAboutMoreLink();

            // Re-fit whenever the strip changes width, which covers a resize, a maximise and a
            // move to a second monitor of a different size.
            tableLayoutPanel2.SizeChanged += (_, _) => FitTabStrip();
            FitTabStrip();
            ApplyMinimumWindowWidth();

            splitContainer2.Panel1.Controls.Add(loggingConsole);
            loggingConsole.Dock = DockStyle.Fill;
            loggingConsole.Hide();
        }

        /// <summary>
        /// Grows or shrinks the whole tool to suit the display it is running on. The pages are
        /// created here but only added to the form when their button is clicked, so each one has to
        /// be handed to the scaler explicitly. Scrolling is switched on at the same time: on a small
        /// screen the taller pages (network and N58 config) no longer fit, and without it the
        /// fields past the bottom edge would be unreachable.
        /// </summary>
        private void ScaleForCurrentScreen()
        {
            var pages = new ScrollableControl[]
            {
                deviceConfig, deviceInfo, networkConfig, modbusConfig, elapsedTime, appConfig,
                vasConfig, adcTest, modConfig, signalControl, loggingConsole
            };

            foreach (ScrollableControl page in pages)
            {
                page.AutoScroll = true;
            }

            UiScaler.Apply(this);
            UiScaler.Apply(pages);
            UiScaler.Apply(getUserlogs, logo);
        }

        /// <summary>
        /// The tab font the scaler chose for this display. FitTabStrip only ever shrinks from here,
        /// so a later re-fit on a wider window can recover the full size instead of ratcheting down.
        /// </summary>
        private Font? designTabFont;

        /// <summary>The font currently applied to the tabs, kept so it can be disposed on replacement.</summary>
        private Font? fittedTabFont;

        /// <summary>The eleven buttons that share the strip. btn_ADCTest is not on it.</summary>
        private Button[] StripTabs => new[]
        {
            btn_DeviceInfo, Btn_DeviceConfig, btn_GSMConfig, btn_ModbusConfig, btn_ElapsedConfig,
            btn_AppConfig, btn_VasConfig, btn_ModConfig, btn_SignalConfig, btn_Logging, btn_Update
        };

        /// <summary>
        /// Shrinks the tab captions by just enough to fit the strip, and no further.
        ///
        /// UiScaler sizes the font from the screen, which suits the common resolutions, but the
        /// arithmetic is tight: at 1366x768 the tabs need 1345px of 1350, and at 1024x600 the two
        /// are equal. Anything narrower, or a caption someone lengthens later, would clip. Rather
        /// than depend on those few pixels, measure what the captions actually need against the
        /// width the status area and icon leave behind, and step the font down until it fits.
        ///
        /// This never grows the font past the scaler's choice, so on a roomy display nothing
        /// changes at all.
        /// </summary>
        private void FitTabStrip()
        {
            if (IsDisposed || Disposing || tableLayoutPanel2 == null || tableLayoutPanel2.IsDisposed)
            {
                return;
            }

            Button[] tabs = StripTabs;
            if (tabs.Any(tab => tab == null || tab.IsDisposed))
            {
                return;
            }

            designTabFont ??= btn_AppConfig.Font;

            // The status area and the icon are sized to their own content, so they take their width
            // before the tabs get any. PreferredSize is what the layout will grant them.
            int reserved = 0;
            foreach (Control fixedPart in new Control[] { tableLayoutPanel1, panel1 })
            {
                if (fixedPart != null && !fixedPart.IsDisposed)
                {
                    reserved += fixedPart.PreferredSize.Width + fixedPart.Margin.Horizontal;
                }
            }

            int available = tableLayoutPanel2.ClientSize.Width - reserved;
            if (available <= 40)
            {
                return;     // mid-layout, or the window is too small to reason about yet
            }

            Font candidate = designTabFont;
            Font? trial = null;

            for (float size = designTabFont.SizeInPoints; ; size -= 0.5f)
            {
                int needed = tabs.Sum(tab => TextRenderer.MeasureText(tab.Text, candidate).Width
                                             + tab.Padding.Horizontal + 8);

                if (needed <= available || size <= 7f)
                {
                    break;
                }

                trial?.Dispose();
                trial = new Font(designTabFont.FontFamily, size - 0.5f,
                                 designTabFont.Style, designTabFont.Unit);
                candidate = trial;
            }

            if (Math.Abs(candidate.SizeInPoints - tabs[0].Font.SizeInPoints) < 0.01f)
            {
                trial?.Dispose();
                return;     // already the right size; assigning again would only cause a relayout
            }

            foreach (Button tab in tabs)
            {
                tab.Font = candidate;
            }

            // Dispose the font this replaced, never the one now in use, and never the scaler's.
            if (fittedTabFont != null && !ReferenceEquals(fittedTabFont, candidate)
                && !ReferenceEquals(fittedTabFont, designTabFont))
            {
                fittedTabFont.Dispose();
            }

            fittedTabFont = ReferenceEquals(candidate, designTabFont) ? null : candidate;
        }

        /// <summary>
        /// Stops the window being dragged narrower than the captions can survive. FitTabStrip can
        /// shrink the font to 7pt, and below that it refuses to go because the tabs stop being
        /// readable - so past roughly a 930px strip a caption would clip however hard it tried.
        /// Every supported resolution is comfortably above that (1024x600, the smallest, gives
        /// 1008px), so this only bites when someone resizes the window by hand.
        ///
        /// Clamped to the work area, because a minimum wider than the screen would leave the window
        /// hanging off the edge with no way to bring it back.
        /// </summary>
        private void ApplyMinimumWindowWidth()
        {
            if (IsDisposed || Disposing || tableLayoutPanel2 == null || tableLayoutPanel2.IsDisposed)
            {
                return;
            }

            Button[] tabs = StripTabs;
            if (tabs.Any(tab => tab == null || tab.IsDisposed) || designTabFont == null)
            {
                return;
            }

            using var floorFont = new Font(designTabFont.FontFamily, 7f,
                                           designTabFont.Style, designTabFont.Unit);

            int needed = tabs.Sum(tab => TextRenderer.MeasureText(tab.Text, floorFont).Width
                                         + tab.Padding.Horizontal + 8);

            foreach (Control fixedPart in new Control[] { tableLayoutPanel1, panel1 })
            {
                if (fixedPart != null && !fixedPart.IsDisposed)
                {
                    needed += fixedPart.PreferredSize.Width + fixedPart.Margin.Horizontal;
                }
            }

            // Client width to outer width, plus a little slack for rounding.
            int chrome = Width - ClientSize.Width;
            int minimum = needed + chrome + 8;

            int ceiling = Screen.FromControl(this).WorkingArea.Width;
            MinimumSize = new Size(Math.Min(minimum, ceiling), MinimumSize.Height);
        }

        /// <summary>
        /// Centres the About More link horizontally under the device image and holds it a scaled
        /// distance above the bottom of the pane. An anchor can only keep a fixed gap to one edge,
        /// so the position is recomputed on every resize — that is what keeps it centred at any
        /// window size and any scale factor.
        /// </summary>
        private void PositionAboutMoreLink()
        {
            Size pane = splitContainer3.Panel1.ClientSize;
            if (pane.Width <= 0 || pane.Height <= 0)
            {
                return;
            }

            int gap = (int)Math.Round(28 * UiScaler.Factor);

            Link_AboutMore.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Link_AboutMore.Location = new Point(
                Math.Max(0, (pane.Width - Link_AboutMore.Width) / 2),
                Math.Max(0, pane.Height - gap - Link_AboutMore.Height));
        }

        /// <summary>
        /// Set while this window is closing on the way back to the login screen, so FormClosing can
        /// tell a sign-out apart from a shutdown.
        /// </summary>
        private bool returningToLogin;

        private async void ConfigTab_Load(object sender, EventArgs e)
        {
            Form? firstForm = Application.OpenForms.OfType<config_Tool_Login>().FirstOrDefault();
            firstForm?.Dispose();

            // Searching for a device is mostly waiting on the serial port: up to four seconds per
            // attempt, three attempts, plus the port scan. Run on the UI thread that left the
            // window frozen for as long as the search took, which Windows paints as
            // "(Not Responding)". The search itself is unchanged - it just runs off the UI thread,
            // so the message loop keeps running while it happens. Dialogs it raises still appear
            // on the UI thread: USBUtility.Show marshals them.
            if (!await Task.Run(() => usb.DetectUSBPort()))
            {
                // Deferred: closing a form from inside its own Load event leaves it half-shown.
                BeginInvoke(new Action(ReturnToLogin));
                return;
            }

            condition();
            image();
        }

        /// <summary>Signs the operator out and returns to the login screen.</summary>
        internal void SignOut() => ReturnToLogin();

        /// <summary>
        /// Takes the operator back to the login screen — either because they gave up on connecting
        /// a device, or because they signed out. The session is dropped and the device plumbing is
        /// torn down first, so signing in again starts from the same state as a fresh launch.
        /// </summary>
        private void ReturnToLogin()
        {
            returningToLogin = true;

            usb.TextChanged -= OnTextChanged;
            StopPlcLedPolling();
            usb.StopWatching();
            USBUtility.CloseSerialPort(USB_communication.serialPort);
            USB_communication.signalConfiguration = new SignalConfigurationModel();
            USB_communication.ResetCount();

            CurrentUser.Username = null;
            CurrentUser.Role = null;

            new config_Tool_Login().Show();
            Close();
        }

        public void condition()
        {
            try
            {
                if (USB_communication.signalConfiguration == null)
                {
                    return;
                }
                var config = USB_communication.signalConfiguration;

                // A device is ready once it has reported an identity. Elpis units report DevID +
                // DevName; VAS units (IRD001) report Device_ID + Device_Name and leave the first
                // pair empty, so checking only DevID/DevName left every per-device button hidden
                // for them.
                // An identifier is enough. Requiring the name as well hid every tab whenever a
                // device reported its id but left the name blank, and the name is not what any of
                // the per-device behaviour keys off anyway.
                bool isDeviceReady = !string.IsNullOrWhiteSpace(config.DevID)
                                     || !string.IsNullOrWhiteSpace(config.DeviceID);

                linkvisibility(Link_AboutMore, isDeviceReady);
                UpdateButtonVisibility(btn_ADCTest, isDeviceReady && TabAllowed("ADCTest"));

                // DevID is set to string.Empty rather than null by the parser, so the old
                // "!= null" test was always true and showed Logging even with nothing connected.
                bool hasIdentity = !string.IsNullOrWhiteSpace(config.DevID)
                                   || !string.IsNullOrWhiteSpace(config.DeviceID);

                // One list in tab order, used for both the buttons and their column widths, so the
                // two cannot drift apart. Device Info is always on: it is the page the tool lands
                // on, and a strip with nothing on it would be a dead end.
                bool[] show =
                {
                    true,
                    isDeviceReady && TabAllowed("DeviceConfig"),
                    isDeviceReady && TabAllowed("Network"),
                    isDeviceReady && TabAllowed("Modbus"),
                    isDeviceReady && TabAllowed("ElapsedTime"),
                    isDeviceReady && TabAllowed("Application"),
                    isDeviceReady && TabAllowed("VAS"),
                    isDeviceReady && TabAllowed("N58"),
                    isDeviceReady && TabAllowed("Signal"),
                    hasIdentity && TabAllowed("Logging"),
                    isDeviceReady && TabAllowed("Update")
                };

                Button[] strip = TabButtons();
                for (int i = 0; i < strip.Length; i++)
                {
                    UpdateButtonVisibility(strip[i], show[i]);
                }

                // The tabs this device does not show give their width back to the ones it does.
                ArrangeTabStrip(show);

                deviceConfig?.DeviceConfig();
                deviceInfo?.DeviceInfo();
                modbusConfig?.ModbusInfo();
                networkConfig?.GsmInfo();
                elapsedTime?.LoadElapsedInfo();
                adcTest?.AdcInfo();
                vasConfig?.VasInfo();
                modConfig?.LoadConfigToUI();
                signalControl?.SignalInfo();
                appConfig?.ApplicationInfo();

                // Parameters this device does not use disappear, label and all, and their row
                // closes up. Keyed the same way as the tabs: HideFields_<DevID> in App.config.
                DeviceFieldVisibility.Apply(ResolveDeviceSetting("HideFields_"),
                    deviceInfo, deviceConfig, networkConfig, modbusConfig, elapsedTime,
                    appConfig, vasConfig, modConfig, signalControl);

                if (btn_DeviceInfo.IsDisposed || btn_DeviceInfo.Disposing
                    || !btn_DeviceInfo.IsHandleCreated)
                {
                    return;
                }

                if (btn_DeviceInfo.InvokeRequired)
                {
                    btn_DeviceInfo.Invoke(new MethodInvoker(() =>
                    {
                        if (!btn_DeviceInfo.IsDisposed && !btn_DeviceInfo.Disposing)
                        {
                            btn_DeviceInfo.PerformClick();
                        }
                    }));
                }
                else
                {
                    btn_DeviceInfo.PerformClick();
                }
            }
            catch (Exception ex)
            {
                USBUtility.ShowError("Condition Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Resolves a per-device value from App.config by trying the connected device's
        /// identifiers (DevID, DeviceID, product id) in priority order. The <paramref name="prefix"/>
        /// namespaces the setting (e.g. "Image_" or "Url_") so the same device id can have
        /// separate entries for different purposes without colliding in appSettings.
        /// Returns null when no matching entry exists.
        /// </summary>
        /// <summary>
        /// Which tabs this device shows, from App.config:
        ///
        ///     &lt;add key="Tabs_ET3100_2418_003" value="DeviceConfig,Network,Modbus,Logging,Update" /&gt;
        ///
        /// The key is Tabs_&lt;DevID|Device_ID|ProductId&gt;, the same lookup the image and the URL
        /// use. A device with no entry shows every tab, which is how the tool behaved before, so
        /// nothing changes until a device is listed. Device Info is never hidden - it is the page
        /// the tool lands on, and a window with no tabs at all would be a dead end.
        /// </summary>
        private static bool TabAllowed(string tab)
        {
            string? allowed = ResolveDeviceSetting("Tabs_");
            if (string.IsNullOrWhiteSpace(allowed))
            {
                return true;
            }

            foreach (string name in allowed.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (name.Trim().Equals(tab, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string? ResolveDeviceSetting(string prefix)
        {
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return null;
            }

            // Order matters: the most specific identifier wins.
            var candidateKeys = new List<string?>
            {
                config.DevID,
                config.DeviceID,
                USB_communication.productId,                          // e.g. "PID_A4A7"
                USB_communication.productId?.Replace("PID_", "")      // e.g. "A4A7"
            };

            foreach (var key in candidateKeys)
            {
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                string? value = ConfigurationManager.AppSettings[prefix + key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }

        public void image()
        {
            try
            {
                // Look up this device's image. To add a device, add an
                string? imagePath = ResolveDeviceSetting("Image_");

                if (string.IsNullOrWhiteSpace(imagePath))
                {
                    SetDeviceImage(null);
                    Log("No image configured for this device — add an Image_<device id> entry to App.config.");
                    return;
                }

                // A relative path is resolved against the folder the exe runs from, which is what
                // lets the same App.config work on any machine. An absolute path only resolves on
                // a machine that happens to have that exact folder.
                string absolutePath = Path.IsPathRooted(imagePath)
                    ? imagePath
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);

                if (!File.Exists(absolutePath))
                {
                    SetDeviceImage(null);
                    Log($"Device image not found: {absolutePath}" +
                        (Path.IsPathRooted(imagePath)
                            ? "  (the entry is an absolute path, so it only works on a machine that has it)"
                            : "  (check the file shipped with the build)"));
                    return;
                }

                SetDeviceImage(LoadImageWithoutLocking(absolutePath));
            }
            catch (Exception ex)
            {
                USBUtility.ShowError($"Image loading failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Swaps the image shown beside the configuration pages, disposing the one it replaces so
        /// switching devices does not leak GDI handles.
        /// </summary>
        private void SetDeviceImage(Image? image)
        {
            Image? previous = splitContainer3.Panel1.BackgroundImage;

            splitContainer3.Panel1.BackgroundImage = image;
            splitContainer3.Panel1.BackgroundImageLayout = ImageLayout.Zoom;

            previous?.Dispose();
        }

        /// <summary>
        /// Decodes the file from memory rather than with Image.FromFile, which keeps the file open
        /// for as long as the image is in use. That lock stops the deployed asset from being
        /// replaced or the folder cleaned while the tool is running.
        /// </summary>
        private static Image LoadImageWithoutLocking(string path)
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using Image decoded = Image.FromStream(stream);

            return new Bitmap(decoded);
        }

        /// <summary>
        /// Setting Visible forces handle creation, so unlike Text it throws on a disposed control -
        /// and this is reached from the device thread, where a queued call can land after the window
        /// has gone. The state is re-checked inside the queued action for the same reason.
        /// </summary>
        private static void SetVisibleSafe(Control control, bool isVisible)
        {
            if (control == null || control.IsDisposed || control.Disposing)
            {
                return;
            }

            // Deliberately no IsHandleCreated check here. These buttons start Visible = false in
            // the designer, and a hidden control never gets a handle — requiring one meant the call
            // that reveals a tab was the one call that could never run, so no tab ever appeared.
            // InvokeRequired is false without a handle, so the direct path below is taken and
            // WinForms applies Visible when the handle is eventually created.
            if (control.InvokeRequired)
            {
                control.BeginInvoke(new Action(() =>
                {
                    if (!control.IsDisposed && !control.Disposing)
                    {
                        control.Visible = isVisible;
                    }
                }));
            }
            else
            {
                control.Visible = isVisible;
            }
        }

        /// <summary>
        /// The tab strip is a table of fixed columns, one per tab, so hiding a tab would otherwise
        /// leave its column - and its share of the width - sitting empty. Giving a hidden tab a
        /// width of zero lets the remaining ones spread across the strip, keeping their own
        /// proportions. The weights are the ones the designer sets, caption width plus 30.
        /// </summary>
        private static readonly float[] TabWeights =
        {
            108F,   // Device Info
            122F,   // Device Config
            134F,   // Network Config
            131F,   // Modbus Config
            117F,   // ElapsedTime
            151F,   // Application Config
             62F,   // VAS
            104F,   // N58 Config
            117F,   // Signal Config
             85F,   // Logging
             84F    // Update
        };

        /// <summary>The tab buttons in strip order, matching TabWeights.</summary>
        private Button[] TabButtons() => new[]
        {
            btn_DeviceInfo, Btn_DeviceConfig, btn_GSMConfig, btn_ModbusConfig, btn_ElapsedConfig,
            btn_AppConfig, btn_VasConfig, btn_ModConfig, btn_SignalConfig, btn_Logging, btn_Update
        };

        private void ArrangeTabStrip(bool[] show)
        {
            if (IsDisposed || Disposing || tableLayoutPanel2.IsDisposed)
            {
                return;
            }

            if (tableLayoutPanel2.InvokeRequired)
            {
                tableLayoutPanel2.BeginInvoke(new Action(() => ArrangeTabStrip(show)));
                return;
            }

            // Asked for, not as rendered: Control.Visible reports false for every child while the
            // form itself is still hidden, which would zero the whole strip at startup.
            tableLayoutPanel2.SuspendLayout();

            for (int i = 0; i < show.Length && i < tableLayoutPanel2.ColumnStyles.Count; i++)
            {
                tableLayoutPanel2.ColumnStyles[i].Width = show[i] ? TabWeights[i] : 0F;
            }

            tableLayoutPanel2.ResumeLayout(true);
        }

        private void UpdateButtonVisibility(Button button, bool isVisible)
        {
            SetVisibleSafe(button, isVisible);
        }

        private void linkvisibility(LinkLabel linkLabel, bool isVisible)
        {
            SetVisibleSafe(linkLabel, isVisible);
        }

        private void ConfigTab_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Detach from the device before the window goes: the WMI watcher lives on its own
            // thread and a status change arriving mid-teardown would call Invoke on dead controls.
            usb.TextChanged -= OnTextChanged;
            StopPlcLedPolling();
            usb.StopWatching();
            loggingConsole?.StopStreaming();

            // Going back to the login screen must not take the message loop down with it.
            if (returningToLogin)
            {
                return;
            }

            Application.Exit();
        }

        private void Btn_DeviceConfig_Click(object sender, EventArgs e) => HandleButtonClick(sender, deviceConfig);

        private void btn_DeviceInfo_Click(object sender, EventArgs e) => HandleButtonClick(sender, deviceInfo);

        private void btn_GSMConfig_Click(object sender, EventArgs e) => HandleButtonClick(sender, networkConfig);

        private void btn_ModbusConfig_Click(object sender, EventArgs e) => HandleButtonClick(sender, modbusConfig);

        private void btn_Elapsed_Click(object sender, EventArgs e) => HandleButtonClick(sender, elapsedTime);

        private void btn_App_Click(object sender, EventArgs e) => HandleButtonClick(sender, appConfig);

        public void btn_Vas_Click(object sender, EventArgs e) => HandleButtonClick(sender, vasConfig);
        private void btn_Adc_Click(object sender, EventArgs e) => HandleButtonClick(sender, adcTest);
        private void btn_ModConfig_Click(object sender, EventArgs e) => HandleButtonClick(sender, modConfig);
        private void btn_SignalConfig_Click(object sender, EventArgs e) => HandleButtonClick(sender, signalControl);


        private void HandleButtonClick(object sender, Control control)
        {
            ShowControl(control);
            SetButtonColor(sender as Button);
        }

        private void ShowControl(Control control)
        {
            if (control == null)
            {
                return;
            }
            try
            {
                deviceConfig?.Hide();
                deviceInfo?.Hide();
                networkConfig?.Hide();
                modbusConfig?.Hide();
                elapsedTime?.Hide();
                appConfig?.Hide();
                vasConfig?.Hide();
                adcTest?.Hide();
                modConfig?.Hide();
                signalControl?.Hide();
                loggingConsole?.Hide();

                if (!splitContainer2.Panel1.Controls.Contains(control))
                {
                    splitContainer2.Panel1.Controls.Add(control);
                }

                control.Dock = DockStyle.Fill;
                control.Show();
                control.BringToFront();
            }
            catch (Exception ex)
            {
                USBUtility.ShowError("UI Error: " + ex.Message);
            }
        }

        private void SetButtonColor(Button? clickedButton)
        {
            // Reset all button colors to default and set clicked button color to pale yellow
            foreach (var button in new[] { btn_DeviceInfo, Btn_DeviceConfig, btn_GSMConfig, btn_ModbusConfig, btn_ElapsedConfig, btn_AppConfig, btn_ADCTest, btn_VasConfig, btn_ModConfig, btn_SignalConfig, btn_Logging, btn_Update })
            {
                button.BackColor = (button == clickedButton) ? Color.LemonChiffon : SystemColors.Control;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (getUserlogs.Visible)
            {
                getUserlogs.Visible = false;
            }
            else
            {
                getUserlogs.TopLevel = false;
                panel3.Controls.Add(getUserlogs);
                getUserlogs.Dock = DockStyle.Right;
                getUserlogs.Visible = true;
            }
        }

        private void OnTextChanged(string newText)
        {
            // Raised from the WMI / serial thread. Invoke throws once the window is gone, so the
            // status update is simply dropped if this arrives during or after teardown.
            if (IsDisposed || Disposing || lbl_status.IsDisposed || lbl_status.Disposing
                || !lbl_status.IsHandleCreated)
            {
                return;
            }

            if (lbl_status.InvokeRequired)
            {
                lbl_status.Invoke(new Action<string>(OnTextChanged), newText);
                return;
            }

            lbl_status.Text = newText;
            if (newText == "Connected")
            {
                lbl_status.ForeColor = Color.FromArgb(0, 255, 0);
                condition();
                StartPlcLedPolling();
                // Load runs before any device has reported in, so the image it resolved then was
                // for nothing. A device connecting here is the first point the id is known, so the
                // pane has to be refreshed too — otherwise the tabs appear and the image stays blank.
                image();
                USBUtility.ShowMessage("Device is Connected");
            }
            else if (newText == "Disconnected")
            {
                lbl_status.ForeColor = Color.Red;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                // Look up this device's URL. To add a device, add an
                // <add key="Url_<DevID|DeviceID|ProductId>" value="https://..." /> entry.
                string? url = ResolveDeviceSetting("Url_");

                if (string.IsNullOrWhiteSpace(url))
                {
                    // Clicking a link that does nothing is indistinguishable from a broken build,
                    // so say which entry is missing instead of returning quietly.
                    USBUtility.ShowMessage(
                        "No web page is configured for this device.\n\n" +
                        "Add a Url_<device id> entry to App.config.");
                    return;
                }

                Log($"Opening {url}");

                // UseShellExecute hands the address to the default browser; without it .NET tries
                // to run the URL as a program and throws.
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                USBUtility.ShowError($"An error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Writes a line to the tool's own logging console and to the debugger. Console.WriteLine
        /// is useless here: this is a WinExe with no console attached, so those lines go nowhere.
        /// The logging console buffers whether or not it is on screen, and has a Save button, so
        /// the exchange can still be read (or exported) after the fact.
        /// </summary>
        private void Log(string message)
        {
            loggingConsole?.AppendToConsole(message);

            // The console already carries the handshake and the device's reply; the save side goes
            // the same way, so the packet that went out and the ack that came back can be read
            // straight from the window the tool was started in.
            Console.WriteLine(message);
            Debug.WriteLine(message);
        }

        private static string? FirstNonBlank(params string?[] values) =>
            values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

        /// <summary>
        /// Set while an update is in flight. Sending one no longer blocks the UI thread, so the
        /// window keeps repainting - which also means the operator can click again mid-send, and
        /// two packets interleaved on one port would corrupt both.
        /// </summary>
        private bool updateInProgress;

        /// <summary>
        /// Sends the configuration to the device.
        ///
        /// Awaits rather than blocks, because this exchange is almost entirely waiting: a pause
        /// after savdevinfo, a read of up to three seconds for the acknowledgement, 300 ms between
        /// every 64-byte chunk, then another pause and read. Done on the UI thread that added up to
        /// several seconds with no message loop, leaving the window frozen and eventually painted
        /// "(Not Responding)" by Windows. Awaiting keeps the loop running, so the window stays
        /// alive and repaints while the packet goes out.
        /// </summary>

        #region PLC status bulbs (live)

        /// <summary>
        /// Asks the device for the PLC bulb states once a second, as the firmware note describes:
        /// send "#PMLED$", read back "#PMLED;&lt;count&gt;;&lt;PLC1&gt;,&lt;PLC2&gt;,&lt;PLC3&gt;,&lt;PLC4&gt;$".
        /// It only reads the device's RAM, so it does not slow the PLC poll down.
        /// </summary>
        private System.Windows.Forms.Timer? plcLedTimer;

        /// <summary>Set while a request is in flight, so a slow reply cannot overlap the next tick.</summary>
        private bool plcLedBusy;

        private void StartPlcLedPolling()
        {
            if (plcLedTimer != null)
            {
                return;
            }

            plcLedTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            plcLedTimer.Tick += PlcLedTimer_Tick;
            plcLedTimer.Start();
        }

        /// <summary>Stops the poll and greys the bulbs, for a disconnect or sign-out.</summary>
        private void StopPlcLedPolling()
        {
            if (plcLedTimer != null)
            {
                plcLedTimer.Stop();
                plcLedTimer.Tick -= PlcLedTimer_Tick;
                plcLedTimer.Dispose();
                plcLedTimer = null;
            }

            modbusConfig?.ClearPlcStatus();
        }

        private async void PlcLedTimer_Tick(object? sender, EventArgs e)
        {
            // Not while a save is going out, and not while another request is still waiting: the
            // port carries one exchange at a time.
            if (plcLedBusy || updateInProgress || IsDisposed || Disposing
                || USB_communication.Status != "Connected"
                || string.IsNullOrWhiteSpace(USB_communication.serialPort.PortName))
            {
                return;
            }

            plcLedBusy = true;
            bool openedHere = false;

            try
            {
                string reply = await Task.Run(() =>
                {
                    if (!USB_communication.serialPort.IsOpen)
                    {
                        USB_communication.serialPort.Open();
                        openedHere = true;
                    }

                    USB_communication.serialPort.DiscardInBuffer();
                    USB_communication.serialPort.Write("#PMLED$");
                    return USBUtility.ReadResponse(USB_communication.serialPort, 400);
                });

                string[]? states = ParsePlcLedReply(reply);
                if (states != null)
                {
                    modbusConfig?.SetPlcStatus(states);
                }
            }
            catch
            {
                // A missed read is not worth a dialog once a second; the bulbs simply keep their
                // last colour until the next tick answers.
            }
            finally
            {
                // Only close what this tick opened. The port is shared with the save, and closing
                // it under a transfer cut packets off partway through.
                if (openedHere)
                {
                    USBUtility.CloseSerialPort(USB_communication.serialPort);
                }

                plcLedBusy = false;
            }
        }

        /// <summary>
        /// Reads "#PMLED;2;ON,EXC,-,-$" into the four texts. Returns null when the reply is not a
        /// PMLED frame, so a stray line leaves the bulbs alone.
        /// </summary>
        internal static string[]? ParsePlcLedReply(string? reply)
        {
            if (string.IsNullOrWhiteSpace(reply))
            {
                return null;
            }

            Match frame = Regex.Match(reply, @"#PMLED;(\d+);([^$]*)\$");
            if (!frame.Success)
            {
                return null;
            }

            string[] texts = frame.Groups[2].Value.Split(',');
            var states = new string[4];

            for (int i = 0; i < states.Length; i++)
            {
                states[i] = i < texts.Length ? texts[i].Trim() : "-";
            }

            return states;
        }

        #endregion

        private async void Btn_Update_Click(object sender, EventArgs e)
        {
            if (updateInProgress)
            {
                return;
            }

            SetButtonColor(sender as Button);
            updateInProgress = true;
            btn_Update.Enabled = false;

            try
            {
                var config = USB_communication.signalConfiguration;

                if (config == null)
                {
                    USBUtility.ShowError("No device configuration found.");
                    return;
                }

                // Status is only set to Connected once a handshake has actually completed. Without
                // this check the port is opened on whatever PortName happens to be set — a fresh
                // SerialPort defaults to COM1 — and the operator is shown the raw framework message
                // ("Could not find file 'COM1'") instead of the actual problem. existingPorts is
                // not usable here: the USB watcher seeds it with every COM port on the machine.
                if (USB_communication.Status != "Connected"
                    || string.IsNullOrWhiteSpace(USB_communication.serialPort.PortName))
                {
                    USBUtility.ShowError(
                        "No device is connected.\n\n" +
                        "Connect the device and wait for the status to read Connected before saving.");
                    return;
                }

                // Checked before anything is sent. A poll list the device would reject is worth
                // stopping here, where the operator can still see which field is wrong.
                if (!modbusConfig.ValidatePlcConfiguration(out string plcProblem))
                {
                    USBUtility.ShowError(plcProblem);
                    return;
                }

                // Open port only if not already open
                if (!USB_communication.serialPort.IsOpen)
                {
                    USB_communication.serialPort.Open();
                }

                USBUtility.SendCommand(USB_communication.serialPort, $"#ELPconfigtool;{USB_communication.count};savdevinfo;EV3$");
                await Task.Delay(100);

                string initialResponse = await Task.Run(() => USBUtility.ReadResponse(USB_communication.serialPort));
                string expectedAck = $"#20040000{USB_communication.count}$";

                // The device answers savdevinfo with this ACK to say it is ready to receive the
                // parameters, so the ACK is what lets us carry on. Without it the device is not
                // listening and sending the config would go nowhere.
                if (!initialResponse.Contains(expectedAck))
                {
                    USBUtility.ShowError(string.IsNullOrWhiteSpace(initialResponse)
                        ? $"No response from the device. Expected {expectedAck} before sending the configuration."
                        : $"Device did not acknowledge the update. Expected {expectedAck} but received: {initialResponse}");
                    return;
                }

                Log($"ACK received: {initialResponse.Trim()}");

                List<string> signalConfig = new List<string>();

                // Basic Device Info
                signalConfig.Add($"DevID>{config.DevID}");
                signalConfig.Add($"DevName>{config.DevName}");
                signalConfig.Add($"SerialNo>{config.SerialNo}");
                signalConfig.Add($"SwVer>{config.SwVer}");
                signalConfig.Add($"HwVer>{config.HwVer}");
                signalConfig.Add($"Flash_date>{config.FlashDt}");

                // Devices whose Device Config tab can be edited. ET3300 is included because it
                // reports DevIP, DevPort and RTCTime and the operator can edit them; without it here,
                // those edits were made on screen but never sent to the device.
                string[] groupDevices = { "EG6281_2630_008","ET3100_2418_003", "mDaq2_1", "EV5", "mDaq2_2", "ET3300" };

                if (groupDevices.Contains(config.DevID))
                {
                    signalConfig.Add($"DevIP>{config.DevIP}");
                    signalConfig.Add($"DevPort>{config.DevPort}");

                    // Sent back so the gateway and RTC time shown on the Device Config tab can be
                    // changed, not just read.
                    signalConfig.Add($"DevGateway>{config.DevGateway}");
                    signalConfig.Add($"RTCTime>{config.RTCTime}");

                    // Posting Time and PPR are on the same tab and can be edited too. Without these
                    // two lines, the edits were lost when the page reloaded from the device's
                    // next reply.
                    signalConfig.Add($"PostingTime>{config.PostingTime}");
                    signalConfig.Add($"PPR>{config.PPR}");
                }

                // Device Specific
                if (config.DevID == "mDaq2_1")
                {
                    signalConfig.Add($"DevicePartNo>{config.DevicePartNo}");
                    signalConfig.Add($"CustomerName>{config.CustomerName}");
                    signalConfig.Add($"TestIdType>{config.TestIdType}");
                    signalConfig.Add($"TestId>{config.TestId}");
                    signalConfig.Add($"sensorModel>{config.SensorModel}");
                    signalConfig.Add($"CalibrationDate>{config.CalibrationDate}");
                    signalConfig.Add($"CalibCheck>{config.Calibration}");
                    signalConfig.Add($"reportPndrv>{config.ReportToPendrive}");
                    signalConfig.Add($"CycleCount>{config.CycleCount}");
                    signalConfig.Add($"ScanInterval>{config.ScanInterval}");
                    signalConfig.Add($"TestStandard>{config.TestStandard}");
                    signalConfig.Add($"LogOption>{config.LogOption}");
                    signalConfig.Add($"MenuDriven>{config.MenuDriven}");
                }

                // Settings only ET3300 offers. No other device is sent them: sending them elsewhere
                // would transmit choices the operator was never allowed to make.
                if (config.DevID == "ET3300")
                {
                    // Software Update (Device Info tab), sent as the firmware's number for the
                    // chosen option: Disable = 0, Latest = 1, Old = 2.
                    signalConfig.Add($"SwUpdate>{SignalConfigurationModel.SoftwareUpdateCode(deviceInfo.SoftwareUpdateOption)}");

                    // Email settings (N58 Config tab), sent under the names the device reports
                    // them by; "Receipient" is the firmware's spelling. SmtpEnable has no box on
                    // the page, so it is sent back exactly as the device reported it.
                    signalConfig.Add($"SmtpEnable>{config.Email_Enable}");
                    signalConfig.Add($"SmtpUser>{config.Email_User}");
                    signalConfig.Add($"SmtpPassword>{config.Email_Password}");
                    signalConfig.Add($"Receipient1>{config.Email_Recipient1}");
                    signalConfig.Add($"Receipient2>{config.Email_Recipient2}");
                    signalConfig.Add($"Receipient3>{config.Email_Recipient3}");
                }

                // GSM Protocol
                string? gsmProtocol = config.Protocol;
                signalConfig.Add($"GSM_Protocol>{gsmProtocol}");

                if (!string.IsNullOrWhiteSpace(gsmProtocol))
                {
                    if (gsmProtocol.Contains("TCP"))
                    {
                        signalConfig.Add($"ServerIP>{config.ServerIP}");
                        signalConfig.Add($"ServerPort>{config.ServerPort}");
                    }

                    if (gsmProtocol.Contains("MQTT"))
                    {
                        signalConfig.Add($"Usrname>{config.Username}");
                        signalConfig.Add($"Passwd>{config.Password}");
                        signalConfig.Add($"ServerURL>{config.ServerIpUrl}");
                        signalConfig.Add($"Port>{config.Port}");
                        signalConfig.Add($"Topicname>{config.TopicName}");
                    }

                    if (gsmProtocol.Contains("Wifi"))
                    {
                        signalConfig.Add($"WifiUsername>{config.WifiUsername}");
                        signalConfig.Add($"WifiPassword>{config.WifiPassword}");
                    }

                    if (gsmProtocol.Contains("TCP/WIFI/4G"))
                    {
                        signalConfig.Add($"ServerIP>{config.ServerIP}");
                        signalConfig.Add($"ServerPort>{config.ServerPort}");
                        signalConfig.Add($"WifiUsername>{config.WifiUsername}");
                        signalConfig.Add($"WifiPassword>{config.WifiPassword}");
                        signalConfig.Add($"SATCOM_PostTime>{config.SatcomPostTime}");
                        signalConfig.Add($"SATCOM_MinSigStrength>{config.SatcomMinStr}");
                        signalConfig.Add($"_4G_PostTime>{config.FourGPost}");
                        signalConfig.Add($"_4G_MinSigStrength>{config.FourGMinStr}");
                        signalConfig.Add($"Set_OffsetVal>{config.SetOffSetValue}");
                    }
                }

                // Modbus
                string? modbusProtocol = config.ModbusProtocol;
                signalConfig.Add($"ModbusProtocol>{modbusProtocol}");

                if (!string.IsNullOrWhiteSpace(modbusProtocol))
                {
                    if (modbusProtocol.Contains("RTU"))
                    {
                        signalConfig.Add($"SlaveId>{config.SlaveID}");
                        signalConfig.Add($"Parity>{config.Parity}");
                        signalConfig.Add($"BaudRate>{config.BaudRate}");
                        signalConfig.Add($"DataBits>{config.DataBit}");
                        signalConfig.Add($"StopBits>{config.StopBit}");
                        signalConfig.Add($"Mode>{config.ChkMode}");
                    }

                    if (modbusProtocol.Contains("TCP"))
                    {
                        signalConfig.Add($"ModbusServerIP>{config.ModbusServerIP}");
                        signalConfig.Add($"ModbusPortNo>{config.ModbusPortNo}");
                        //signalConfig.Add($"PlcReg>{config.PlcReg}");
                    }

                    // PLC polling. Only the rows the operator has on screen go out: lowering the
                    // count drops those PLCs from the device instead of leaving stale ones behind.
                    signalConfig.Add($"Interval_ms>{config.ModbusInterval}");
                    signalConfig.Add($"PLC_Count>{config.PlcCount}");

                    int plcCount = int.TryParse(config.PlcCount, out int chosen)
                        ? Math.Clamp(chosen, 0, config.Plcs.Length)
                        : 0;

                    for (int plc = 0; plc < plcCount; plc++)
                    {
                        PlcConfiguration device = config.Plcs[plc];

                        // One key per PLC, named by its slave id, holding its four reads in area
                        // order: X, Y, M, D. A cleared area sends an empty group, so the third
                        // group is always M bits whatever the operator left blank, and the device
                        // can drop each read into its own slot.
                        string reads = string.Join(";", device.Entries.Select(entry => entry.HasValues
                            ? $"{entry.FunctionCode}:{entry.StartAddress}:{entry.RegisterCount}"
                            : string.Empty));

                        signalConfig.Add($"PLC{device.SlaveId}>{reads}");
                    }
                }

                if (config.DevID == "EV3")
                {
                    string? channelSelection = config.ChannelSelection;
                    signalConfig.Add($"ChannelSelection>{channelSelection}");

                    if (!string.IsNullOrWhiteSpace(channelSelection))
                    {
                        if (channelSelection.Contains("CH1"))
                        {
                            signalConfig.Add($"BuzzTime>{config.BuzzTime}");
                            signalConfig.Add($"ElapsedTime>{config.ElapsedTime}");
                            signalConfig.Add($"NonBuzzStTime>{config.NonBuzzStTime}");
                            signalConfig.Add($"NonBuzzEndTime>{config.NonBuzzEndTime}");
                            signalConfig.Add($"ContinousBuzz>{config.ContinousBuzz}");
                        }

                        if (channelSelection.Contains("CH2"))
                        {
                            signalConfig.Add($"BuzzTimeCold>{config.BuzzTimeCold}");
                            signalConfig.Add($"ElapsedTimeCold>{config.ElapsedTimeCold}");
                            signalConfig.Add($"NonBuzzStCold>{config.NonBuzzStCold}");
                            signalConfig.Add($"NonBuzzEndCold>{config.NonBuzzEndCold}");
                            signalConfig.Add($"ContinousBuzzCold>{config.ContinousBuzzCold}");
                        }
                    }
                }

                // Only update parameters for device ID 'IRD001' and only the specified keys
                if (config.DeviceID == "IRD001")
                {
                    signalConfig.Clear();

                    signalConfig.Add($"Device_Name>{config.DeviceName}");
                    signalConfig.Add($"Device_ID>{config.DeviceID}");
                    signalConfig.Add($"Local_IP>{config.LocalIP}");
                    signalConfig.Add($"Remote_IP>{config.RemoteIP}");
                    signalConfig.Add($"Local_Gateway>{config.LocalGateway}");
                    signalConfig.Add($"Local_Netmask>{config.LocalNetmask}");
                    signalConfig.Add($"Remote_Port>{config.RemotePort}");
                    signalConfig.Add($"Vas_Protocol>{config.VasProtocol}");
                    signalConfig.Add($"Frequency>{config.Frequency}");
                    signalConfig.Add($"Interval>{config.IntervalMSec}");
                    signalConfig.Add($"Duration>{config.DurationMSec}");
                    signalConfig.Add($"Channels>{config.Channels}");
                }

                USB_communication.count++;
                bool isDataSentSuccessfully = false;
                int chunkSize = config.DeviceID == "IRD001" ? 512 : 64;

                string formattedString = $"[{USB_communication.count},[{string.Join(",", signalConfig)}]]";

                // Which parameters go into the packet depends on the device, so log the id it was
                // built for next to the packet itself - that is what makes the two comparable when
                // a device rejects an update.
                string deviceId = FirstNonBlank(config.DeviceID, config.DevID) ?? "unknown";
                Log($"Update packet for device '{deviceId}' ({signalConfig.Count} parameters, {formattedString.Length} bytes):");
                Log(formattedString);

                for (int i = 0; i < formattedString.Length; i += chunkSize)
                {
                    try
                    {
                        string dataToSend = formattedString.Substring(i, Math.Min(chunkSize, formattedString.Length - i));
                        Console.WriteLine(dataToSend);
                        USB_communication.serialPort.Write(dataToSend);
                        isDataSentSuccessfully = true;
                        await Task.Delay(300);
                    }
                    catch (TimeoutException ex)
                    {
                        Log($"Write timed out at byte {i} of {formattedString.Length}: {ex.Message}");
                        isDataSentSuccessfully = false;
                        break;
                    }
                    catch (IOException ex)
                    {
                        Log($"I/O error at byte {i} of {formattedString.Length}: {ex.Message}");
                        isDataSentSuccessfully = false;
                        break;
                    }
                    catch (Exception ex)
                    {
                        Log($"Send failed at byte {i} of {formattedString.Length}: {ex.Message}");
                        isDataSentSuccessfully = false;
                        break;
                    }
                }

                if (isDataSentSuccessfully)
                {
                    Log($"Packet sent in {(int)Math.Ceiling(formattedString.Length / (double)chunkSize)} chunk(s) of {chunkSize} bytes.");
                }

                await Task.Delay(300);
                string response = await Task.Run(() => USBUtility.ReadResponse(USB_communication.serialPort));

                Log($"Save response: {(string.IsNullOrWhiteSpace(response) ? "(nothing received)" : response.Trim())}");

                if (response.Contains($"#20040000{USB_communication.count}$"))
                {
                    USBUtility.ShowMessage("DeviceConfig Data saved successfully");
                }
                else if (string.IsNullOrWhiteSpace(response))
                {
                    USBUtility.ShowMessage("No response received from the device");
                }
                else
                {
                    USBUtility.ShowMessage("Failed to save update device config data");
                }
            }
            catch (Exception ex)
            {
                USBUtility.ShowError($"An error occurred: {ex.Message}");
            }
            finally
            {
                // Close port after update is fully complete
                USBUtility.CloseSerialPort(USB_communication.serialPort);

                updateInProgress = false;

                // The window can be closed while the packet is still going out; this continuation
                // still runs afterwards, and touching a disposed control would throw.
                if (!IsDisposed && !Disposing && !btn_Update.IsDisposed)
                {
                    btn_Update.Enabled = true;
                }
            }
        }

        private async void btn_Logging_Click(object sender, EventArgs e)
        {
            // Shares the port with the update. Reachable mid-send now that the window stays
            // responsive, and its getlogs command would land in the middle of the packet.
            if (updateInProgress)
            {
                USBUtility.ShowError("An update is still being sent. Wait for it to finish.");
                return;
            }

            if (USB_communication.existingPorts == null || !USB_communication.existingPorts.Any())
            {
                USBUtility.ShowError("No COM port available. Please connect the device.");
                return;
            }

            if (loggingConsole == null)
            {
                USBUtility.ShowError("Logging console is not initialized.");
                return;
            }

            if (USB_communication.serialPort == null)
            {
                USBUtility.ShowError("Serial port object is not initialized.");
                return;
            }

            if (string.IsNullOrWhiteSpace(USB_communication.serialPort.PortName))
            {
                USBUtility.ShowError("Serial port is not configured. Please select a valid COM port.");
                return;
            }

            if (!USB_communication.serialPort.IsOpen)
            {
                try
                {
                    USB_communication.serialPort.Open();
                }
                catch (Exception ex)
                {
                    USBUtility.ShowError($"Failed to open port: {ex.Message}");
                    return;
                }
            }

            try
            {
                USBUtility.SendCommand(USB_communication.serialPort, $"#ELPconfigtool;5;getlogs;EV5$");
                loggingConsole.AppendToConsole($"Printing the command: #ELPconfigtool;5;getlogs;EV5$");

                // Show the LoggingConsole control in the UI
                ShowControl(loggingConsole);

                // Wait for ACK (#200400005$) before starting streaming
                string ackData = string.Empty;
                int ackTimeoutMs = 1000;
                var ackStart = DateTime.Now;
                while ((DateTime.Now - ackStart).TotalMilliseconds < ackTimeoutMs)
                {
                    if (USB_communication.serialPort != null && USB_communication.serialPort.IsOpen)
                    {
                        ackData += USB_communication.serialPort.ReadExisting();
                        if (!string.IsNullOrEmpty(ackData) && ackData.Contains("#200400005$"))
                        {
                            loggingConsole.AppendToConsole($"ACK received: #200400005$");
                            break;
                        }
                    }
                    // Awaited rather than slept through: Thread.Sleep froze the window, and the
                    // DoEvents that compensated for it let any other click run in the middle of
                    // this wait, on the same port.
                    await Task.Delay(100);
                }

                if (!ackData.Contains("#200400005$"))
                {
                    USBUtility.ShowMessage("ACK #200400005$ not received. Logging will not start.");
                    return;
                }

                // Start streaming log data to console
                loggingConsole.AppendStreamingData(() =>
                {
                    if (USB_communication.serialPort != null && USB_communication.serialPort.IsOpen)
                    {
                        string data = USB_communication.serialPort.ReadExisting();
                        return !string.IsNullOrWhiteSpace(data) ? data : null;
                    }
                    return null;
                }, 200);
            }
            catch (Exception ex)
            {
                USBUtility.ShowError($"An error occurred: {ex.Message}");
            }
        }
    }
}
