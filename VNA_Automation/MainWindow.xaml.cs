using System.Windows;
using System.IO;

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

        private void Apply1_Click(object sender, RoutedEventArgs e)
        {
            // Get the value from the ScalePerDiv TextBox
            string scalePerDivisionText = ScalePerDiv.Text.Trim();

            // Validate the input
            if (double.TryParse(scalePerDivisionText, out double scalePerDivision))
            {
                // Example values for window and trace, adjust as necessary
                int window = 1; // Example window number
                int trace = 1; // Example trace number

                // Call the method to set the scale per division
                vnaController.SetScalePerDivision(window, trace, scalePerDivision);

                // Display success message
                MessageBox.Show($"Scale per division set to {scalePerDivision}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Display error message for invalid input
                MessageBox.Show("Please enter a valid numeric value for scale per division.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            // Your logic here
            MessageBox.Show("Apply button clicked!");
        }
    }

    public enum AnalyzerModel
    {
        ZV,
        ZN,
        Other // More models to be added
    }

    
}

