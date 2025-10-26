using IAParty.Domain.Models;
using IAParty.Domain.Settings;
using IAParty.Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace IAParty.UI
{
    public partial class FrmMain : Form
    {
        private readonly OllamaSettings _ollamaSettings;
        private readonly IServiceProvider _serviceProvider;
        private readonly Channel<Synchronization> _channel;

        public FrmMain(
            IServiceProvider serviceProvider,
            IOptions<OllamaSettings> options,
            Channel<Synchronization> channel)
        {
            InitializeComponent();

            _channel = channel;
            _ollamaSettings = options.Value;
            _serviceProvider = serviceProvider;
        }

        private void btnCall_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FrmCall>();
            form.ShowDialog();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FrmProfile>();
            form.ShowDialog();
        }

        private void btnPersona_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FrmPersona>();
            form.ShowDialog();
        }

        private async void FrmMain_LoadAsync(object sender, EventArgs e)
        {
            if (!Uri.TryCreate(_ollamaSettings.DefaultAddress, UriKind.RelativeOrAbsolute, out var uri) ||
                !PortChecker.IsPortInUse(uri?.Port))
            {
                ShowWarning();
            }

            await _channel.Writer.WriteAsync(new Synchronization(start: true));
        }

        private static void ShowWarning()
        {
            const string Message = "The Ollama server is not configured or running.";
            MessageBox.Show(Message, "Warn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
