using System.Windows;
using System.IO;
using System.Windows.Controls;

namespace VNA_Automation
{
    public partial class MainWindow : Window
    {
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

            // Populate device dropdown
            comboBoxDevice.Items.Add("ZVA");
            comboBoxDevice.Items.Add("ZVB");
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

        //private void SelectFolder_Click(object sender, RoutedEventArgs e)
        //{
        //    var folderDialog = new SelectFolderWindow();
        //    if (folderDialog.ShowDialog() == true)
        //    {
        //        string selectedFolder = folderDialog.SelectedFolder;
        //        // Use the selected folder path as needed
        //        MessageBox.Show($"You selected: {selectedFolder}", "Folder Selected", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //} 


        private void SaveImage_Click(object sender, RoutedEventArgs e)
        {
            // Get the values from the text boxes
            DriveName = DriveNameTextBox.Text.Trim();
            FolderName = FolderNameTextBox.Text.Trim();
            FileName = FileNameTextBox.Text.Trim() + ".jpg";

            // Validate the inputs
            if (string.IsNullOrEmpty(DriveName) || string.IsNullOrEmpty(FolderName) || string.IsNullOrEmpty(FileName))
            {
                MessageBox.Show("Please fill in all fields (Drive, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Combine the inputs into a full file path for the image
            FullPath = Path.Combine(DriveName, FolderName, FileName);

            if (vnaController.session == null)
            {
                MessageBox.Show("VNA is not connected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // Ensure the directory and folder exist before saving the image
            if (vnaController.EnsureDirectoryAndFolderExist(DriveName, FolderName))
            {
                // Save the image with the directory, folder, and filename as separate parameters
                vnaController.SaveImage(DriveName, FolderName, FileName);
            }
            else
            {
                // Optionally, you can show an error message or log the issue here
                MessageBox.Show("The directory or folder does not exist. Image not saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveS2P_Click(object sender, RoutedEventArgs e)
        {
            // Get the values from the text boxes
            DriveName = DriveNameTextBox.Text.Trim();
            FolderName = FolderNameTextBox.Text.Trim();
            FileName = FileNameTextBox.Text.Trim() + ".s2p";

            // Validate the inputs
            if (string.IsNullOrEmpty(DriveName) || string.IsNullOrEmpty(FolderName) || string.IsNullOrEmpty(FileName))
            {
                MessageBox.Show("Please fill in all fields (Drive, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Check if vnaController is initialized
            if (vnaController.session == null)
            {
                MessageBox.Show("VNA is not connected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (vnaController.EnsureDirectoryAndFolderExist(DriveName, FolderName))
            {
                // Save the image with the directory, folder, and filename as separate parameters
                vnaController.SaveSNP(DriveName, FolderName, FileName);
            }
            else
            {
                // Optionally, you can show an error message or log the issue here
                MessageBox.Show("The directory or folder does not exist. File not saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveBoth_Click(object sender, RoutedEventArgs e)
        {
            string directory = DriveNameTextBox.Text.Trim();
            string folder = FolderNameTextBox.Text.Trim();
            string baseFileName = FileNameTextBox.Text.Trim();

            if (vnaController != null)
            {
                vnaController.SaveBothFile(directory, folder, baseFileName);
            }
        }


        private void AutoScale_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                vnaController.AutoScale();
                MessageBox.Show("Autoscale Successful", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during AutoScale: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Autoscale_Click2(object sender, RoutedEventArgs e)
        {
            var selectedWindows = GetSelectedWindows();
            var controller = new VNAController();
            vnaController.AutoScaleSelectedWindows(selectedWindows);
        }


        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            string ip = IpAddressTextBox.Text.Trim();

            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show("Please enter a valid IP address.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                string selectedModelString = comboBoxDevice.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedModelString))
                {
                    MessageBox.Show("Please select a model from the dropdown.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Determine the expected model
                AnalyzerModel expectedModel = selectedModelString switch
                {
                    "ZVA" => AnalyzerModel.ZV,
                    "ZVB" => AnalyzerModel.Other, // Map to appropriate enum value for ZVB
                    _ => AnalyzerModel.Other
                };

                string deviceIDN;
                vnaController.EstablishConnection(ip, expectedModel, out deviceIDN); // Pass all three parameters

                if (!string.IsNullOrEmpty(deviceIDN))
                {
                    MessageBox.Show($"Connected to {deviceIDN}", "Connection Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to connect. Check the device and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to VNA: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Apply_Click1(object sender, RoutedEventArgs e)
        {
            try
            {
                double scalePerDivision = GetScalePerDivisionFromUI();
                List<int> selectedWindows = GetSelectedWindows();

                if (selectedWindows.Count == 0)
                {
                    MessageBox.Show("No windows selected for scaling.");
                    return;
                }

                foreach (int window in selectedWindows)
                {
                    vnaController.SetScalePerDivision(window, 1, scalePerDivision); // Assuming trace is always 1
                }

                MessageBox.Show("Scale per division applied successfully.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show($"Input out of range: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Operation failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}");
            }
        }

        private void Apply_Click2(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get the selected reference value
                double referenceValue = GetReferenceValueFromUI();

                // Get the selected windows from the checkboxes
                List<int> selectedWindows = GetSelectedWindows();

                // Check if any windows are selected
                if (selectedWindows.Count == 0)
                {
                    MessageBox.Show("No windows selected for applying reference value.");
                    return;
                }

                // Apply the reference value for each selected window
                foreach (int window in selectedWindows)
                {
                    // Assuming trace is always 1
                    vnaController.SetReferenceValue(window, 1, referenceValue); // The method should handle setting the reference value
                }

                // Show success message
                MessageBox.Show("Reference value applied successfully to the selected windows.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show($"Input out of range: {ex.Message}", "Range Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Operation failed: {ex.Message}", "Operation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Unexpected Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private double GetScalePerDivisionFromUI()
        {
            if (double.TryParse(ScalePerDiv.Text, out double scale))
            {
                Console.WriteLine($"Parsed scale per division: {scale}");
                return scale;
            }

            Console.WriteLine("Invalid scale per division input.");
            throw new InvalidOperationException("Invalid scale per division value.");
        }

        private double GetReferenceValueFromUI()
        {
            if (double.TryParse(RefValue.Text, out double referenceValue))
            {
                // Validate the reference value range (-200 to 200)
                if (referenceValue < -200 || referenceValue > 200)
                {
                    throw new ArgumentOutOfRangeException(nameof(referenceValue), referenceValue, "Reference value must be between -200 and 200.");
                }
                return referenceValue;
            }
            else
            {
                throw new InvalidOperationException("Invalid reference value input. Please enter a valid number.");
            }
        }


        //private void CreateFolder_Click(object sender, RoutedEventArgs e)
        //{
        //    // Get the folder name from the TextBox
        //    string folderName = FolderName.Text.Trim();

        //    // Validate the folder name
        //    if (string.IsNullOrEmpty(folderName))
        //    {
        //        MessageBox.Show("Please enter a valid folder name.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //        return;
        //    }

        //    // Define the base path where the folder will be created (VNA's directory)
        //    string baseDirectory = @"E:\\"; // Change this to the VNA's directory
        //    saveDirectory = Path.Combine(baseDirectory, folderName); // Set the shared directory path

        //    try
        //    {
        //        // Check if the folder already exists
        //        if (Directory.Exists(saveDirectory))
        //        {
        //            MessageBox.Show($"The folder '{folderName}' already exists at {saveDirectory}.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        //            return; // Exit the method if the folder already exists
        //        }

        //        // Create the folder
        //        Directory.CreateDirectory(saveDirectory);
        //        MessageBox.Show($"Folder '{folderName}' created successfully at {saveDirectory}.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error creating folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
    }

    public enum AnalyzerModel
    {
        ZV,
        ZN,
        Other // More models to be added
    }

    
}

