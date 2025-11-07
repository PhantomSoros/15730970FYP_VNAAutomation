using System.Windows;
using System.IO;
using System.ComponentModel;
using System.Drawing;
using log4net;
using System.Windows.Controls;
using NationalInstruments.Visa;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;

namespace VNA_Automation
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private VNAController vnaController;

        private string DriveName;
        private string FolderName;
        private string FileName;
        private string FullPath;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize VNAController
            vnaController = new VNAController();
            DriveName = string.Empty;
            FolderName = string.Empty;
            FileName = string.Empty;
            FullPath = string.Empty;

            DataContext = this;
            StatusMessage = "Ready";
            StatusIcon = "pack://siteoforigin:,,,/success.png";
            StatusMessageColor = Brushes.Black;

            // Populate device dropdown
            comboBoxDevice.Items.Add("ZVA");
            comboBoxDevice.Items.Add("ZVB");
            comboBoxDevice.Items.Add("ZNA 26");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string statusMessage;
        public string StatusMessage
        {
            get => statusMessage;
            set
            {
                if (statusMessage != value)
                {
                    statusMessage = value;
                    OnPropertyChanged(nameof(StatusMessage));
                }
            }
        }

        private string statusIcon;

        public string StatusIcon
        {
            get => statusIcon;
            set
            {
                if (statusIcon != value)
                {
                    statusIcon = value;
                    OnPropertyChanged(nameof(StatusIcon));
                }
            }
        }

        private Brush statusMessageColor;
        public Brush StatusMessageColor
        {
            get => statusMessageColor;
            set
            {
                statusMessageColor = value;
                OnPropertyChanged(nameof(StatusMessageColor));
            }
        }

        public List<int> GetSelectedWindows()
        {
            var windowsToScale = new List<int>();

            if (AutoscaleWindow1.IsChecked == true) windowsToScale.Add(1);
            if (AutoscaleWindow2.IsChecked == true) windowsToScale.Add(2);
            if (AutoscaleWindow3.IsChecked == true) windowsToScale.Add(3);
            if (AutoscaleWindow4.IsChecked == true) windowsToScale.Add(4);

            return windowsToScale;
        }

        private void SaveImage_Click(object sender, RoutedEventArgs e)
        {
            // Get the values from the text boxes
            DriveName = DriveNameTextBox.Text.Trim();
            FolderName = FolderNameTextBox.Text.Trim();
            FileName = FileNameTextBox.Text.Trim() + ".jpg";

            Log.Info((sender as Button).Content.ToString() + " Save_Image Clicked.");

            // Validate the inputs
            if (string.IsNullOrEmpty(DriveName) || string.IsNullOrEmpty(FolderName) || string.IsNullOrEmpty(FileName))
            {
                Log.Error((sender as Button).Content.ToString() + "User Did Not Fill In File Path (SaveImage_Click)");

                MessageBox.Show("Please fill in all fields (Drive, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Combine the inputs into a full file path for the image
            FullPath = Path.Combine(DriveName, FolderName, FileName);

            if (vnaController.session == null)
            {
                Log.Error((sender as Button).Content.ToString() + "User Is Not Connected To VNA (SaveImage_Click)");

                MessageBox.Show("VNA is not connected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // Ensure the directory and folder exist before saving the image
            if (vnaController.EnsureDirectoryAndFolderExist(DriveName, FolderName))
            {
                Log.Info((sender as Button).Content.ToString() + "Save Image Operation Successful (SaveImage_Click)");
                // Save the image with the directory, folder, and filename as separate parameters
                vnaController.SaveImage(DriveName, FolderName, FileName);

                // Notify the user of successful save
                MessageBox.Show("The image file is saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                Log.Error((sender as Button).Content.ToString() + " Directory or Folder Does Not Exist, File Not Saved (SaveImage_Click).");

                MessageBox.Show("The directory or folder does not exist. Image not saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveS2P_Click(object sender, RoutedEventArgs e)
        {
            // Get the values from the text boxes
            DriveName = DriveNameTextBox.Text.Trim();
            FolderName = FolderNameTextBox.Text.Trim();
            FileName = FileNameTextBox.Text.Trim() + ".s2p";

            Log.Info((sender as Button).Content.ToString() + " Save SNP Clicked.");


            // Validate the inputs
            if (string.IsNullOrEmpty(DriveName) || string.IsNullOrEmpty(FolderName) || string.IsNullOrEmpty(FileName))
            {
                Log.Error((sender as Button).Content.ToString() + " User Did Not Fill In File Path (SaveS2P_Click).");

                MessageBox.Show("Please fill in all fields (Drive, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Check if vnaController is initialized
            if (vnaController.session == null)
            {
                Log.Error((sender as Button).Content.ToString() + " User Is Not Connected To VNA (SaveS2P_Click).");

                MessageBox.Show("VNA is not connected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (vnaController.EnsureDirectoryAndFolderExist(DriveName, FolderName))
            {
                Log.Info((sender as Button).Content.ToString() + "Save SNP File Operation Successful (SaveS2P_Click)");


                // Save the image with the directory, folder, and filename as separate parameters
                vnaController.SaveSNP(DriveName, FolderName, FileName);

                // Notify the user of successful save
                MessageBox.Show("SNP file saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                Log.Error((sender as Button).Content.ToString() + " Directory or Folder Does Not Exist, File Not Saved (SaveS2P_Click).");

                MessageBox.Show("The directory or folder does not exist. File not saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveImageAndSNP_Click(object sender, RoutedEventArgs e)
        {
            Log.Info((sender as Button).Content.ToString() + " Save Both File Clicked.");

            string directory = DriveNameTextBox.Text.Trim();
            string folder = FolderNameTextBox.Text.Trim();
            string baseFileName = FileNameTextBox.Text.Trim();

            // Validate the inputs
            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(baseFileName))
            {
                Log.Error((sender as Button).Content.ToString() + " User Did Not Fill In File Path (SaveBoth_Click).");

                MessageBox.Show("Please fill in all fields (Drive, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Check if vnaController is initialized
            if (vnaController == null || vnaController.session == null)
            {
                Log.Error((sender as Button).Content.ToString() + " User Is Not Connected To VNA (SaveBoth_Click).");

                MessageBox.Show("VNA is not connected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Track overall success or failure
            bool success = true;
            string errorMessage = string.Empty;

            try
            {
                string imageFileName = Path.ChangeExtension(baseFileName, ".jpg");
                vnaController.SaveImage(directory, folder, imageFileName);
            }
            catch (Exception ex)
            {
                success = false;
                errorMessage += $"Error saving image file: {ex.Message}\n";
            }

            try
            {
                // Derive the SNP filename (e.g., baseFileName.s2p)
                string snpFileName = Path.ChangeExtension(baseFileName, ".s2p");
                vnaController.SaveSNP(directory, folder, snpFileName);
            }
            catch (Exception ex)
            {
                success = false;
                errorMessage += $"Error saving SNP file: {ex.Message}\n";
            }

            // Display a single message based on success or failure
            if (success)
            {
                MessageBox.Show("Both files were saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(errorMessage.Trim(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AutoScaleAll_Click(object sender, RoutedEventArgs e)
        {
            Log.Info((sender as Button).Content.ToString() + " Autoscale is Clicked.");

            try
            {
                Log.Info((sender as Button).Content.ToString() + "Autoscale Operation Successful");

                vnaController.AutoScale();
                StatusMessage = "Autoscale operation successful.";
                StatusIcon = "pack://siteoforigin:,,,/success.png"; // Green tick
                StatusMessageColor = Brushes.Green;
                return;
            }
            catch (Exception ex)
            {
                Log.Error((sender as Button).Content.ToString() + ex.Message);

                StatusMessage = $"Error during AutoScale: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
                return;
            }
        }

        private void AutoscaleSelectedWindow_Click(object sender, RoutedEventArgs e)
        {
            Log.Info((sender as Button).Content.ToString() + "Autoscale Selected Window.");

            try
            {
                var selectedWindows = GetSelectedWindows();

                if (selectedWindows == null || !selectedWindows.Any())
                {
                    // Update status bar for no selection
                    StatusMessage = "No windows selected for autoscale.";
                    StatusIcon = "pack://siteoforigin:,,,/warning.png"; // Warning icon
                    StatusMessageColor = Brushes.Orange;
                    return;
                }

                // Update status bar to indicate selected windows
                StatusMessage = $"Selected windows: {string.Join(", ", selectedWindows)}";
                StatusIcon = "pack://siteoforigin:,,,/info.png"; // Info icon
                StatusMessageColor = Brushes.Blue;

                Log.Info((sender as Button).Content.ToString() + "Autoscale Selected Window Successful");

                var controller = new VNAController();
                vnaController.AutoScaleSelectedWindows(selectedWindows);

                // Update status bar for successful operation
                StatusMessage = $"Autoscale operation successful for windows: {string.Join(", ", selectedWindows)}";
                StatusIcon = "pack://siteoforigin:,,,/success.png"; // Green tick
                StatusMessageColor = Brushes.Green;
                return;
            }
            catch (Exception ex)
            {
                Log.Error((sender as Button).Content.ToString() + "Autoscale Selected Window Failed");

                // Update status bar for failed operation
                StatusMessage = $"Error during AutoScale operation.{ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
                return;
            }
        }

        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            Log.Info((sender as Button).Content.ToString() + "Device Connected");

            string ip = IpAddressTextBox.Text.Trim();

            if (string.IsNullOrEmpty(ip))
            {
                // Update the status bar for missing IP address
                StatusMessage = "Please enter a valid IP address.";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
                return;
            }

            try
            {
                string selectedModelString = comboBoxDevice.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedModelString))
                {
                    Log.Info((sender as Button).Content.ToString() + "User Did Not Select VNA Model From DropBox");

                    // Update the status bar for missing model selection
                    StatusMessage = "Please select a model from the dropdown.";
                    StatusIcon = "pack://siteoforigin:,,,/warning.png"; // Warning sign
                    StatusMessageColor = Brushes.Red;
                    return;
                }

                // Determine the expected model
                AnalyzerModel expectedModel = selectedModelString switch
                {
                    "ZVA" => AnalyzerModel.ZV,
                    "ZVB" => AnalyzerModel.ZV, // Map to appropriate enum value for ZVB
                    "ZNB" => AnalyzerModel.ZN,
                    _ => AnalyzerModel.Other
                };

                string deviceIDN;
                vnaController.EstablishConnection(ip, expectedModel, out deviceIDN); // Pass all three parameters

                if (!string.IsNullOrEmpty(deviceIDN))
                {
                    // Update the status bar for successful connection
                    StatusMessage = $"Connected to {deviceIDN}";
                    StatusIcon = "pack://siteoforigin:,,,/success.png"; // Green tick
                    StatusMessageColor = Brushes.Green;
                }
                else
                {
                    // Update the status bar for connection failure
                    StatusMessage = "Failed to connect. Check the device and try again.";
                    StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                    StatusMessageColor = Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                // Update the status bar for connection error
                StatusMessage = $"Error connecting to VNA: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
        }

        //private void ToggleDisplay_Click(object sender, RoutedEventArgs e)
        //{
        //    string action = (sender as Button).Tag.ToString();  // "ON" or "OFF"
        //    ToggleDisplay(action);
        //}
        //private void ToggleDisplay(string action)
        //{
        //    string scpiCommand = action == "ON" ? ":DISP:ENAB ON" : ":DISP:ENAB OFF";
        //    string displayMessage = action == "ON" ? "Display turned ON." : "Display turned OFF.";
        //    string statusIcon = action == "ON" ? "pack://application:,,,/Resources/success.png" : "pack://application:,,,/Resources/success.png";

        //    try
        //    {
        //        // Send SCPI command to toggle display
        //        StatusMessage = displayMessage;
        //        StatusIcon = statusIcon;
        //    }
        //    catch (Exception ex)
        //    {
        //        StatusMessage = $"Error toggling display: {ex.Message}";
        //        StatusIcon = "pack://application:,,,/Resources/error.png";  // Red cross icon for error
        //    }
        //}

        private void ScalePerDivApply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get the scale per division value
                double scalePerDivision = GetScalePerDivisionFromUI();

                // Get the selected windows
                List<int> selectedWindows = GetSelectedWindows();

                Log.Info((sender as Button).Content.ToString() + " chosen.");

                if (selectedWindows.Count == 0)
                {
                    // Update the status bar for no selection
                    StatusMessage = "No windows selected for scaling.";
                    StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                    StatusMessageColor = Brushes.Red;
                    return;
                }

                // Apply scale per division to selected windows
                foreach (int window in selectedWindows)
                {
                    vnaController.SetScalePerDivision(window, 1, scalePerDivision); // Assuming trace is always 1
                }

                // Update the status bar for success
                StatusMessage = "Scale per division applied successfully.";
                StatusIcon = "pack://siteoforigin:,,,/success.png"; // Green tick
                StatusMessageColor = Brushes.Green;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Update the status bar for range error
                StatusMessage = $"Input out of range: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
            catch (InvalidOperationException ex)
            {
                // Update the status bar for operation error
                StatusMessage = $"Operation failed: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
            catch (Exception ex)
            {
                // Update the status bar for unexpected errors
                StatusMessage = $"Unexpected error: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
        }

        private void RefValueApply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get the selected reference value
                double referenceValue = GetReferenceValueFromUI();

                // Get the selected windows from the checkboxes
                List<int> selectedWindows = GetSelectedWindows();

                Log.Info((sender as Button).Content.ToString() + " chosen.");

                // Check if any windows are selected
                if (selectedWindows.Count == 0)
                {
                    // Update the status bar for no windows selected
                    StatusMessage = "No windows selected for applying reference value.";
                    StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                    StatusMessageColor = Brushes.Red;
                    return;
                }

                // Apply the reference value for each selected window
                foreach (int window in selectedWindows)
                {
                    // Assuming trace is always 1
                    vnaController.SetReferenceValue(window, 1, referenceValue);
                }

                // Update the status bar for success
                StatusMessage = "Reference value applied successfully to the selected windows.";
                StatusIcon = "pack://siteoforigin:,,,/success.png"; // Green tick
                StatusMessageColor = Brushes.Green;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Update the status bar for range error
                StatusMessage = $"Input out of range: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
            catch (InvalidOperationException ex)
            {
                // Update the status bar for operation error
                StatusMessage = $"Operation failed: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
            catch (Exception ex)
            {
                // Update the status bar for unexpected errors
                StatusMessage = $"Unexpected error: {ex.Message}";
                StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;
            }
        }

        private double GetScalePerDivisionFromUI()
        {

            if (double.TryParse(ScalePerDiv.Text, out double scale))
            {
                StatusMessage = "Parsed scale per division successfully.";
                StatusIcon = "pack://siteoforigin:,,,/success.png"; // Green tick
                StatusMessageColor = Brushes.Green;
                return scale;
            }

            // Update the status bar with an error message
            StatusMessage = "Invalid scale per division input. Please enter a valid numeric value.";
            StatusIcon = "pack://siteoforigin:,,,/error.png"; // Red cross
            StatusMessageColor = Brushes.Red;

            // Return a default value or handle as needed
            return double.NaN; // or throw an exception if critical
        }

        private double GetReferenceValueFromUI()
        {
            if (double.TryParse(RefValue.Text, out double referenceValue))
            {
                // Validate the reference value range (-200 to 200)
                if (referenceValue < -200 || referenceValue > 200)
                {
                    // Update the status bar for out-of-range error
                    StatusMessage = "Reference value must be between -200 and 200.";
                    StatusIcon = "pack://application:,,,/Resources/error.png"; // Red cross
                    StatusMessageColor = Brushes.Red;

                    // Return a default value or re-prompt the user to fix their input
                    return double.NaN; // You can use this to indicate an invalid value if necessary
                }

                // If valid, return the reference value
                return referenceValue;
            }
            else
            {
                // Update the status bar for invalid input
                StatusMessage = "Invalid reference value input. Please enter a valid number.";
                StatusIcon = "pack://application:,,,/Resources/error.png"; // Red cross
                StatusMessageColor = Brushes.Red;

                // Return a default value or handle the invalid state
                return double.NaN; // You can use this to indicate an invalid value if necessary
            }
        }

        private void ToggleDisplay_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool currentState = vnaController.IsDisplayEnabled();
                vnaController.ToggleDisplay(!currentState);
                ToggleDisplayBtn.Content = currentState ? "Display On" : "Display Off";
                StatusMessage = $"Display {(currentState ? "disabled" : "enabled")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error toggling display: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IpAddressTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void applyLimit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string limitType = ((ComboBoxItem)LimitTypeComboBox.SelectedItem)?.Content?.ToString();

                if (!double.TryParse(StartStimulusTextBox.Text, out double startStim) ||
                    !double.TryParse(StopStimulusTextBox.Text, out double stopStim) ||
                    !double.TryParse(StartResponseTextBox.Text, out double startResp) ||
                    !double.TryParse(StopResponseTextBox.Text, out double stopResp))
                {
                    throw new FormatException("Please enter valid numeric values for stimulus and response.");
                }

                vnaController.apply_limit(
                    limitType,
                    startStim,
                    stopStim,
                    startResp,
                    stopResp,
                    AutoscaleWindow1.IsChecked == true,
                    AutoscaleWindow2.IsChecked == true,
                    AutoscaleWindow3.IsChecked == true,
                    AutoscaleWindow4.IsChecked == true
                );

                StatusMessage = "Limit applied successfully.";
                MessageBox.Show("Line limit successfully applied.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Connection Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void apply_RippleLimit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rangeState = ((ComboBoxItem)RangeComboBox.SelectedItem)?.Content?.ToString();

                if (string.IsNullOrWhiteSpace(rangeState))
                    throw new InvalidOperationException("Please select ON or OFF for the ripple range.");

                if (!double.TryParse(RippleStartStimulusTextBox.Text, out double startStim) ||
                    !double.TryParse(RippleStopStimulusTextBox.Text, out double stopStim) ||
                    !double.TryParse(RippleLimitTextBox.Text, out double rippleValue))
                {
                    throw new FormatException("Please enter valid numeric values for ripple start, stop, and value.");
                }

                vnaController.apply_RippleLimit(rangeState, startStim, stopStim, rippleValue);

                StatusMessage = "Ripple limit applied successfully.";
                MessageBox.Show("Ripple limit successfully applied.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Selection Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void limitLine_CheckBox(object sender, RoutedEventArgs e)
        {
            if (vnaController.session == null)
            {
                StatusMessage = "VNA not connected.";
                return;
            }

            try
            {
                bool isChecked = ShowLimitLineCheckBox.IsChecked == true;
                string state = isChecked ? "ON" : "OFF";
                string command = $"CALCulate1:LIMit:DISPlay:STATe {state}";

                // ✅ Fix: Replace WriteString with RawIO.Write
                vnaController.session.RawIO.Write(command);

                StatusMessage = $"Limit line display turned {state}.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error setting limit line: {ex.Message}";
            }
        }


        private async void OpenWebApp1_Click(object sender, RoutedEventArgs e)
        {
            string url = "https://script.google.com/macros/s/AKfycbxlKr4bf1mMK_7GPVSon18lfKA1XgnlB3pyKGKj4Tw/dev";
            await EnsureWebViewInitialized();
            webView.Source = new Uri(url);
        }

        private async void OpenWebApp2_Click(object sender, RoutedEventArgs e)
        {
            string url = "https://script.google.com/macros/s/AKfycbz-d_JcZuB7cGPYqyirztxA6MzsEJ8VIR4GfoFkqZYC/dev";
            await EnsureWebViewInitialized();
            webView.Source = new Uri(url);
        }

        private async System.Threading.Tasks.Task EnsureWebViewInitialized()
        {
            if (webView.CoreWebView2 == null)
            {
                await webView.EnsureCoreWebView2Async();
            }
        }







    }
    public enum AnalyzerModel
    {
        ZV,
        ZN,
        Other // More models to be added
    }
}

