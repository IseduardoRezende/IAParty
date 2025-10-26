using IAParty.Domain.Entities;
using IAParty.Domain.Models;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Services.Interfaces;
using IAParty.UI.Models;

namespace IAParty.UI
{
    public partial class FrmCall : Form
    {
        private readonly ISystemStatus _systemStatus;
        private readonly IAudioService _audioService;
        private readonly ISpeechService _speechService;
        private readonly IPersonaRepository _personaRepository;
        private readonly IProfileRepository _profileRepository;
        private readonly IGetCurrentDataService _getCurrentDataService;

        private Persona? _selectedPersona;
        private Profile? _selectedProfile;

        public FrmCall(
            IProfileRepository profileRepository,
            ISystemStatus systemStatus,
            IAudioService audioService,
            IPersonaRepository personaRepository,
            IGetCurrentDataService getCurrentDataService,
            ISpeechService speechService)
        {
            InitializeComponent();

            _systemStatus = systemStatus;
            _audioService = audioService;
            _speechService = speechService;
            _profileRepository = profileRepository;
            _personaRepository = personaRepository;
            _getCurrentDataService = getCurrentDataService;

            _systemStatus.OnStatusChanged += SystemStatus_OnStatusChanged;
        }

        private async void FrmCall_LoadAsync(object sender, EventArgs e)
        {
            await LoadPersonasAsync();
            await LoadProfilesAsync();
        }

        private async Task LoadPersonasAsync()
        {
            cbPersona.Items.Clear();

            var personas = await _personaRepository.GetAllAsync();

            foreach (var item in personas.Select(c => new ComboBoxItemData(c.Name, c)))
            {
                cbPersona.Items.Add(item);
            }
        }

        private async Task LoadProfilesAsync()
        {
            cbProfile.Items.Clear();

            var profiles = await _profileRepository.GetAllAsync();

            foreach (var item in profiles.Select(c => new ComboBoxItemData(c.Name, c)))
            {
                cbProfile.Items.Add(item);
            }
        }

        private async void btnRecord_ClickAsync(object sender, EventArgs e)
        {
            if (!IsCombosSelected())
            {
                MessageBox.Show("Select the profile and persona to start talk!",
                    "Warn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);

                return;
            }

            _getCurrentDataService.SetCurrentPersona(_selectedPersona!);
            _getCurrentDataService.SetCurrentProfile(_selectedProfile!);

            await _audioService.StartRecordingAsync();
        }

        private async void btnParar_ClickAsync(object sender, EventArgs e)
        {
            await _audioService.StopRecordingAsync();
        }

        private async void btnPararPersona_ClickAsync(object sender, EventArgs e)
        {
            await _speechService.StopAsync();
        }

        private void cbPersona_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbPersona.SelectedItem is not ComboBoxItemData data)
                return;

            var persona = (data.Value as Persona)!;

            if (!string.IsNullOrWhiteSpace(persona.AvatarPath))
            {
                pbPersona.SizeMode = PictureBoxSizeMode.StretchImage;
                pbPersona.Image = Image.FromFile(persona.AvatarPath);
            }

            _selectedPersona = persona;
        }

        private void cbProfile_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbProfile.SelectedItem is not ComboBoxItemData data)
                return;

            var profile = (data.Value as Profile)!;
            _selectedProfile = profile;
        }

        private bool IsCombosSelected()
        {
            const int NotSelected = -1;

            return cbPersona.SelectedIndex is not NotSelected &&
                   cbProfile.SelectedIndex is not NotSelected;
        }

        private void SystemStatus_OnStatusChanged(object? sender, StatusType status)
        {
            if (InvokeRequired)
            {
                Invoke(() => SystemStatus_OnStatusChanged(sender, status));
                return;
            }

            ControlStatus();
        }

        private void ControlStatus()
        {
            if (_systemStatus.StatusType is StatusType.IAReady)
            {
                btnParar.Enabled = false;
                btnRecord.Enabled = true;
                cbPersona.Enabled = true;
                cbProfile.Enabled = true;
                btnPararPersona.Enabled = false;

                lblStatusPersona.Text = nameof(StatusType.IAReady);
            }

            if (_systemStatus.StatusType is StatusType.IAListening)
            {
                btnParar.Enabled = true;
                btnRecord.Enabled = false;
                cbPersona.Enabled = false;
                cbProfile.Enabled = false;
                btnPararPersona.Enabled = false;

                lblStatusPersona.Text = nameof(StatusType.IAListening);
            }

            if (_systemStatus.StatusType is StatusType.IAThinking)
            {
                btnParar.Enabled = false;
                btnRecord.Enabled = false;
                cbPersona.Enabled = false;
                cbProfile.Enabled = false;
                btnPararPersona.Enabled = false;

                lblStatusPersona.Text = nameof(StatusType.IAThinking);
            }

            if (_systemStatus.StatusType is StatusType.IAAnswering)
            {
                btnParar.Enabled = false;
                btnRecord.Enabled = false;
                cbPersona.Enabled = false;
                cbProfile.Enabled = false;
                btnPararPersona.Enabled = true;

                lblStatusPersona.Text = nameof(StatusType.IAAnswering);
            }
        }

        private void FrmCall_Activated(object sender, EventArgs e)
        {
            ControlStatus();
        }
    }
}
