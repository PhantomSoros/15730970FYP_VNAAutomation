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

        private void SelectFolder_Click(object sender, RoutedEventArgs e)
        {
            var folderDialog = new SelectFolderWindow();
            if (folderDialog.ShowDialog() == true)
            {
                string selectedFolder = folderDialog.SelectedFolder;
                // Use the selected folder path as needed
                MessageBox.Show($"You selected: {selectedFolder}", "Folder Selected", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        } 

        private void SaveImage_Click(object sender, RoutedEventArgs e)
        {
            // Get the filename from the FileNameTextBox
            string filename = FileNameTextBox.Text.Trim();

            // Validate the filename
            if (string.IsNullOrEmpty(filename))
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

            // Use the shared directory path to save the image
            string fullPath = Path.Combine(saveDirectory, $"{filename}.bmp"); // Append .bmp extension
            try
            {
                vnaController.SaveImage2(fullPath);
                MessageBox.Show("Image saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveS2P_Click(object sender, RoutedEventArgs e)
        {
            // Get the filename from the FileNameTextBox
            string filename = FileNameTextBox.Text.Trim();

            // Validate the filename
            if (string.IsNullOrEmpty(filename))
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

            try
            {
                // Call the SaveSNP function from VNAController
                vnaController.SaveSNP(filename);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save SNP file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void CreateFolder_Click(object sender, RoutedEventArgs e)
        {
            // Get the folder name from the TextBox
            string folderName = FolderName.Text.Trim();

            // Validate the folder name
            if (string.IsNullOrEmpty(folderName))
            {
                MessageBox.Show("Please enter a valid folder name.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Define the base path where the folder will be created (VNA's directory)
            string baseDirectory = @"E:\\"; // Change this to the VNA's directory
            saveDirectory = Path.Combine(baseDirectory, folderName); // Set the shared directory path

            try
            {
                // Check if the folder already exists
                if (Directory.Exists(saveDirectory))
                {
                    MessageBox.Show($"The folder '{folderName}' already exists at {saveDirectory}.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; // Exit the method if the folder already exists
                }

                // Create the folder
                Directory.CreateDirectory(saveDirectory);
                MessageBox.Show($"Folder '{folderName}' created successfully at {saveDirectory}.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            // Your logic here
            MessageBox.Show("Apply button clicked!");
        }

        private void EndFreq_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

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

        public void SaveImage2(string filename)
        {
            try
            {
                // Define the save path dynamically, ensure directory exists
                string folderPath = "D:\\";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath = Path.Combine(folderPath, $"{filename}.bmp");

                // Check if the file already exists
                if (File.Exists(fullPath))
                {
                    // Prompt the user for action
                    MessageBoxResult result = MessageBox.Show(
                        $"The file '{filename}.bmp' already exists. Do you want to overwrite it?",
                        "File Exists",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    // If the user chooses not to overwrite, exit the method
                    if (result == MessageBoxResult.No)
                    {
                        return; // Exit the method without saving
                    }
                }

                // Pause the sweep to stabilize the display
                session.RawIO.Write("INIT:CONT OFF");
                Thread.Sleep(500);

                // Select the display window (optional: adjust window number if needed)
                session.RawIO.Write("DISPLAY:WINDOW1:STATE ON");
                Thread.Sleep(500);

                // Set the file format to BMP
                session.RawIO.Write("HCOP:DEV:LANG BMP");
                Thread.Sleep(500);

                // Set the hardcopy destination to memory
                session.RawIO.Write("HCOP:DEST 'MMEM'");
                Thread.Sleep(500);

                // Specify the file path
                session.RawIO.Write($"MMEM:NAME '{fullPath}'");
                Thread.Sleep(500);

                // Enable logo and timestamp
                session.RawIO.Write("HCOP:MIT:LOGO ON; HCOP:MIT:TIME ON");
                Thread.Sleep(500);

                // Capture all windows
                session.RawIO.Write("HCOP:PAGE:WIND ALL");
                Thread.Sleep(500);

                // Trigger the hardcopy (this is where the error occurs)
                session.RawIO.Write("HCOP:IMM");
                Thread.Sleep(500); // Wait for the file to save

                // Resume the sweep
                session.RawIO.Write("INIT:CONT ON");

                MessageBox.Show($"Image saved successfully as {fullPath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Query system error log for additional details
                try
                {
                    session.RawIO.Write("SYST:ERR?");
                    string errorResponse = session.RawIO.ReadString();
                    MessageBox.Show($"Error saving image: {ex.Message}\nDevice Error: {errorResponse}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch
                {
                    MessageBox.Show($"Error saving image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public void SaveSNP(string filename)
        {
            try
            {
                // Define the target folder path (use forward slashes)
                string folderPath = "/D/Testing";

                // Define the full file path
                string fullPath = $"{folderPath}/{filename}.s2p";

                // Ensure the folder exists on the system
                if (!Directory.Exists(@"D:\Testing"))
                {
                    Directory.CreateDirectory(@"D:\Testing");
                }

                // Check if the file already exists
                if (DuplicateFileExists(@"D:\Testing\" + filename + ".s2p"))
                {
                    MessageBoxResult result = MessageBox.Show(
                        $"The file '{filename}.s2p' already exists. Do you want to overwrite it?",
                        "Duplicate File Detected",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );

                    if (result != MessageBoxResult.Yes)
                    {
                        Console.WriteLine("Operation canceled by the user.");
                        return;
                    }
                }

                // Construct the SCPI command
                string command = $"MMEM:STOR:TRAC:PORTs '{fullPath}', COMPlex, 1, 2";

                // Send the SCPI command to the VNA
                Console.WriteLine($"Sending SCPI command: {command}");
                ScpiInput(command);

                // Wait for the VNA to process the command
                Thread.Sleep(500);

                // Success message
                MessageBox.Show("SNP file saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Log and display any errors
                MessageBox.Show($"Error saving SNP file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private bool DuplicateFileExists(string filename)
        {
            try
            {
                // Send the SCPI command to list files in the directory
                string command = "MMEM:CAT? 'D:\\Testing\\'";
                session.RawIO.Write(command);

                // Read the response from the device
                string response = session.RawIO.ReadString();

                // Debug log: Check the response content
                Console.WriteLine($"Device Response for File Check: {response}");

                // Check if the file name is in the list of files
                return response.Contains(filename, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking file existence: {ex.Message}");
                return false; // Assume the file doesn't exist in case of error
            }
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

