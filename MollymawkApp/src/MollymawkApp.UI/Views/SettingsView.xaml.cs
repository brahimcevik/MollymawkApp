using System.Windows.Controls;

namespace MollymawkApp.UI.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            MollymawkApp.Core.Services.SimpleLogger.Log("SettingsView: Constructor started");
            try
            {
                InitializeComponent();
                MollymawkApp.Core.Services.SimpleLogger.Log("SettingsView: InitializeComponent completed");
            }
            catch (System.Exception ex)
            {
                MollymawkApp.Core.Services.SimpleLogger.LogError("SettingsView: InitializeComponent failed", ex);
                throw;
            }
        }
    }
}
