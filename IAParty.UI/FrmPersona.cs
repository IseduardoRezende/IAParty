using IAParty.Domain.Entities;
using IAParty.Domain.Services.Interfaces;
using System.Speech.Synthesis;

namespace IAParty.UI
{
    public partial class FrmPersona : Form
    {
        private readonly IPersonaService _personaService;
        private string? _fileName;

        public FrmPersona(IPersonaService personaService)
        {
            InitializeComponent();

            _personaService = personaService;
        }

        private async void btnSet_ClickAsync(object sender, EventArgs e)
        {
            var persona = new Persona
            {
                Name = txtName.Text,
                Model = txtModel.Text,
                Description = txtDescription.Text,
                AvatarPath = _fileName ?? string.Empty,
                Temperature = Convert.ToDecimal(txtTemperature.Text),
                VoiceGender = Enum.Parse<VoiceGender>(cbmVoice.Text),
            };

            await _personaService.CreateAsync(persona);

            FrmPersona_LoadAsync(sender, e);
        }

        private async void FrmPersona_LoadAsync(object sender, EventArgs e)
        {
            lvItems.Items.Clear();

            var personas = await _personaService.GetAllAsync();

            List<ListViewItem> listViews = [];

            foreach (var persona in personas)
            {
                var listView = new ListViewItem
                {
                    Text = persona.Name,
                    Tag = persona
                };

                listView.SubItems.Add(persona.Model);
                listViews.Add(listView);
            }

            lvItems.Items.AddRange([.. listViews]);
        }

        private void btnAvatar_Click(object sender, EventArgs e)
        {
            ofdAvatar.InitialDirectory = @"C:\";
            ofdAvatar.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.tif;";
            ofdAvatar.FilterIndex = 2;

            ofdAvatar.Multiselect = false;

            if (ofdAvatar.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _fileName = ofdAvatar.FileName;
                MessageBox.Show("File name saved!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Could not read file from disk.  Original error: " + ex.Message);
            }
        }

        private async void btnUpdate_ClickAsync(object sender, EventArgs e)
        {
            var persona = new Persona
            {
                Name = txtName.Text,
                Model = txtModel.Text,
                Description = txtDescription.Text,
                AvatarPath = _fileName ?? string.Empty,
                Temperature = Convert.ToDecimal(txtTemperature.Text),
                VoiceGender = Enum.Parse<VoiceGender>(cbmVoice.Text),
            };

            await _personaService.UpdateAsync(persona);

            FrmPersona_LoadAsync(sender, e);
        }

        private void txtTemperature_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            const float Min = 0;
            const float Max = 1;

            if (float.TryParse(txtTemperature.Text, out var number) && number >= Min && number <= Max)
            {
                e.Cancel = false;
                btnSet.Enabled = true;
                btnUpdate.Enabled = true;
                return;
            }

            e.Cancel = true;
            btnSet.Enabled = false;
            btnUpdate.Enabled = false;
            txtTemperature.SelectAll();

            MessageBox.Show("Please set number between 0 and 1.", "Warn");
        }
    }
}
