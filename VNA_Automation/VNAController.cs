using NationalInstruments.Visa;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using SixLabors.ImageSharp;
using System.Xml;
using Ivi.Visa;

namespace VNA_Automation
{

    public class VNAController
    {
        public string resourceAddress;
        public MessageBasedSession session;
        public ResourceManager resourceManager;
        public AnalyzerModel model;

        private int window = 1;

        public VNAController()
        {
            resourceAddress = string.Empty;
        }

        public void EstablishConnection(string ip, AnalyzerModel expectedModel, out string deviceIDN)
        {

            deviceIDN = string.Empty;

            try
            {
                if (resourceManager == null)
                    resourceManager = new ResourceManager();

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

        public void MonitorVNAStatus()
        {
            if (session == null)
            {
                throw new InvalidOperationException("No active session. Please establish a connection first.");
            }

            const long byteLimit = 1_000_000_000; // 1 billion bytes
            long totalBytesRead = 0;

            try
            {
                while (true)
                {
                    string response = Query("*STB?");

                    // Convert response to bytes using ASCII encoding
                    byte[] bytes = Encoding.ASCII.GetBytes(response);

                    int statusByte = int.Parse(response.Trim());
                    Console.WriteLine($"Status Byte: {statusByte}");

                    totalBytesRead += bytes.Length;

                    if (totalBytesRead >= byteLimit)
                    {
                        // Show MessageBox with OK button in Windows Forms style
                        MessageBox.Show("Byte Limit Has Reached 1 Billion. Please Clear Your Drive.", "Byte Limit Reached", MessageBoxButton.OK, MessageBoxImage.Warning);

                        // Reset the counter after acknowledging the message box
                        totalBytesRead = 0;
                    }

                    // Add a delay to avoid overloading the system
                    System.Threading.Thread.Sleep(500);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while monitoring VNA Status: {ex.Message}");
                throw new Exception($"Monitoring Failed: {ex.Message}");
            }
        }

        public string Query(string command)
        {
            if (session == null)
                throw new InvalidOperationException("Session is not established.");

            session.RawIO.Write(command);
            return session.RawIO.ReadString();
        }

        public void SaveImage(string directory, string folder, string baseFileName)
        {
            const int COMMAND_DELAY_MS = 10;
            const int HARDCOPY_DELAY_MS = 20;

            // 1. Input Validation
            if (string.IsNullOrWhiteSpace(directory) || string.IsNullOrWhiteSpace(folder) || string.IsNullOrWhiteSpace(baseFileName))
            {
                MessageBox.Show(
                    "Please provide valid directory, folder, and base filename.",
                    "Input Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // Combine path components
            string imageFullPath = Path.Combine(directory, folder, baseFileName);

            // 2. Duplicate File Check and Overwrite Prompt
            // NOTE: IsDuplicateFile method body is not included here.
            bool isImageDuplicate = IsDuplicateFile(directory, folder, baseFileName);

            if (isImageDuplicate)
            {
                string duplicateMessage = $"The following file already exists:\n{baseFileName}\nDo you want to overwrite it?";

                MessageBoxResult result = MessageBox.Show(
                    duplicateMessage,
                    "Duplicate File Detected",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.No)
                {
                    return; // Exit without saving
                }
            }

            // 3. Instrument Communication (SCPI Commands)
            try
            {
                // Setup for Hardcopy Capture
                session.RawIO.Write("INIT:CONT OFF"); // Stop continuous acquisition
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write("DISPLAY:WINDOW1:STATE ON"); // Ensure window is visible
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write("HCOP:DEV:LANG JPEG");      // Set format
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write("HCOP:DEV:QUALITY LOW");   // Set quality
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write("HCOP:DEST 'MMEM'");        // Output to internal memory/file
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write($"MMEM:NAME '{imageFullPath}'"); // Set destination file path
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write("HCOP:MIT:LOGO ON; HCOP:MIT:TIME ON"); // Add timestamp/logo
                Thread.Sleep(COMMAND_DELAY_MS);
                session.RawIO.Write("HCOP:PAGE:WIND ALL");      // Capture entire screen/window
                Thread.Sleep(HARDCOPY_DELAY_MS);

                // Execute Hardcopy
                session.RawIO.Write("HCOP:IMM");
                Thread.Sleep(COMMAND_DELAY_MS);

                // Restore State
                session.RawIO.Write("INIT:CONT ON"); // Resume continuous acquisition
            }
            catch (Exception ex)
            {
                // 4. Error Handling
                MessageBox.Show($"Error saving files: {ex.Message}", "Instrument Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void SaveSNP(string directory, string folder, string fileName)
        {
            // Ensure directory and folder exist
            bool folderExists = EnsureDirectoryAndFolderExist(directory, folder);

            if (!folderExists)
            {
                MessageBox.Show($"The folder '{folder}' does not exist in the directory '{directory}'.", "Folder Not Found", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string fullPath = Path.Combine(directory, folder, fileName);

            // Check for duplicate files before proceeding
            bool isDuplicate = IsDuplicateFile(directory, folder, fileName);

            Console.WriteLine($"Checking for duplicate file: {fullPath}. Is Duplicate? {isDuplicate}");

            if (isDuplicate)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"The file '{fileName}' already exists. Do you want to overwrite it?",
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

            try
            {
                Console.WriteLine($"Saving SNP file at: {fullPath}");

                session.RawIO.Write($"MMEMory:STORe:TRACe:PORTs 1, '{fullPath}', COMPlex, 1, 2");
                Thread.Sleep(100);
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
                // Normalize directory and folder paths
                directory = directory.Replace("\\", "/").TrimEnd('/');
                folder = folder.Trim();

                // Debug: Log the normalized paths
                Console.WriteLine($"Normalized Directory: {directory}");
                Console.WriteLine($"Normalized Folder: {folder}");

                // Define the SCPI command
                string command = $"MMEM:CAT? \"{directory}\"";
                session.RawIO.Write(command);

                // Read the response
                string response = session.RawIO.ReadString(1000, out ReadStatus outcome); // Read the full response
                Console.WriteLine($"Raw SCPI Response: {response}");

                // Check if the response contains any error messages
                if (response.Contains("ERROR"))
                {
                    Console.WriteLine("SCPI command returned an error.");
                    return false;
                }

                // Normalize and parse the response
                string[] folderList = response
                    .Split(new[] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(item => item.Trim('\'', '\"', ' ')) // Remove quotes and extra spaces
                    .ToArray();

                // Debug: Log the parsed folder list
                Console.WriteLine($"Parsed Folder List: {string.Join(", ", folderList)}");

                // Extract the folder name and perform a case-insensitive comparison
                string selectedFolderName = Path.GetFileName(folder);
                bool result = folderList.Contains(selectedFolderName, StringComparer.OrdinalIgnoreCase);

                // Debug: Log the comparison result
                Console.WriteLine($"Folder Found: {result}");

                return result;
            }
            catch (Exception ex)
            {
                // Log errors for debugging
                Console.WriteLine($"Error ensuring directory and folder existence: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return false;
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

        public void SetScalePerDivision(int window, int trace, double scalePerDivision)
        {
            if (session == null)
            {
                throw new InvalidOperationException("Session is not established");
            }

            try
            {
                // Validate scalePerDivision
                if (scalePerDivision <= 0 || scalePerDivision > 40) // Example range
                {
                    throw new ArgumentOutOfRangeException(nameof(scalePerDivision), scalePerDivision, "Scale per division must be between 0 and 40.");
                }

                // Build the SCPI command string
                string command = $"DISPlay:WINDow{window}:TRACe{trace}:Y:PDIVision {scalePerDivision}";
                Console.WriteLine($"Sending SCPI Command: {command}");

                // Send the SCPI command to the instrument
                session.RawIO.Write(command);

                // Add a delay for the command to process
                System.Threading.Thread.Sleep(50);

                // Check for errors
                string errorResponse = session.RawIO.ReadString();
                Console.WriteLine($"Instrument response: {errorResponse}");
                if (!string.IsNullOrEmpty(errorResponse) && !errorResponse.Contains("No error"))
                {
                    throw new InvalidOperationException($"Error from instrument: {errorResponse}");
                }

                Console.WriteLine($"Successfully set scale per division to {scalePerDivision} for trace {trace} in window {window}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
                throw; // Rethrow to notify the calling code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting scale per division: {ex.Message}");
            }
        }

        public void SetReferenceValue(int window, int trace, double referenceValue)
        {
            if (session == null)
            {
                throw new InvalidOperationException("Session is not established");
            }

            try
            {
                // Validate the reference value range (-200 to 200)
                if (referenceValue < -200 || referenceValue > 200)
                {
                    throw new ArgumentOutOfRangeException(nameof(referenceValue), referenceValue, "Reference value must be between -200 and 200.");
                }

                // Build the SCPI command to set the reference value
                string command = $"DISPlay:WINDow{window}:TRACe{trace}:Y:RLEVel {referenceValue}";
                Console.WriteLine($"Sending SCPI Command: {command}");

                // Send the SCPI command to the instrument
                session.RawIO.Write(command);

                // Add a delay for the command to process
                System.Threading.Thread.Sleep(50);

                // Check for errors
                string errorResponse = session.RawIO.ReadString();
                Console.WriteLine($"Instrument response: {errorResponse}");
                if (!string.IsNullOrEmpty(errorResponse) && !errorResponse.Contains("No error"))
                {
                    throw new InvalidOperationException($"Error from instrument: {errorResponse}");
                }

                Console.WriteLine($"Successfully set reference value to {referenceValue} for trace {trace} in window {window}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting reference value: {ex.Message}");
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

        public void AutoScale()
        {
            if (session == null)
            {
                throw new InvalidOperationException("Session is not established");
            }

            // Loop over windows (1 to 4)
            for (int window = 1; window <= 4; window++)
            {
                // Select only one trace per window (for example, Trace 1)
                int trace = 1;  // Modify this to select the trace you want (1, 2, 3, or 4)

                // Activate the window
                string activateWindow = $"DISPlay:WINDow{window}:ACTivate";
                ScpiInput(activateWindow);
                Debug.WriteLine($"Activated window {window} for autoscale.");

                // Enable the trace (only Trace 1, or the trace selected)
                string activateTrace = $"DISPlay:WINDow{window}:TRACe{trace}:STATE ON";
                ScpiInput(activateTrace);
                Debug.WriteLine($"Enabled trace {trace} in window {window}.");

                // Autoscale the trace with the ONCE modifier
                string command = $"DISPlay:WINDow{window}:TRACe{trace}:Y:SCALE:AUTO ONCE";
                ScpiInput(command);
                Debug.WriteLine($"Sent autoscale command for Trace {trace} in Window {window}: {command}");

                // Add a delay for the command to process
                System.Threading.Thread.Sleep(50);

                // Check for errors after sending the command
                ScpiInput("SYSTem:ERRor?");
                Debug.WriteLine($"Error query response for Trace {trace} in Window {window}");
            }
        }

        public void AutoScaleSelectedWindows(List<int> windowsToScale, Dictionary<int, double>? scalePerDivisionMapping = null)
        {
            if (session == null)
            {
                throw new InvalidOperationException("Session is not established");
            }

            foreach (var window in windowsToScale)
            {
                // Only one trace per window (Trace 1 in this example)
                int trace = 1;

                try
                {
                    // Activate the window
                    string activateWindow = $"DISPlay:WINDow{window}:ACTivate";
                    ScpiInput(activateWindow);
                    Debug.WriteLine($"Activated window {window} for autoscale.");

                    // Enable the trace
                    string activateTrace = $"DISPlay:WINDow{window}:TRACe{trace}:STATE ON";
                    ScpiInput(activateTrace);
                    Debug.WriteLine($"Enabled trace {trace} in window {window}.");

                    // Autoscale the trace with the ONCE modifier
                    string command = $"DISPlay:WINDow{window}:TRACe{trace}:Y:SCALE:AUTO ONCE";
                    ScpiInput(command);
                    Debug.WriteLine($"Sent autoscale command for Trace {trace} in Window {window}: {command}");

                    // Add a delay for the command to process
                    System.Threading.Thread.Sleep(50);

                    // Set the scale per division if mapping is provided and contains the window
                    if (scalePerDivisionMapping != null && scalePerDivisionMapping.TryGetValue(window, out double scalePerDivision))
                    {
                        SetScalePerDivision(window, trace, scalePerDivision);
                        Debug.WriteLine($"Set scale per division to {scalePerDivision} for Window {window}.");
                    }

                    // Check for errors after sending the command
                    ScpiInput("SYSTem:ERRor?");
                    Debug.WriteLine($"Error query response for Trace {trace} in Window {window}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error processing Window {window}: {ex.Message}");
                }
            }
        }

        public void ToggleDisplay(bool enable)
        {
            if (session == null)
                throw new InvalidOperationException("Session is not established.");

            try
            {
                // For ZVA series (SYST:DISP:UPD command)
                string command = enable ? "SYST:DISP:UPD 1" : "SYST:DISP:UPD 0";
                session.RawIO.Write(command);
                Debug.WriteLine($"Display {(enable ? "enabled" : "disabled")}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error toggling display: {ex.Message}");
            }
        }

        public bool IsDisplayEnabled()
        {
            if (session == null)
                throw new InvalidOperationException("Session is not established.");

            try
            {
                session.RawIO.Write("SYST:DISP:UPD?");
                string response = session.RawIO.ReadString().Trim();
                return response == "1";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking display state: {ex.Message}");
                return false;
            }
        }
        public void apply_limit(
            string limitType,
            double startStim,
            double stopStim,
            double startResp,
            double stopResp,
            bool window1Checked,
            bool window2Checked,
            bool window3Checked,
            bool window4Checked)
                {
                    if (session == null)
                        throw new InvalidOperationException("Session is not established");

                    int type = limitType.ToLower() == "upper" ? 1 : 2;

                    // Assume channel 1 (CALC1), adjust as needed
                    string channel = "CALC1";

                    // Enable Limit control
                    session.RawIO.Write($"{channel}:LIM:CONT ON\n");

                    // Clear existing limits
                    session.RawIO.Write($"{channel}:LIM:DEL:ALL\n");

                    // Add new segment
                    session.RawIO.Write($"{channel}:LIM:SEG 1, {startStim}, {stopStim}, {startResp}, {stopResp}\n");

                    // Set limit type (1 = upper, 2 = lower)
                    if (type == 1)
                        session.RawIO.Write($"{channel}:LIM:UPP ON\n");
                    else
                        session.RawIO.Write($"{channel}:LIM:LOW ON\n");

                    // Optional: apply Limit display to selected windows
                    if (window1Checked)
                        session.RawIO.Write("DISP:WIND1:LIM:DISP ON\n");
                    if (window2Checked)
                        session.RawIO.Write("DISP:WIND2:LIM:DISP ON\n");
                    if (window3Checked)
                        session.RawIO.Write("DISP:WIND3:LIM:DISP ON\n");
                    if (window4Checked)
                        session.RawIO.Write("DISP:WIND4:LIM:DISP ON\n");

                    // Optional: store the limit
                    // session.RawIO.Write("MMEM:STOR:LIM 'myLimitFile.lim'\n");
                }
        public void apply_RippleLimit(
            string rangeState,
            double startStim,
            double stopStim,
            double rippleValue)
                {
                    if (session == null)
                        throw new InvalidOperationException("Session is not established.");

                    try
                    {
                        int channel = 1; // adjust if dynamic channels are needed

                        // Enable or disable ripple limit
                        string controlCommand = $"CALC{channel}:RIPP:CONT:DOM {rangeState.ToUpper()}";
                        session.RawIO.Write(controlCommand + "\n");

                        if (rangeState.ToLower() == "on")
                        {
                            // Delete existing segments and apply new one
                            session.RawIO.Write($"CALC{channel}:RIPP:DEL:ALL\n");
                            session.RawIO.Write($"CALC{channel}:RIPP:SEGM1:FREQ:STAR {startStim}\n");
                            session.RawIO.Write($"CALC{channel}:RIPP:SEGM1:FREQ:STOP {stopStim}\n");
                            session.RawIO.Write($"CALC{channel}:RIPP:SEGM1:AMPL {rippleValue}\n");
                            session.RawIO.Write($"CALC{channel}:RIPP:DATA\n");
                        }

                        Debug.WriteLine("Ripple limit applied successfully.");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error applying ripple limit: {ex.Message}");
                    }
                }

    }
}
