using log4net.Config;
using log4net;
using System.Configuration;
using System.Data;
using System.Windows;

namespace VNA_Automation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected override void OnStartup(StartupEventArgs e)
        {
            // configure log4net based on App.config
            XmlConfigurator.Configure();
            // smoke test
            Log.Info("Starting application...");
        }

    }

}
