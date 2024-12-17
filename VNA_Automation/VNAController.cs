using NationalInstruments.Visa;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Diagnostics;
using System.Text;
using System.Windows;
using NationalInstruments.Visa;
using System.IO;
using System.Windows.Controls;

namespace VNA_Automation
{
    public class VNAController
    {
        private string resourceAddress;
        private MessageBasedSession session;
        private ResourceManager resourceManager;
        private AnalyzerModel model;

        public VNAController()
        {
            resourceManager = new ResourceManager();
            resourceAddress = string.Empty;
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

                // Close existing session if active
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

        public void SaveImage(string directory, string folder, string fileName)
        {
            string fullPath = Path.Combine(directory, folder, fileName);

            // Check for duplicate files before proceeding
            bool isDuplicate = IsDuplicateFile(directory, folder, fileName);

            Console.WriteLine($"Checking for duplicate file: {fullPath}. Is Duplicate? {isDuplicate}");

            if (isDuplicate)
            {
                // Prompt the user for action
                MessageBoxResult result = MessageBox.Show(
                    $"The file '{fileName}.png' already exists. Do you want to overwrite it?",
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

        public void SaveSNP(string directory, string folder, string fileName)
        {
            string fullPath = Path.Combine(directory, folder, fileName);

            // Check for duplicate files before proceeding
            bool isDuplicate = IsDuplicateFile(directory, folder, fileName);

            Console.WriteLine($"Checking for duplicate file: {fullPath}. Is Duplicate? {isDuplicate}");

            if (isDuplicate)
            {
                // Prompt the user for action
                MessageBoxResult result = MessageBox.Show(
                    $"The file '{fileName}.s2p' already exists. Do you want to overwrite it?",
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

        public bool IsDuplicateFile(string directory, string folder, string fileName)
        {
            // Construct the full path to check
            string fullPath = Path.Combine(directory, folder, fileName);
            string folderPath = Path.Combine(directory, folder);

            // Define the SCPI command to list files in the directory
            string command = $"MMEM:CAT? '{folderPath}'";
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
            string selectedFileName = Path.GetFileName(fullPath);
            bool result = fileList.Contains(selectedFileName, StringComparer.OrdinalIgnoreCase);
            return result;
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
