using System;
using System.Diagnostics;
using Filpal.Instrument;
using System.Text;
using System.Threading;
using System.Windows;
using Microsoft.Win32;
using NationalInstruments.Visa;
using Ivi.Visa;
using System.Net.Sockets;
using System.IO.Enumeration;
using System.IO;
using System.Windows.Controls;

namespace VNA_Automation
{
    public partial class MainWindow : Window
    {
        private VNAController vnaController;
        private string baseDirectory;
        private string saveDirectory;

        public MainWindow()
        {
            InitializeComponent();

            baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            saveDirectory = @"D:\\Testing";

            // Initialize VNAController
            vnaController = new VNAController();

            // Populate device dropdown
            comboBoxDevice.Items.Add("ZVA");
            comboBoxDevice.Items.Add("ZVB");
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
            string directory = DirectoryTextBox.Text.Trim();
            string folder = FolderTextBox.Text.Trim();
            string fileName = FileNameTextBox.Text.Trim();

            // Validate the inputs
            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(fileName))
            {
                MessageBox.Show("Please fill in all fields (Directory, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Combine the inputs into a full file path for the image
            string fullPath = Path.Combine(directory, folder, $"{fileName}.bmp");

            // Validate the filename before saving
            if (string.IsNullOrEmpty(fileName))
            {
                MessageBox.Show("Please enter a valid filename.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Check if vnaController is initialized
            if (vnaController == null)
            {
                MessageBox.Show("VNA Controller is not initialized.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Check for duplicates before proceeding to save
            if (vnaController.IsDuplicateFile(directory, folder, $"{fileName}.bmp"))
            {
                // Prompt the user for action
                MessageBoxResult result = MessageBox.Show(
                    $"The file '{fileName}.bmp' already exists. Do you want to overwrite it?",
                    "Duplicate File Detected",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    Console.WriteLine("User chose not to overwrite the file.");
                    return; // Exit the method without proceeding to save
                }
            }

            
                // Ensure the directory and folder exist before saving the image
                if (EnsureDirectoryAndFolderExist(directory, folder))
                {
                    // Save the image with the directory, folder, and filename as separate parameters
                    vnaController.SaveImage(directory, folder, $"{fileName}.bmp");

                    // Only show the success message if the image was saved successfully
                    MessageBox.Show("Image saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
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
            string directory = DirectoryTextBox.Text.Trim();
            string folder = FolderTextBox.Text.Trim();
            string fileName = FileNameTextBox.Text.Trim();

            // Validate the inputs
            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(fileName))
            {
                MessageBox.Show("Please fill in all fields (Directory, Folder, and File Name).", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Check if vnaController is initialized
            if (vnaController == null)
            {
                MessageBox.Show("VNA Controller is not initialized.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
                if (EnsureDirectoryAndFolderExist(directory, folder))
                {
                    // Save the image with the directory, folder, and filename as separate parameters
                    vnaController.SaveSNP(directory, folder, $"{fileName}.s2p");

                    // Only show the success message if the image was saved successfully
                    MessageBox.Show("Image saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Optionally, you can show an error message or log the issue here
                    MessageBox.Show("The directory or folder does not exist. File not saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            
        }

        private bool EnsureDirectoryAndFolderExist(string directory, string folder)
        {
            try
            {
                bool isDirectoryNotCreated = false;
                bool isFolderNotCreated = false;

                // Check if the directory exists, create it if not
                if (!Directory.Exists(directory))
                {
                    Console.WriteLine($"Directory does not exist: {directory}.");
                    Directory.CreateDirectory(directory);
                    isDirectoryNotCreated = true; // Flag to track directory creation
                }

                // Check if the folder exists inside the directory, create it if not
                string folderPath = Path.Combine(directory, folder);
                if (!Directory.Exists(folderPath))
                {
                    Console.WriteLine($"Folder does not exist: {folder}.");
                    Directory.CreateDirectory(folderPath);
                    isFolderNotCreated = true; // Flag to track folder creation
                }

                // If directory or folder was created, notify the user
                if (isDirectoryNotCreated || isFolderNotCreated)
                {
                    string message = "Please Re-Enter Your ";
                    if (isDirectoryNotCreated)
                        message += $"Directory\n";
                    if (isFolderNotCreated)
                        message += $"Folder";

                    MessageBoxResult result = MessageBox.Show(
                        message,
                        "Kindly Enter The Correct Directory/Folder",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    Console.WriteLine(message); // Log the creation in the console
                }


                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error ensuring directory and folder existence: {ex.Message}");
                return false; // Return false in case of any error
            }
        }




        //private void AutoScale_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        vnaController.AutoScale();
        //        MessageBox.Show("Autoscale Successful", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error during AutoScale: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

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

    public class VNAController
    {
        private string resourceAddress;
        private MessageBasedSession session;
        private NationalInstruments.Visa.ResourceManager resourceManager;
        private AnalyzerModel model;

        public VNAController()
        {
            resourceManager = new NationalInstruments.Visa.ResourceManager();
        }

        public void EstablishConnection(string ip, AnalyzerModel expectedModel, out string deviceIDN)
        {
            deviceIDN = string.Empty;

            try
            {
                resourceAddress = $"TCPIP0::{ip}::inst0::INSTR";

                // Close existing session if active
                session?.Dispose();

                session = (MessageBasedSession)resourceManager.Open(resourceAddress);
                deviceIDN = Query("*IDN?");

                // Parse the model from the response
                string[] idnParts = deviceIDN.Split(',');
                if (idnParts.Length >= 2)
                {
                    string modelString = idnParts[1].Trim().ToUpper();

                    // Set the model based on the response
                    if (modelString.Contains("ZVA"))
                    {
                        model = AnalyzerModel.ZV;
                    }
                    else if (modelString.Contains("ZNB"))
                    {
                        model = AnalyzerModel.ZN;
                    }
                    else
                    {
                        model = AnalyzerModel.Other;
                    }

                    // Validate the detected model
                    if (model != expectedModel)
                    {
                        throw new Exception($"Detected model '{model}' does not match the expected model '{expectedModel}'.");
                    }

                    Debug.WriteLine($"Connected to VNA model: {modelString}");
                }
                else
                {
                    throw new Exception("Invalid response from *IDN? command.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error establishing connection: {ex.Message}");
                throw new Exception($"Connection failed: {ex.Message}");
            }
        }



        public string Query(string command)
        {
            if (session == null)
                throw new InvalidOperationException("Session is not established.");

            session.RawIO.Write(command);
            return session.RawIO.ReadString();
        }

        public void SaveImage(string directory, string folder, string filename)
        {
            // Ensure directory and folder exist
            if (!EnsureDirectoryAndFolderExist(directory, folder))
            {
                MessageBox.Show("Failed to ensure the directory and folder exist. Cannot save the image.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string fullPath = Path.Combine(directory, folder, $"{filename}.bmp");

            // Check for duplicate files before proceeding
            bool isDuplicate = IsDuplicateFile(directory, folder, $"{filename}.bmp");

            Console.WriteLine($"Checking for duplicate file: {fullPath}. Is Duplicate? {isDuplicate}");

            if (isDuplicate)
            {
                // Prompt the user for action
                MessageBoxResult result = MessageBox.Show(
                    $"The file '{filename}.bmp' already exists. Do you want to overwrite it?",
                    "Duplicate File Detected",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                Console.WriteLine($"User response: {result}");

                if (result == MessageBoxResult.No)
                {
                    Console.WriteLine("User chose NOT to overwrite the file. Exiting method.");
                    return; // Exit the method without proceeding to save
                }
                else
                {
                    Console.WriteLine("User chose to overwrite the file.");
                }
            }
            else
            {
                Console.WriteLine("No duplicate file found, proceeding with save.");
            }

            // Proceed with saving only if the user chose 'Yes' or if no duplicate was found
            try
            {
                Console.WriteLine($"Saving image at: {fullPath}");

                // Simulate saving the image (Replace with actual saving logic)
                session.RawIO.Write("INIT:CONT OFF");
                Thread.Sleep(500);
                session.RawIO.Write("DISPLAY:WINDOW1:STATE ON");
                Thread.Sleep(500);
                session.RawIO.Write("HCOP:DEV:LANG BMP");
                Thread.Sleep(500);
                session.RawIO.Write("HCOP:DEST 'MMEM'");
                Thread.Sleep(500);
                session.RawIO.Write($"MMEM:NAME '{fullPath}'");
                Thread.Sleep(500);
                session.RawIO.Write("HCOP:MIT:LOGO ON; HCOP:MIT:TIME ON");
                Thread.Sleep(500);
                session.RawIO.Write("HCOP:PAGE:WIND ALL");
                Thread.Sleep(500);
                session.RawIO.Write("HCOP:IMM");
                Thread.Sleep(500);
                session.RawIO.Write("INIT:CONT ON");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }







        public void SaveSNP(string directory, string folder, string filename)
        {
            // Use EnsureDirectoryAndFolderExist to check and create directory and folder
            if (!EnsureDirectoryAndFolderExist(directory, folder))
            {
                MessageBox.Show("Failed to ensure the directory and folder exist. Cannot save the S2P file.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string fullPath = Path.Combine(directory, folder, $"{filename}.s2p");

            // Check for duplicate files before proceeding
            bool isDuplicate = IsDuplicateFile(directory, folder, $"{filename}.s2p");

            Console.WriteLine($"Checking for duplicate file: {fullPath}. Is Duplicate? {isDuplicate}");

            if (isDuplicate)
            {
                // Prompt the user for action
                MessageBoxResult result = MessageBox.Show(
                    $"The file '{filename}.s2p' already exists. Do you want to overwrite it?",
                    "Duplicate File Detected",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                Console.WriteLine($"User response: {result}");

                if (result == MessageBoxResult.No)
                {
                    Console.WriteLine("User chose NOT to overwrite the file. Exiting method.");
                    return; // Exit the method without proceeding to save
                }
                else
                {
                    Console.WriteLine("User chose to overwrite the file.");
                }
            }
            else
            {
                Console.WriteLine("No duplicate file found, proceeding with save.");
            }

            // Proceed with saving only if the user chose 'Yes' or if no duplicate was found
            try
            {
                Console.WriteLine($"Saving S2P file at: {fullPath}");

                // Simulate saving the S2P file (Replace with actual saving logic)
                session.RawIO.Write($"MMEMory:STORe:TRACe:PORTs 1, '{fullPath}', COMPlex, 1, 2");
                Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving S2P file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        public bool EnsureDirectoryAndFolderExist(string directory, string folder)
        {
            try
            {
                bool isDirectoryNotCreated = false;
                bool isFolderNotCreated = false;

                // Check if the directory exists, create it if not
                if (!Directory.Exists(directory))
                {
                    Console.WriteLine($"Directory does not exist: {directory}.");
                    Directory.CreateDirectory(directory);
                    isDirectoryNotCreated = true; // Flag to track directory creation
                }

                // Check if the folder exists inside the directory, create it if not
                string folderPath = Path.Combine(directory, folder);
                if (!Directory.Exists(folderPath))
                {
                    Console.WriteLine($"Folder does not exist: {folder}.");
                    Directory.CreateDirectory(folderPath);
                    isFolderNotCreated = true; // Flag to track folder creation
                }

                // If directory or folder was created, notify the user
                if (isDirectoryNotCreated || isFolderNotCreated)
                {
                    string message = "Please Re-Enter Your ";
                    if (isDirectoryNotCreated)
                        message += $"Directory\n";
                    if (isFolderNotCreated)
                        message += $"Folder";

                    MessageBoxResult result = MessageBox.Show(
                        message,
                        "Kindly Enter The Correct Directory/Folder",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    Console.WriteLine(message); // Log the creation in the console
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error ensuring directory and folder existence: {ex.Message}");
                return false; // Return false in case of any error
            }
        }


        public bool IsDuplicateFile(string directory, string folder, string filename)
        {
            // Construct the full path to check
            string fullPath = Path.Combine(directory, folder, filename);

            // Define the SCPI command to list files in the directory
            string command = $"MMEM:CAT? '{Path.Combine(directory, folder)}'";
            session.RawIO.Write(command);

            // Read the response as bytes
            byte[] responseBytes = session.RawIO.Read();

            // Convert bytes to string using a safe encoding (UTF-8 or ISO-8859-1 as fallback)
            string response = Encoding.UTF8.GetString(responseBytes);

            // Debug log: Inspect raw bytes and decoded string
            Console.WriteLine($"Raw Bytes: {BitConverter.ToString(responseBytes)}");
            Console.WriteLine($"Decoded Response: {response}");

            // Normalize the response (split by commas or newlines)
            string[] fileList = response
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(file => file.Trim())
                .ToArray();

            // Compare file names case-insensitively
            string fileName = Path.GetFileName(fullPath);
            return fileList.Contains(fileName, StringComparer.OrdinalIgnoreCase);
        }





        public void ScpiInput(string command)
        {
            if (session == null)
                throw new InvalidOperationException("Session is not established.");

            session.RawIO.Write(command);
        }



        public string ScpiOutput(string command)
        {
            try
            {
                if (session == null)
                {
                    throw new InvalidOperationException("VISA session is not established.");
                }

                // Write the SCPI command
                session.RawIO.Write(command);

                // Read the response from the instrument
                string response = session.RawIO.ReadString();
                return response.Trim();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in ScpiOutput: {ex.Message}");
                return string.Empty;
            }
        }


        //public void AutoScale()
        //{
        //    if (session == null)
        //        throw new InvalidOperationException("Session is not established.");

        //    try
        //    {
        //        // Autoscale for Trace 1 to Trace 4 in Window 1
        //        session.RawIO.Write("DISP:WIND1:TRAC1:Y:SCAL:AUTO ON");
        //        session.RawIO.Write("DISP:WIND1:TRAC2:Y:SCAL:AUTO ON");
        //        session.RawIO.Write("DISP:WIND1:TRAC3:Y:SCAL:AUTO ON");
        //        session.RawIO.Write("DISP:WIND1:TRAC4:Y:SCAL:AUTO ON");

        //        // Optionally, show a message box to confirm success
        //        MessageBox.Show("Autoscale successful for all traces in selected windows.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle errors and display a message box
        //        Debug.WriteLine($"Error during AutoScale: {ex.Message}");
        //        MessageBox.Show($"Error during AutoScale: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
    }
}

