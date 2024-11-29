using System.Text;
using System.Windows;

using System.Diagnostics;
using Microsoft.Win32;
using Filpal.Instrument;
using System.Net.Sockets;
using NationalInstruments.Visa;
using VisaComLib;
using Ivi.Visa;



namespace VNA_Automation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
        private AnalyzerModel model;
        public AnalyzerModel Model
        {
            get { return model; }
            set { model = value; }
        }

        private ScpiAPI api;
        public ScpiAPI Api
        {
            get { return api; }
            set { api = value; }
        }
        private ScpiConnection connection;
        public ScpiConnection Connection
        {
            get { return connection; }
            set { connection = value; }
        }

        private string error;
        public string Error { get { return this.error; } }


        private FormattedIO488 visa;
        private System.Resources.ResourceManager rm;
        private IMessage session;

        public MainWindow()
        {
            InitializeComponent();

            this.comboBoxDevice.Items.Add("ZVA");
            this.comboBoxDevice.Items.Add("ZVB");
        }



        private void SaveImage_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("Save Image");

            // Initialize SaveFileDialog
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG files (*.png)|*.png|All files (*.*)|*.*";  // File type filters
            saveFileDialog.DefaultExt = ".png";  // Default extension to .png

            // Set a specific initial directory or file path
            string defaultFilePath = @"C:\Documents and Settings\instrument\My Documents\VNA_Automation_TEST";
            saveFileDialog.InitialDirectory = System.IO.Path.GetDirectoryName(defaultFilePath);
            saveFileDialog.FileName = System.IO.Path.GetFileName(defaultFilePath);

            // Show the dialog and get the result
            if (saveFileDialog.ShowDialog() == true)
            {
                // Get the file path entered by the user
                string filepath = saveFileDialog.FileName;

                VNAController vna = new VNAController();
                vna.SaveImage(filepath);
            }
        }

        public class VNAController
        {
            private string resourceAddress = "TCPIP0::" + ip + "::inst0::INSTR"; //TCPIP SCPI Helper
            FormattedIO488 visa = new FormattedIO488();
            private MessageBasedSession session;
            private string idn = "";

            private ScpiAPI api;
            private ScpiConnection connection;
            private NationalInstruments.Visa.ResourceManager rm;
            private Socket ms;
            private string error;

            public AnalyzerModel model { get; private set; }
            public static string ip { get; private set; }

            public VNAController()
            {
                this.model = model;
                this.api = api;
                this.connection = connection;
                this.error = string.Empty;

                try
                {
                    this.visa = new FormattedIO488();
                    this.rm = new NationalInstruments.Visa.ResourceManager();
                    this.ms = new Socket(SocketType.Stream, ProtocolType.Tcp);
                }
                catch (Exception ex) 
                {
                    this.error = "VISA COM is missing";
                    Debug.WriteLine(this.error);
                    Debug.WriteLine(ex.Message);
                }
            }

            public void ScpiConnectTCPIP(string ip, int port = 5001)
            {
                try
                {
                    string resourceAddress = $"TCPIP0::{ip}::inst0::INSTR";
                    Debug.WriteLine($"Connecting to {resourceAddress}...");

                    // Open a TCPIP session using VISA.NET
                    session = (TcpipSession)rm.Open(resourceAddress, AccessModes.None, 2000);

                    Debug.WriteLine("VISA connection established successfully.");
                }
                catch (Exception ex)
                {
                    error = $"Error connecting to the VNA: {ex.Message}";
                    Debug.WriteLine(error);
                }
            }





            public string ScpiOutput(string command)
            {
                try
                {
                    if (session == null)
                        throw new InvalidOperationException("VISA session is not initialized.");

                    session.RawIO.Write(command); // Send SCPI command
                    string response = session.RawIO.ReadString(); // Read response
                    return response;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error in ScpiOutput: {ex.Message}");
                    return string.Empty;
                }
            }






            public void CloseConnection()
            {
                try
                {
                    switch (api)
                    {
                        case ScpiAPI.VISA:
                            visa.IO.Close();
                            break;

                        case ScpiAPI.Socket:
                            ms.Close();
                            break;
                    }
                    Debug.WriteLine("Connection closed.");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error closing connection: {ex.Message}");
                }
            }
        




        public void SaveImage(string filepath)
            {
                try
                {
                    session.RawIO.Write("HCOP:Dest 'MMEM'"); // Set the destination for the image capture to memory
                    session.RawIO.Write("HCOP:DEV:LANG PNG"); // Set the image format to PNG
                    session.RawIO.Write($"MMEM:NAME '{filepath}'"); // Specify the filename for saving the captured image to memory
                    session.RawIO.Write("HCOP:IMM"); // Initiate the image capture process and store it to memory
                    MessageBox.Show("Image Saved Successfully", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error:{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    session.Dispose();
                }
            }

            public void SaveS2P(string filepath, string dataType, string Sparam)
            {
                if (session == null)
                {
                    MessageBox.Show("Session is not initialized. Please establish a connection first.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    string[] capturedData = CaptureData(dataType, Sparam);

                    if (capturedData == null || capturedData.Length == 0)
                    {
                        MessageBox.Show("Failed to capture S-parameters data",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    session.RawIO.Write("MMEM:STOR:SNP:TYPE:S2P");
                    session.RawIO.Write($"MMEM:STOR:SNP '{filepath}'");

                    foreach (var data in capturedData)
                    {
                        session.RawIO.Write($"MMEM:DATA {data}");
                    }

                    MessageBox.Show($"S2P file saved at {filepath}", "Save Successful",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    session?.Dispose();
                }
            }


            public string[] CaptureData(string dataType, string Sparam)
            {
                if (session == null)
                {
                    MessageBox.Show("Session is not initialized. Please establish a connection first.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }

                string[] output = null;
                int delayTime = 500;

                try
                {
                    switch (Sparam)
                    {
                        case "S11":
                            session.RawIO.Write("CALCulate:PARameter1:SELect");
                            break;
                        case "S21":
                            session.RawIO.Write("CALCulate:PARameter2:SELect");
                            break;
                        case "S12":
                            session.RawIO.Write("CALCulate:PARameter3:SELect");
                            break;
                        case "S22":
                            session.RawIO.Write("CALCulate:PARameter4:SELect");
                            break;
                        default:
                            MessageBox.Show("Invalid S-parameter selected",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return null;
                    }
                    session.RawIO.Write($"CALCulate:FORMat {dataType}");
                    session.RawIO.Write("INITiate:CONTinuous 0");
                    System.Threading.Thread.Sleep(delayTime);

                    output = session.RawIO.ReadString().Split(',');

                    return output;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error capturing data: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }
            }


            public void AutoScale()
            {
                try
                {
                    session.RawIO.Write("DISP:WIND:TRAC:Y:AUTO");
                    session.RawIO.Write("DISP:WIND:TRAC:X:AUTO");

                    MessageBox.Show("Autoscale Successful", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error during Autoscale: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }



            public void EstablishConnection(string ip, out string IDN)
            {
                IDN = string.Empty;
                int port = 5001;

                try
                {
                    ScpiConnectTCPIP(ip, port);

                    if (session == null)
                    {
                        Debug.WriteLine("Connection failed: session is null.");
                        IDN = "Connection failed.";
                        return;
                    }

                    string idnString = ScpiOutput("*IDN?");
                    this.idn = idnString.TrimEnd('\n');
                    Debug.WriteLine($"Connected to device: {this.idn}");
                    IDN = this.idn;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error establishing connection: {ex.Message}");
                    IDN = $"Error: {ex.Message}";
                }
            }







            public enum AnalyzerModel { ZV, ZN, NONE }
            public enum ScpiAPI { VISA, Socket }
            public class ScpiConnection { }
            public class FormattedIO488
            {
                public IMessage IO { get; set; }
            }



        }

        private void SaveS2P_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("Save S2P");

            // Ensure connection is established
            if (session == null)
            {
                MessageBox.Show("No active session. Please connect to the VNA first.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "S2P files (*.s2p)|*.s2p|All files (*.*)|*.*";
            saveFileDialog.DefaultExt = ".s2p";
            saveFileDialog.FileName = "data.s2p";

            if (saveFileDialog.ShowDialog() == true)
            {
                VNAController vna = new VNAController();
                string filepath = saveFileDialog.FileName;

                string dataType = "ASCII";

                vna.SaveS2P(filepath, dataType, "S11");
                vna.SaveS2P(filepath, dataType, "S21");
                vna.SaveS2P(filepath, dataType, "S22");
                vna.SaveS2P(filepath, dataType, "S12");
            }
        }


        private void AutoScale_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("AutoScaling");

            try
            {
                VNAController vna = new VNAController();
                vna.AutoScale();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during AutoScale: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("Connecting...");

            // Get the IP address from the TextBox
            string ip = IpAddressTextBox.Text.Trim();

            // Validate the IP address
            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show("Please enter a valid IP address.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                VNAController vna = new VNAController();
                string deviceIDN;
                vna.EstablishConnection(ip, out deviceIDN);
                if (string.IsNullOrEmpty(deviceIDN))
                {
                    MessageBox.Show("Unable to establish connection to the VNA. Please check the IP address and try again.", "Connection Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Connected to {deviceIDN}", "Connection Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection Error: {ex.Message}", "Connection Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}



